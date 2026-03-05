import { NgModule } from '@angular/core';
import { MsalService } from '@azure/msal-angular';
import { AuthenticationResult, EventType, PublicClientApplication } from '@azure/msal-browser';
import { Observable } from 'rxjs';
import { UserToken_Model } from '../Model/Base/UserToken_Model';
import { Login_WebApi } from '../WebApi/Base/Login_WebApi';
import { AuthService } from './Auth.service';
import { GoogleRecaptchaService } from './GoogleRecaptcha';

@NgModule({
  imports: [Login_WebApi],
  providers: []
})
export class MicrosoftAuthService {
  constructor(
    private msalService: MsalService,
    private loginWebApi: Login_WebApi,
    private googleRecaptchaService: GoogleRecaptchaService,
    private authService: AuthService
  ) { }

  getAccount(): Observable<AuthenticationResult> {
    const isIE = window.navigator.userAgent.indexOf('MSIE ') > -1 || window.navigator.userAgent.indexOf('Trident/') > -1;

    return new Observable<any>((observer) => {
      let msalInstance: PublicClientApplication = this.msalService.instance as PublicClientApplication;
      msalInstance.initialize().then(() => {
        if (isIE) {
          this.msalService.loginRedirect().subscribe((login) => {
            observer.next(login);
            observer.complete();
          });
        } else {
          this.msalService.loginPopup().subscribe((login) => {
            observer.next(login);
            observer.complete();
          });
        }
      }).catch((error) => {
        throw new Error(error);
      });
    });
  }

  login(): Observable<UserToken_Model> {
    this.authService.access_token = null;
    this.authService.googleReCaptchaToken = null;

    const isIE = window.navigator.userAgent.indexOf('MSIE ') > -1 || window.navigator.userAgent.indexOf('Trident/') > -1;

    return new Observable<UserToken_Model>((observer) => {
      let msalInstance: PublicClientApplication = this.msalService.instance as PublicClientApplication;

      const accounts = msalInstance.getAllAccounts();
      console.log('accounts', accounts);
      msalInstance.initialize().then(() => {
        if (isIE) {
          this.msalService.loginRedirect().subscribe((login) => {
            this.handleLogin(login, observer);
          });
        } else {
          this.msalService.instance.clearCache().then(() => {
            this.msalService.loginPopup().subscribe((login) => {
              this.handleLogin(login, observer);
            });
          });
        }
      }).catch((error) => {
        throw new Error(error);
      });
    });
  }

  // Handle the login response and validate account
  private handleLogin(login: any, observer: any) {
    this.validateAccount(login).subscribe({
      next: (userToken: UserToken_Model) => observer.next(userToken),
      error: (err: Error) => observer.error(err),
      complete: () => observer.complete()
    });
  }

  // Validate the account and obtain user token
  private validateAccount(login: any): Observable<UserToken_Model> {
    return new Observable<UserToken_Model>((observer) => {
      let userToken_Model: UserToken_Model = {
        valid: false,
        message: 'Unable to log in with your Microsoft account',
        expiration: new Date()
      }

      if (login && this.validateAudience(login)) {
        if (login.account && login.account.idTokenClaims) {
          this.authService.access_token = login.idToken;
          console.log('microsoft_login', login.idToken);

          this.googleRecaptchaService.execute('microsoft_login').subscribe({
            next: (value: string) => {
              this.authService.googleReCaptchaToken = value;
              //console.log('microsoft_login', this.authService.googleReCaptchaToken);
              this.validAzure().subscribe({
                next: (value: UserToken_Model) => observer.next(value),
                error: (err: any) => observer.error(err),
                complete: () => observer.complete()
              });
            }
          });
        } else {
          observer.next(userToken_Model);
          observer.complete();
        }
      } else {
        observer.next(userToken_Model);
        observer.complete();
      }
    });
  }

  // Validate the audience of the login token
  private validateAudience(login: any): boolean {
    let msalInstance: PublicClientApplication = this.msalService.instance as PublicClientApplication;

    return msalInstance.getConfiguration().auth.clientId == login.account.idTokenClaims.aud;
  }

  // Validate the user token with the Azure web API
  private validAzure(): Observable<UserToken_Model> {
    return new Observable<UserToken_Model>((observer) => {
      this.loginWebApi.ValidateAzure().subscribe(
        {
          next: (userToken: UserToken_Model) => observer.next(userToken),
          error: (err: Error) => observer.error(err),
          complete: () => observer.complete()
        });
    });
  }
}
/*

Verify the Issuer: The response should contain an "issuer" claim that specifies the issuer of the token.
In the case of Azure, the issuer should be the Azure Active Directory (AAD) authority, typically in the format https://sts.windows.net/{tenantId}/.

Validate the Signature: The token should be signed using a cryptographic key, and you need to validate the token's signature to ensure its authenticity.
Azure provides a public key that you can use to verify the token's signature.

Examine the Token Expiration: Each token has an expiration time (the "exp" claim) after which it is no longer considered valid. Ensure that the token has not expired by comparing the expiration time to the current time.

Check Token Issued Time: You can also verify the token's "iat" (issued at) claim to ensure it was issued recently and is not a replay attack.

Validate the Token's Digital Signature: Use the issuer's public key or certificate to validate the token's digital signature. This step ensures that the token has not been tampered with or forged.

  */
