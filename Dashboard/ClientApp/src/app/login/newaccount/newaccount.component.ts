import { Component, Renderer2 } from '@angular/core';

import { ActivatedRoute, Router } from '@angular/router';
import { AuthService } from '../../service/Auth.service';
import { UserToken_Model } from '../../Model/Base/UserToken_Model';
import { NewAccountService } from '../../service/NewAccount.service';
import { MatDialog } from '@angular/material/dialog';
import { PopupMessageComponent } from '../../popup-message/popup-message.component';
import { New_User_Account_Model } from '../../Model/Base/New_User_Account_Model';
import { FormsModule } from '@angular/forms';
import { GoogleAuthService } from '../../service/GoogleAuth.service';
import { MicrosoftAuthService } from '../../service/MicrosoftAuth.service';
import { ScriptService as CaptchaScriptService } from 'ngx-captcha';
import { GoogleConfiguration } from '../../Model/Custom/GoogleConfiguration';
import { PasswordComplexityDirective } from '../../directive/password-complexity.directive';

@Component({
    selector: 'newaccount',
    imports: [FormsModule, MicrosoftAuthService, GoogleAuthService, NewAccountService, PasswordComplexityDirective],
    providers: [PopupMessageComponent, PasswordComplexityDirective],
    templateUrl: './newaccount.component.html',
    styleUrls: ['./newaccount.component.scss']
})
export class NewAccountComponent {
  private _isLoading: boolean | null = false;
  private _validtoken: boolean | null | undefined = false;
  public userAccount: New_User_Account_Model | null | undefined;
  private _password: string | null | undefined = null;
  private _confirm_password: string | null | undefined = null;
  private googleConfiguration: GoogleConfiguration | null = null;

  public get isGoogleLinked() {
    return this.userAccount?.userId
  }

  public get isMicrosoftLinked() {
    return this.userAccount?.oid
  }

  public get isLoading() {
    return this._isLoading;
  }

  public get first_name() {
    return this.userAccount?.firstName;
  }
  public get last_name() {
    return this.userAccount?.lastName;
  }

  public get password() {
    return this._password;
  }
  public set password(value: string | null | undefined) {
    this._password = value;
  }

  public get confirm_password() {
    return this._confirm_password;
  }
  public set confirm_password(value: string | null | undefined) {
    this._confirm_password = value;
  }
  

  constructor(private route: ActivatedRoute,
    private router: Router,
    private authService: AuthService,
    private newAccountService: NewAccountService,
    private googleAuthService: GoogleAuthService,
    private microsoftAuthService: MicrosoftAuthService,
    private captchaScriptService: CaptchaScriptService,
    private dialog: MatDialog,
    private passwordComplexityDirective: PasswordComplexityDirective
  ) {
  }

  ngOnInit() {
    this.route.params.subscribe(params => {
      const id = params['id'];
      this.authService.access_token = null;
      localStorage.clear();
      sessionStorage.clear();
      this.userAccount = {
        id: null,
        firstName: null,
        lastName: null,
        email: null,
        oid: null,
        tid: null,
        password: null,
        userId: null
      };
      this._isLoading = true;
      this.newAccountService.ValidateToken(id).subscribe({
        next: (userToken: UserToken_Model) => this.handleResponse(userToken),
        error: (err: any) => this.handleGenericError()
      });
    });
  }

  // Initialize Google API after script is loaded
  initGoogle() {
    // Callback when Google library is loaded
    // @ts-ignore
    window.onGoogleLibraryLoad = () => {
      if (this.googleConfiguration) {
        this.initializeGoogleButton(this.googleConfiguration.client_id); // Initialize Google button with client ID
      }
    };
  }

  // Initialize Google Sign-In button
  initializeGoogleButton(clientId: string) {
    // Initialize Google button with client ID
    // @ts-ignore
    google.accounts.id.initialize({
      client_id: clientId,
      callback: this.loginWithGoogle.bind(this),
      auto_select: false,
      cancel_on_tap_outside: true
    });

    // Render Google button
    // @ts-ignore
    google.accounts!.id.renderButton(document!.getElementById('google-loginBtn')!, { theme: 'outline', size: 'large', width: 200 });
    console.log('Google button initialized', document!.getElementById('google-loginBtn'));
  }

  private handleResponse(userToken: UserToken_Model) {
    this._validtoken = userToken.valid;
    this._isLoading = false;
    if (this._validtoken)
    {
      this.getUser();
    }
    else {
      this.showResults(userToken, userToken.valid ? "Message Sent" : "Error", true);
    }
  }

  private handleGenericError() {
    this._isLoading = false;
    let userToken: UserToken_Model = {
      message: "This link has expired or invalid",
      valid: false,
      expiration: new Date()
    };
    this.showResults(userToken, "Error", true);
  }

  private getUser() {
    this.newAccountService.Get_User().subscribe({
      next: (userAccount: New_User_Account_Model) => {
        this.userAccount = userAccount
      },
      error: (err: any) => this.handleGenericError()
    });
  }

  showResults(token: UserToken_Model, title: string, redirect: boolean) {
    // After receiving the response message, open the popup
    const dialogRef = this.dialog.open(PopupMessageComponent, {
      data: {
        message: token.message,
        title: title
      }
    });

    // Handle the close event of the popup
    dialogRef.afterClosed().subscribe((result: any) => {
      // Perform any necessary actions after the popup is closed
      if (redirect) {
        this.router.navigate(['/']);
      }
    });
  }

  showSaveResults(message:string | null| undefined, title: string, redirect: boolean) {
    // After receiving the response message, open the popup
    const dialogRef = this.dialog.open(PopupMessageComponent, {
      data: {
        message: message,
        title: title
      }
    });

    // Handle the close event of the popup
    dialogRef.afterClosed().subscribe((result: any) => {
      // Perform any necessary actions after the popup is closed
      if (redirect) {
        this.router.navigate(['/']);
      }
    });
  }


  // Handle Google login
  loginWithGoogle(account: any) {
    this.captchaScriptService.cleanup();
    if (this.userAccount) {
      this.userAccount.email = this.googleAuthService.getEmail(account.credential);
      this.userAccount.userId = this.googleAuthService.getUserId(account.credential);
    }
  }

  // Handle Microsoft login
  loginWithMicrosoft() {
    this.captchaScriptService.cleanup();

    this.microsoftAuthService.getAccount().subscribe({
      next: (value: any) => {
        if (value && this.userAccount) {
          this.userAccount.oid = value.idTokenClaims.oid;
          this.userAccount.tid = value.idTokenClaims.tid;
        }
      },
      error: (err: any) => {

      }
    });
  }

  unlinkMicrosoftAccount = () => {
    if (this.userAccount) {
      this.userAccount.oid = null;
      this.userAccount.tid = null;
    }
  }

  unlinkGoogleAccount = () => {
    if (this.userAccount) {
      this.userAccount.email = null;
      this.userAccount.userId = null;
    }
  }

  save = () => {
    if (this.userAccount) {
      this.userAccount.password = this.password;
      this.newAccountService.Save(this.userAccount).subscribe((result) => {
        if (result.valid) {
          this.userAccount = result.object;
          this.showSaveResults(result.message, 'New Account', true);
        }
        else {
          this.showSaveResults(result.message, 'Error Creating New Account', true);
        }
      });
    }
  }

  public passwordRequirement = () => {
    return this.passwordComplexityDirective.requirement;
  }

}
