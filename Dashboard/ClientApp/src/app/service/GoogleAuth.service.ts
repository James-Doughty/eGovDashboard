import { Injectable, NgModule } from '@angular/core';
import { jwtDecode } from "jwt-decode";
import { Observable, of, switchMap } from 'rxjs';
import { Google_Login_Model } from '../Model/Base/Google_Login_Model';
import { UserToken_Model } from '../Model/Base/UserToken_Model';
import { Login_WebApi } from '../WebApi/Base/Login_WebApi';
import { AuthService } from './Auth.service';
import { GoogleRecaptchaService } from './GoogleRecaptcha';

@NgModule({
  imports: [Login_WebApi]
})
export class GoogleAuthService {
  constructor(
    private loginWebApi: Login_WebApi,
    private authService: AuthService,
    private googleRecaptchaService: GoogleRecaptchaService
  ) { }

  /**
   * Performs login using Google credentials and validates with the backend.
   * @param credential Google credentials object.
   * @returns An Observable emitting UserToken_Model after successful login validation.
   */
  login(credential: any): Observable<UserToken_Model> {
    // Reset access token and reCAPTCHA token
    this.authService.access_token = null;
    this.authService.googleReCaptchaToken = null;

    // Extract email and userId from Google credential using jwt-decode
    const email = this.getEmail(credential);
    const userId = this.getUserId(credential);

    if (email) {
      // Create the login model using extracted email and userId
      const login_Model: Google_Login_Model = {
        email: email,
        userId: userId,
      };

      // Execute reCAPTCHA and proceed with Google login validation
      return this.googleRecaptchaService.execute('google_login').pipe(
        switchMap((value: string) => {
          // Store reCAPTCHA token
          this.authService.googleReCaptchaToken = value;
          // Perform login validation with the backend
          return this.loginWebApi.ValidateGoogle(login_Model);
        })
      );
    } else {
      // If email is not available in Google credentials
      const userToken_Model: UserToken_Model = {
        valid: false,
        message: 'Unable to log in with your Google account',
        expiration: new Date()
      };
      return of(userToken_Model);
    }
  }

  /**
   * Extracts email from Google credential.
   * @param credential Google credentials object.
   * @returns Extracted email or null.
   */
  getEmail(credential: any) {
    var decoded: any = jwtDecode(credential);
    if (decoded && decoded.email) {
      return decoded.email;
    }
    return null;
  }

  /**
   * Extracts userId from Google credential.
   * @param credential Google credentials object.
   * @returns Extracted userId or null.
   */
  getUserId(credential: any) {
    var decoded: any = jwtDecode(credential);
    if (decoded && decoded.sub) {
      return decoded.sub;
    }
    return null;
  }
}
