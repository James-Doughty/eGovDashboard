import {  Component, ElementRef, ViewChild } from '@angular/core';
import { Router } from '@angular/router';
import { InvisibleReCaptchaComponent, } from 'ngx-captcha';
import { AuthService } from './service/Auth.service';
import { InactivityLogoutService } from './service/InactivityLogoutService.service';
import { Observable, debounceTime, fromEvent, merge, tap } from 'rxjs';

@Component({
    selector: 'app-root',
    templateUrl: './app.component.html',
    styleUrls: ['./app.component.scss'],
    providers: [],
    standalone: false
})
export class AppComponent {
  @ViewChild('captchaElem', { static: false }) captchaElem: InvisibleReCaptchaComponent | undefined;
  @ViewChild('langInput', { static: false }) langInput: ElementRef | undefined;

  title = 'Dashboard';

  loginStatus$: Observable<boolean>; // Observable for login status
  private userActivitySubscription: any; // Subscription for user activity events

  constructor(
    private authService: AuthService,
    private inactivityLogoutService: InactivityLogoutService,
    private router: Router
  ) {
    // Initialize the login status observable
    this.loginStatus$ = this.authService.loginStatus$.pipe(
      tap(loggedIn => {
        console.log('loginStatus$', loggedIn);
        if (loggedIn) {
          this.router.navigate(['dashboard']);
          this.inactivityLogoutService.resetTimer();
        }
      })
    );
  }

  ngOnInit() {
    this.loginStatus$.subscribe();
    // Initialize user activity event listeners
    this.setupUserActivityListeners();
  }

  ngOnDestroy() {
    // Unsubscribe from user activity events
    if (this.userActivitySubscription) {
      this.userActivitySubscription.unsubscribe();
    }
  }

  //Check for inactivity while the user is on the page.
  private setupUserActivityListeners = () => {
    // Combine mousemove and keydown events with debounce
    const mousemove$ = fromEvent(document, 'mousemove');
    const keydown$ = fromEvent(document, 'keydown');

    // Merge both events into a single observable and debounce
    this.userActivitySubscription = merge(mousemove$, keydown$).pipe(
      debounceTime(300), // Debounce to prevent excessive reset calls
      tap(() => this.inactivityLogoutService.resetTimer())
    ).subscribe();
  }
}







//  public isLoggedIn: boolean = false;
/*
  constructor(private authService: AuthService,
    private inactivityLogoutService: InactivityLogoutService,
    private router: Router) { }

  ngOnInit() {
    //this.authService.access_token = null;
    this.authService.loginStatus$.subscribe(loggedIn => {
      if (loggedIn) {
        this.router.navigate(['dashboard']);
        this.inactivityLogoutService.resetTimer();
      }
    });

    // Listen to user events that indicate activity (e.g., mousemove, keydown, etc.)
    ['mousemove', 'keydown'].forEach(eventName => {
      window.addEventListener(eventName, () => {
        this.inactivityLogoutService.resetTimer();
      });
    });    
  }*/
