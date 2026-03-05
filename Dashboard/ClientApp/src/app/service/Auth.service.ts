import { Injectable, NgModule } from '@angular/core';
import { catchError, Observable, of, Subject, tap } from 'rxjs';
import { RefreshToken_WebApi } from '../WebApi/Base/RefreshToken_WebApi';
import { Refresh_Token_Service } from './Refresh_Token_Service';

@Injectable({
  providedIn: 'root'
})
@NgModule({
  imports: [Refresh_Token_Service],
  providers: [Refresh_Token_Service]
})

export class AuthService {
  private loginStatus = new Subject<boolean>(); // Subject to emit login status changes
  //private timeoutHandler: any = null; // Timeout handler for token refresh
  private readonly ACCESS_TOKEN_KEY = 'access_token'; // Key for accessing token in sessionStorage
  private RECAPTCHA_TOKEN_KEY: string | null = null; // Key for accessing reCAPTCHA token
  //private tokenExpirationTime: Date | null = null; // Expiration time of access token
  //public isPosting: boolean = false; // Flag to track if a token refresh request is in progress

  loginStatus$ = this.loginStatus.asObservable(); // Observable to subscribe to login status changes

  //constructor(private refreshToken_WebApi: RefreshToken_WebApi) { }
  constructor(private refresh_Token_Service: Refresh_Token_Service) { }

  // Check if the user is logged in
  public get isLoggedIn(): boolean {
    //if (this.timeoutHandler == null && this.access_token != null) {
    //  this.refreshTokenIfNeeded(); // Refresh token if needed
    //}
    this.refresh_Token_Service.refreshTokenIfNeeded(this.access_token);
    return this.access_token !== null;
  }

  // Get the access token from sessionStorage
  get access_token(): string | null {
    return sessionStorage.getItem(this.ACCESS_TOKEN_KEY);
  }

  // Set the access token in sessionStorage
  set access_token(value: string | null) {
    if (value) {
      sessionStorage.setItem(this.ACCESS_TOKEN_KEY, value);
    } else {
      console.trace('access_token getter called');
      console.log('remove token');
      sessionStorage.removeItem(this.ACCESS_TOKEN_KEY);
    }
  }

  // Get the Google reCAPTCHA token from sessionStorage
  get googleReCaptchaToken(): string | null {
    return this.RECAPTCHA_TOKEN_KEY;
  }

  // Set the Google reCAPTCHA token in sessionStorage
  set googleReCaptchaToken(value: string | null) {
    this.RECAPTCHA_TOKEN_KEY = value;
  }

  // Set the refresh token and schedule refresh if necessary
  public setRefreshToken(expirationTime: string) {
    this.refresh_Token_Service.setRefreshToken(expirationTime);
  }

  // Emit the login status to subscribers
  public emitLoginStatus = (loggedIn: boolean) => {
    this.loginStatus.next(loggedIn);
  }
}






//// Set the refresh token and schedule refresh if necessary
//public setRefreshToken(expirationTime: string) {
//  console.log('setRefreshToken', expirationTime); // Log refreshed token information
//  const expirationDate = new Date(expirationTime);
//  const currentDate = new Date();

//  this.tokenExpirationTime = expirationDate;

//  // Calculate the time difference in minutes between the expiration date and the current date
//  const minutesDiff = Math.floor((expirationDate.getTime() - currentDate.getTime()) / 60000 * 0.9);
//  console.log('minutesDiff', minutesDiff);
//  // Clear any existing token refresh timeout
//  clearTimeout(this.timeoutHandler);

//  // Schedule a new token refresh timeout if token not expired
//  console.log('setRefreshToken', expirationDate,  currentDate, expirationDate > currentDate);
//  if (expirationDate > currentDate) {
//    this.timeoutHandler = setTimeout(() => {
//      this.refreshTokenIfNeeded(); // Refresh token if needed
//    }, minutesDiff * 60 * 1000); // Convert minutes to milliseconds
//  }
//}
//// Refresh the token if expiration time is reached
//private refreshTokenIfNeeded = () => {
//  if (this.tokenExpirationTime) {
//    console.log('refreshTokenIfNeeded', this.tokenExpirationTime, new Date(), this.tokenExpirationTime >= new Date());
//  }
//  if (this.tokenExpirationTime && this.tokenExpirationTime >= new Date()) {
//    console.log('RefreshToken', this.tokenExpirationTime, new Date()); // Log refreshed token information
//    this.refreshToken(); // Refresh the token
//  }
//}

//// Refresh the token
//private refreshToken = () => {
//  console.log('access_token', this.access_token); // Log refreshed token information
//  if (this.access_token != null && !this.isPosting) {
//    this.isPosting = true;
//    this.refresh_Token_Service.generate().pipe(
//      tap((e) => {
//        this.isPosting = false;
//      }),
//      catchError(this.handleError<any>('refreshToken'))
//    ).subscribe();

//    //this.refreshToken_WebApi.Generate().pipe(
//    //  tap((e) => {
//    //    this.isPosting = false;
//    //  }),
//    //  catchError(this.handleError<any>('refreshToken'))
//    //).subscribe();
//  }
//}

//private handleError<T>(operation = 'operation', result?: T) {
//  return (error: any): Observable<T> => {
//    console.error(error);
//    return of(result as T);
//  };
//}
