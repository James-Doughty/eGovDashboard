//import { Injectable, NgModule, Renderer2 } from '@angular/core';
//import { GoogleConfiguration } from '../Model/Custom/GoogleConfiguration';
//import { BehaviorSubject, Observable, catchError, filter, map, switchMap, take, tap } from 'rxjs';
//import { HttpClient } from '@angular/common/http';
//import { Google_Configuration_Service } from './Google_Configuration_Service';
//import { ScriptService } from './Script.service';
//import { GoogleAuthService } from './GoogleAuth.service';
//import { ScriptService as CaptchaScriptService } from 'ngx-captcha';
//import { UserToken_Model } from '../Model/Base/UserToken_Model';

//@NgModule({
//  providers: [ScriptService]
//})

//export class Google_Button_Service {
//  private scriptElement: HTMLScriptElement | null = null;
//  private isGoogleSubmittingSubject: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(false);
//  private userTokenSubject: BehaviorSubject<UserToken_Model | null> = new BehaviorSubject<UserToken_Model | null>(null);
//  private googleAuthSubject: BehaviorSubject<any | null> = new BehaviorSubject<any | null>(null);
//  private errorSubject: BehaviorSubject<any> = new BehaviorSubject<any>(null);
//  private renderer: Renderer2 | null = null;
//  private validateUser: boolean = true;

//  // Expose isGoogleSubmitting as an observable
//  public isGoogleSubmitting$: Observable<boolean> = this.isGoogleSubmittingSubject.asObservable();
//  public userToken$: Observable<UserToken_Model | null> = this.userTokenSubject.asObservable();
//  public googleAuth$: Observable<any | null> = this.googleAuthSubject.asObservable();
//  public error$: Observable<any> = this.errorSubject.asObservable();


//  constructor(private google_Configuration_Service: Google_Configuration_Service,
//    private scriptService: ScriptService,
//    private captchaScriptService: CaptchaScriptService,
//    private googleAuthService: GoogleAuthService) {

//  }

//  loadGoogleScript(renderer: Renderer2, validateUser: boolean)
//  {
//    this.validateUser = validateUser;
//    this.google_Configuration_Service.googleConfiguration$.subscribe((results) => {
//      if (results) {
//        this.renderer = renderer;
//        // Load the Google API Script
//        this.scriptElement = this.scriptService.loadJsScript(renderer, results.script_path);
//        this.scriptElement.onload = () => {
//          this.initGoogle(results);
//        };
//        this.initGoogle(results);
//        this.scriptElement.onerror = () => {
//          console.log('Could not load the Google API Script!');
//        };
//      }
//    });
//  }

//  // Initialize Google API after script is loaded
//  private initGoogle(googleConfiguration: GoogleConfiguration) {    
//    console.log('render button');
//     //Callback when Google library is loaded
//     //@ts-ignore
//    window.onGoogleLibraryLoad = () => {
//      if (googleConfiguration) {
//        this.initializeGoogleButton(googleConfiguration.client_id); // Initialize Google button with client ID
//      }
//    };
//  }

//  // Initialize Google Sign-In button
//  private initializeGoogleButton(clientId: string) {
//    // Initialize Google button with client ID
//    // @ts-ignore
//    google.accounts.id.initialize({
//      client_id: clientId,
//      callback: this.loginWithGoogle.bind(this),
//      auto_select: false,
//      cancel_on_tap_outside: true
//    });

//    console.log('render button');
//    // Render Google button
//    // @ts-ignore
//    google.accounts!.id.renderButton(document!.getElementById('google-loginBtn')!, { theme: 'outline', size: 'large', width: 200 });
//    console.log('Google button initialized');
//  }

//  // Handle Google login
//  private loginWithGoogle(account: any) {
//    this.googleAuthSubject.next(account);
//    if (this.validateUser) {
//      this.captchaScriptService.cleanup();
//      this.isGoogleSubmittingSubject.next(true); // Notify observers that Google login is in progress

//      this.googleAuthService.login(account.credential).subscribe({
//        next: (value: UserToken_Model) => {
//          console.log('user token');
//          if (this.scriptElement && this.renderer) {
//            this.scriptService.removeJsScript(this.renderer, this.scriptElement);
//          }
//          this.userTokenSubject.next(value); // Notify parent of user token
//        },
//        error: (err: any) => {
//          console.log('user token error');
//          this.errorSubject.next(err); // Notify parent of error
//        },
//        complete: () => {
//          this.isGoogleSubmittingSubject.next(false); // Notify observers that Google login is complete
//        }
//      });
//    }
//  }

//}
