import { NgModule } from '@angular/core';
import { PasswordReset_WebApi } from '../WebApi/Base/PasswordReset_WebApi';
import { GoogleRecaptchaService } from './GoogleRecaptcha';
import { Observable, switchMap, tap } from 'rxjs';
import { UserToken_Model } from '../Model/Base/UserToken_Model';
import { AuthService } from './Auth.service';


@NgModule({
  imports: [PasswordReset_WebApi]
})
export class PasswordResetService {

  constructor(private passwordreset_api: PasswordReset_WebApi,
    private authService: AuthService,
    private googleRecaptchaService: GoogleRecaptchaService) {

  }

  // Validate password reset token
  public InvalidateToken(token: string): Observable<UserToken_Model> {
    return this.googleRecaptchaService.execute('invalidate_token').pipe(
      tap((value: string) => {
        console.log('token', value);
        this.authService.googleReCaptchaToken = value;
      }),
      switchMap(() => this.passwordreset_api.InvalidateToken(token)),
      tap((usertoken: UserToken_Model) => console.log('results', usertoken))
    );
  }

  // Validate password reset token
  public ValidateToken(token: string): Observable<UserToken_Model> {
    return this.googleRecaptchaService.execute('validate_token').pipe(
      tap((value: string) => {
        console.log('token', value);
        this.authService.googleReCaptchaToken = value;
      }),
      switchMap(() => this.passwordreset_api.ValidateToken(token)),
      tap((usertoken: UserToken_Model) => console.log('results', usertoken))
    );
  }

  // Reset password
  public Reset(email: string): Observable<UserToken_Model> {
    return this.googleRecaptchaService.execute('reset_password').pipe(
      tap((value: string) => {
        console.log('token', value);
        this.authService.googleReCaptchaToken = value;
      }),
      switchMap(() => this.passwordreset_api.Reset(email)),
      tap((usertoken: UserToken_Model) => console.log('results', usertoken))
    );
  }

  // Check if password has been used before
  public Password_Used_Before(password: string): Observable<boolean> {
    return this.googleRecaptchaService.execute('reset_password').pipe(
      tap((value: string) => {
        console.log('token', value);
        this.authService.googleReCaptchaToken = null;
      }),
      switchMap(() => this.passwordreset_api.Password_Used_Before(password)),
      tap((results: boolean) => console.log('results', results))
    );
  }

  // Update password
  public Update_Password(password: string): Observable<UserToken_Model> {
    return this.googleRecaptchaService.execute('reset_password').pipe(
      tap((value: string) => {
        console.log('token', value);
        this.authService.googleReCaptchaToken = null;
      }),
      switchMap(() => this.passwordreset_api.Update_Password(password)),
      tap((results: UserToken_Model) => console.log('results', results))
    );
  }
}
