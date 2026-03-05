import { Injectable, NgModule } from '@angular/core';
import { Login_WebApi } from '../WebApi/Base/Login_WebApi';
import { Forms_Login_Model } from '../Model/Base/Forms_Login_Model';
import { GoogleRecaptchaService } from './GoogleRecaptcha';
import { UserToken_Model } from '../Model/Base/UserToken_Model';
import { Observable, switchMap } from 'rxjs';
import { AuthService } from './Auth.service';

@NgModule({
  imports: [Login_WebApi],
  providers: []
})
export class FormsAuthService {

  constructor(
    private loginWebApi: Login_WebApi,
    private authService: AuthService,
    private googleRecaptchaService: GoogleRecaptchaService
  ) { }

  /**
   * Performs user login using the provided email and password.
   * @param email User's email.
   * @param password User's password.
   * @returns An Observable emitting UserToken_Model upon successful login.
   */
  public login(email: string, password: string): Observable<UserToken_Model> {
    // Reset access token and reCAPTCHA token
    this.authService.access_token = null;
    this.authService.googleReCaptchaToken = null;

    // Execute reCAPTCHA and proceed with login validation
    return this.googleRecaptchaService.execute('forms_login').pipe(
      switchMap((value: string) => {
        // Store reCAPTCHA token
        this.authService.googleReCaptchaToken = value;

        // Create the login model
        const loginModel: Forms_Login_Model = {
          userName: email,
          password: password
        };

        // Perform login validation
        return this.loginWebApi.ValidateForms(loginModel);
      })
    );
  }

}
