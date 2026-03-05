import { Injectable } from '@angular/core';
import { HttpInterceptor, HttpRequest, HttpHandler, HttpEvent, HttpResponse, HttpEventType, HttpErrorResponse } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { AuthService } from '../service/Auth.service';
import { Router } from '@angular/router';

@Injectable()
export class TokenInterceptor implements HttpInterceptor {

  constructor(private authService: AuthService, private router: Router) {

  }


  intercept(request: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    // Intercept the request before it is sent
    const modifiedRequest = this.handleRequest(request);

    // Intercept the response after it is received
    return next.handle(modifiedRequest).pipe(
      tap((event: HttpEvent<any>) => {
        if (event.type === HttpEventType.Response) {
          this.handleResponse(event);
        }
      }, (error) => {
        if (error instanceof HttpErrorResponse && error.status === 401) {
          // Unauthorized (401) error handling: Redirect to the login page
          this.router.navigate(['/']); // Replace with your login route
        }
      })
    );
  }
  private handleRequest(request: HttpRequest<any>): HttpRequest<any> {
    // Add the authorization token to the request headers
    const token = this.authService.access_token;
    console.log('request', token);
    if (token) {
      request = request.clone({
        setHeaders: {
          Authorization: `Bearer ${token}`
        }
      });
    }

    console.log('reCAPTCHA', this.authService.googleReCaptchaToken);
    // Add the Google reCAPTCHA token to the request headers
    const recaptchaToken = this.authService.googleReCaptchaToken;
    if (recaptchaToken) {
      request = request.clone({
        setHeaders: {
          'X-Recaptcha-Token': recaptchaToken
        }
      });
    }
    return request;
  }

  private handleResponse(response: HttpResponse<any>): void {
    // Check if the response contains the Authorization header
    const authHeader = response.headers.get('Authorization');
    console.log('authHeader', authHeader);
    if ((authHeader && authHeader.startsWith('Bearer') && response.body.expiration)) {
      // Extract the token from the Authorization header
      const token = authHeader.split(' ')[1];
      this.authService.access_token = token;
      console.log('response', response.body.expiration);
      this.authService.setRefreshToken(response.body.expiration);
      // Store the token in localStorage
    }
  }
}
