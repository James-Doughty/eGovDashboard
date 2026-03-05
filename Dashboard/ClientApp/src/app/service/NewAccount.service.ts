import { Injectable, NgModule } from '@angular/core';
import { HttpClient, HttpHeaders } from "@angular/common/http";
import { GoogleRecaptchaService } from './GoogleRecaptcha';
import { Observable } from 'rxjs';
import { UserToken_Model } from '../Model/Base/UserToken_Model';
import { AuthService } from './Auth.service';
import { NewAccount_WebApi } from '../WebApi/Base/NewAccount_WebApi';
import { New_User_Account_Model } from '../Model/Base/New_User_Account_Model';
import { Action_Result_Model } from '../Model/Base/Action_Result_Model';


@NgModule({
  imports: [NewAccount_WebApi],
})
export class NewAccountService {

  constructor(private newaccount_api: NewAccount_WebApi,
    private authService: AuthService,
    private googleRecaptchaService: GoogleRecaptchaService) {

  }

  // Validate password reset token
  public ValidateToken(token: string): Observable<UserToken_Model> {
    return new Observable<UserToken_Model>((observer) => {
      this.googleRecaptchaService.execute('validate_token').subscribe({
        next: (value: string) => {
          console.log('token', value);
          this.authService.googleReCaptchaToken = value;
          this.newaccount_api.ValidateToken(token).subscribe({
            next: (usertoken: UserToken_Model) => {
              console.log('results', usertoken);
              observer.next(usertoken);
              observer.complete();
            },
            error: (err: any) => observer.error(err),
            complete: () => observer.complete()
          });
        }
      });
    });
  }

  // Reset password
  public Get_User(): Observable<New_User_Account_Model> {
    return new Observable<New_User_Account_Model>((observer) => {
      this.googleRecaptchaService.execute('new_account').subscribe({
        next: (value: string) => {
          console.log('token', value);
          this.authService.googleReCaptchaToken = value;
          this.newaccount_api.Get_User().subscribe({
            next: (usertoken: New_User_Account_Model) => {
              console.log('results', usertoken);
              observer.next(usertoken);
              observer.complete();
            },
            error: (err: any) => observer.error(err),
            complete: () => observer.complete()
          });
        }
      });
    });
  }

  // Update password
  public Save(userToken_Model: New_User_Account_Model): Observable<Action_Result_Model> {
    return new Observable<Action_Result_Model>((observer) => {
      this.googleRecaptchaService.execute('new_account').subscribe({
        next: (value: string) => {
          console.log('token', value);
          this.authService.googleReCaptchaToken = null;
          this.newaccount_api.Save(userToken_Model).subscribe({
            next: (results: Action_Result_Model) => {
              console.log('results', results, observer);
              observer.next(results);
              observer.complete();
            },
            error: (err: any) => observer.error(err),
            complete: () => observer.complete()
          });
        }
      });
    });
  }
}
