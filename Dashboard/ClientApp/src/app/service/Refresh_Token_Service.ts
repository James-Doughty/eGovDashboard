import { Injectable, NgModule } from "@angular/core";
import { RefreshToken_WebApi } from "../WebApi/Base/RefreshToken_WebApi";
import { Observable, catchError, of, tap } from "rxjs";

@Injectable({
  providedIn: 'root'
})
@NgModule({
  imports: [RefreshToken_WebApi],
  providers: [RefreshToken_WebApi]
})

export class Refresh_Token_Service {
  private tokenExpirationTime: Date | null = null; // Expiration time of access token
  private timeoutHandler: any = null; // Timeout handler for token refresh
  public isPosting: boolean = false; // Flag to track if a token refresh request is in progress
  private access_token: string | null | undefined; // Key for accessing token in sessionStorage

  constructor(private refreshToken_WebApi: RefreshToken_WebApi) {

  }

  public generate() {
    return this.refreshToken_WebApi.Generate();
  }

  // Set the refresh token and schedule refresh if necessary
  public setRefreshToken(expirationTime: string) {
    console.log('setRefreshToken', expirationTime); // Log refreshed token information
    const expirationDate = new Date(expirationTime);
    const currentDate = new Date();

    this.tokenExpirationTime = expirationDate;

    // Calculate the time difference in minutes between the expiration date and the current date
    const minutesDiff = Math.floor((expirationDate.getTime() - currentDate.getTime()) / 60000 * 0.9);
    console.log('minutesDiff', minutesDiff);
    // Clear any existing token refresh timeout
    clearTimeout(this.timeoutHandler);

    // Schedule a new token refresh timeout if token not expired
    console.log('setRefreshToken', expirationDate, currentDate, expirationDate > currentDate);
    if (expirationDate > currentDate) {
      this.timeoutHandler = setTimeout(() => {
        this.refreshTokenIfNeeded(this.access_token); // Refresh token if needed
      }, minutesDiff * 60 * 1000); // Convert minutes to milliseconds
    }
  }

  // Refresh the token if expiration time is reached
  public refreshTokenIfNeeded = (access_token: string | null | undefined) => {
    this.access_token = access_token;
    if (this.timeoutHandler == null && this.access_token != null)
      if (this.tokenExpirationTime) {
        console.log('refreshTokenIfNeeded', this.tokenExpirationTime, new Date(), this.tokenExpirationTime >= new Date());
      }
    if (this.tokenExpirationTime && this.tokenExpirationTime >= new Date()) {
      console.log('RefreshToken', this.tokenExpirationTime, new Date()); // Log refreshed token information
      this.refreshToken(); // Refresh the token
    }
  }

  // Refresh the token
  public refreshToken = () => {
    console.log('access_token', this.access_token); // Log refreshed token information
    if (this.access_token != null && !this.isPosting) {
      this.isPosting = true;
      this.generate().pipe(
        tap((e) => {
          this.isPosting = false;
        }),
        catchError(this.handleError<any>('refreshToken'))
      ).subscribe();

      //this.refreshToken_WebApi.Generate().pipe(
      //  tap((e) => {
      //    this.isPosting = false;
      //  }),
      //  catchError(this.handleError<any>('refreshToken'))
      //).subscribe();
    }
  }

  private handleError<T>(operation = 'operation', result?: T) {
    return (error: any): Observable<T> => {
      console.error(error);
      return of(result as T);
    };
  }
}
