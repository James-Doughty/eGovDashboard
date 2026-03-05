import { Injectable } from '@angular/core';
import { GoogleConfiguration } from '../Model/Custom/GoogleConfiguration';
import { BehaviorSubject, Observable, catchError, filter, map, switchMap, take, tap } from 'rxjs';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class Google_Configuration_Service {
  private googleConfigurationSubject: BehaviorSubject<GoogleConfiguration | null> = new BehaviorSubject<GoogleConfiguration | null>(null);
  public googleConfiguration$: Observable<GoogleConfiguration | null> = this.googleConfigurationSubject.asObservable();

  constructor(private http: HttpClient) { }

  // Load Google API script based on configuration
  loadGoogleConfiguration(): Observable<void> {
    console.log('loadGoogleConfiguration');
    // Check if configuration is already loaded
    return this.googleConfiguration$
      .pipe(
        take(1), // Take only one emission
        filter(config => !config), // Proceed only if configuration is not already loaded
        switchMap(() => this.http.get<GoogleConfiguration>('/assets/google-configuration.json')), // Fetch configuration
        tap(config => this.googleConfigurationSubject.next(config)), // Cache configuration
        map(() => { }), // Transform to void
        catchError(error => {
          console.error('Error loading Google configuration:', error);
          return [];
        })
      );
  }
}
