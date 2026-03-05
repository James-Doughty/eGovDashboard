import { Injectable, NgModule, Renderer2 } from '@angular/core';
import { ReCaptchaV3Service } from 'ngx-captcha';
import { catchError, from, map, Observable, switchMap, throwError } from 'rxjs';
import { GoogleConfiguration } from '../Model/Custom/GoogleConfiguration';
import { ScriptService } from './Script.service';
import { Google_Configuration_Service } from './Google_Configuration_Service';

@NgModule({
})
export class GoogleRecaptchaService {
  private _siteKey: string | undefined;
  public token?: string;
  private googleConfiguration: GoogleConfiguration | null = null;
  private scriptElement: HTMLScriptElement | null = null;

  public get siteKey(): string | undefined {
    return this._siteKey;
  }
  public set siteKey(value: string | undefined) {
    this._siteKey = value;
  }

  constructor(private scriptService: ScriptService,
    private google_Configuration_Service: Google_Configuration_Service,
    private reCaptchaV3Service: ReCaptchaV3Service) {
  }

  // Get the site key
  getSiteKey(): Observable<string | undefined> {
    if (this._siteKey) {
      return from(Promise.resolve(this._siteKey));
    }
    return from(fetch('/assets/google-configuration.json')).pipe(
      switchMap((response) => response.json()),
      map((json) => {
        this._siteKey = json.recaptcha;
        return this._siteKey;
      }),
      catchError((error) => throwError(() => new Error('Failed to fetch site key')))
    );
  }

  // Perform an action with recaptcha
  execute(action: string): Observable<string> {
    return this.getSiteKey().pipe(
      switchMap((siteKey) => {
        if (!action) {
          return throwError(() => new Error('Action is not set'));
        }
        if (!siteKey) {
          return throwError(() => new Error('Site key is not set'));
        }

        return from(this.reCaptchaV3Service.executeAsPromise(siteKey, action)).pipe(
          map((token) => {
            this.token = token;
            return token;
          }),
          catchError((error) => throwError(() => new Error('Recaptcha execution failed')))
        );
      })
    );
  }

  // Load Google API script based on configuration
  loadGoogleRecaptcha() {
    this.google_Configuration_Service.loadGoogleConfiguration().subscribe(() => {
      this.google_Configuration_Service.googleConfiguration$.subscribe((results) => {
        if (results?.recaptcha) {
          this.siteKey = results.recaptcha;
          this.initializeRecaptcha();
        }
      })
    });
  }

  initializeRecaptcha() {
    this.execute('login').subscribe({
      next: () => {
        // Handle the result if necessary
      }
    });
  }

}



//fetch('/assets/google-configuration.json').then(response => response.json())
//  .then(json => {
//    // Store Google configuration for later use
//    this.googleConfiguration = {
//      client_id: json.client_id,
//      recaptcha: json.recaptcha,
//      script_path: json.script_path
//    };
//    this.siteKey = this.googleConfiguration.recaptcha;
//    this.initializeRecaptcha();
//  });
