/*
TESTED 6/12/2024
*/
import { ChangeDetectorRef, Component, ElementRef, EventEmitter, Output, ViewChild } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { FormsAuthService } from '../../service/FormsAuth.service';
import { MicrosoftAuthService } from '../../service/MicrosoftAuth.service';
import { GoogleAuthService } from '../../service/GoogleAuth.service';
import { UserToken_Model } from '../../Model/Base/UserToken_Model';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { PopupMessageComponent } from '../../popup-message/popup-message.component';
import { ScriptService as CaptchaScriptService } from 'ngx-captcha';
import { AuthService } from '../../service/Auth.service';
import { GoogleRecaptchaService } from '../../service/GoogleRecaptcha';
import { UserPayloadService } from '../../service/UserPayload.service';
import { Subject, catchError, of, switchMap, takeUntil } from 'rxjs';
import { ForgotaccountComponent } from '.././forgotaccount/forgotaccount.component';
import { SignupComponent } from '.././signup/signup.component';
import { MerchantService } from '../../service/Merchant.service';
import { LoginPage } from '../../Model/Custom/LoginPage';
import { TwilioService } from '../../service/Twilio.service';
import { TwoFactorAuthenticationComponent } from '../twofactorauthentication/twofactorauthentication.component';
import { User_Account_Model } from '../../Model/Base/User_Account_Model';
import { UserAccountService } from '../../service/UserAccount.service';
import { VerificationCheckResource_Model } from '../../Model/Base/VerificationCheckResource_Model';
import { GoogleSignInComponent } from '../googlesignin/googlesignin.component';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';

@Component({
    selector: 'login',
    imports: [FormsModule, RouterModule, MatDialogModule, MicrosoftAuthService,
        GoogleAuthService, FormsAuthService, TwilioService, UserAccountService,
        ForgotaccountComponent, SignupComponent, MerchantService, TwoFactorAuthenticationComponent,
        GoogleSignInComponent, MatInputModule, MatFormFieldModule],
    providers: [],
    templateUrl: './login.component.html',
    styleUrls: ['./login.component.scss']
})
export class LoginComponent {
  @ViewChild('loginForm') loginForm: NgForm | undefined = undefined;
  @ViewChild('emailInput') emailField: ElementRef | undefined = undefined;
  @ViewChild('passwordInput') passwordField: ElementRef | undefined =  undefined;

  public LoginPage = LoginPage;

  public emailAutofilled: boolean = false;
  public passwordAutofilled: boolean = false;

  private _isFormsSubmitting = false;
  private _isMicrosoftSubmitting = false;
  private _isGoogleSubmitting = false;
  private _isFormSubmitted = false;
  private _email: string = '';
  private _password: string = '';

  private destroy$ = new Subject<void>();

  @Output() pageChange = new EventEmitter<LoginPage>();

  constructor(
    private formsAuthService: FormsAuthService,
    private microsoftAuthService: MicrosoftAuthService,
    private googleAuthService: GoogleAuthService,
    private dialog: MatDialog,
    private cdr: ChangeDetectorRef,
    private captchaScriptService: CaptchaScriptService,
    private authService: AuthService,
    private googleRecaptchaService: GoogleRecaptchaService,
    private userPayloadService: UserPayloadService,
    private merchantService: MerchantService,
    private userService: UserAccountService
  ) { }

  get isFormsSubmitting(): boolean {
    return this._isFormsSubmitting;
  }

  get isMicrosoftSubmitting(): boolean {
    return this._isMicrosoftSubmitting;
  }

  get isGoogleSubmitting(): boolean {
    return this._isGoogleSubmitting;
  }

  get isFormSubmitted(): boolean {
    return this._isFormSubmitted;
  }

  get email(): string {
    return this._email;
  }

  set email(value: string) {
    this._email = value;
    this.emailAutofilled = false;
  }

  get password(): string {
    return this._password;
  }

  set password(value: string) {
    
    this._password = value;
  }

  ngOnInit() {
    this.loadGoogleScript();
    sessionStorage.clear();
  }

  ngOnDestroy() {
    this.destroy$.next();
    this.destroy$.complete();
  }

  //Initialize the google button and recaptcha
  loadGoogleScript = () => {
    this.googleRecaptchaService.loadGoogleRecaptcha();
  }

  handleCredentialResponse(account: any) {
      this.googleAuthService.login(account.credential).subscribe({
        next: (value: UserToken_Model) => {
          value && this.handleUpdateResponse(value, false); 
        },
        error: (error: any) => {
          error && this.handleError(error);
        },
        complete: () => {
          this._isGoogleSubmitting = false;
        }
      });
  }

  //Login in with user name and password
  login = () => {
    this.captchaScriptService.cleanup();
    this._isFormSubmitted = true;
    if (this.email && this.password) {
      this._isFormsSubmitting = true;

      this.formsAuthService.login(this.email, this.password)
        .pipe(
          takeUntil(this.destroy$),
          catchError((error) => {
            this.handleError(error);
            return of(null);
          })
        )
        .subscribe((token) => token && this.handleUpdateResponse(token, true));
    }
  }

  //Login with Microsoft
  loginWithMicrosoft =() => {
    this.captchaScriptService.cleanup();
    this._isMicrosoftSubmitting = true;

    this.microsoftAuthService.login()
      .pipe(
        takeUntil(this.destroy$),
        catchError((error) => {
          this.handleError(error);
          return of(null);
        })
      )
      .subscribe((token) => token && this.handleUpdateResponse(token, false));
  }

  //See if the user is valid, if thet used username/password show the 2FA
  handleUpdateResponse = (token: UserToken_Model, show2fa: boolean) => {
    console.log('response', token);
    if (token.message !== null && !token.valid) {
      this.showResults(token);
    } else if (token.valid) {
      this.userPayloadService.get_User(false)
        .pipe(
          switchMap(() => show2fa ? this.userService.current() : of(null)),
          takeUntil(this.destroy$)
        )
        .subscribe((user) => {
          if (show2fa && user) {
            this.show2FA(user);
          } else {
            this.authService.emitLoginStatus(this.authService.isLoggedIn);
          }
        });
    } else {
      this.resetForm();
    }
  };

  //Display any errors
  handleError = (error: any) => {
    console.error(error);
    this.resetForm();
    this.showResults({ valid: false, expiration: null, message: 'Unable to login, please try again.' });
  };

  //Reset the form to defalt settings
  resetForm = () => {
    this._isFormSubmitted = false;
    this._isFormsSubmitting = false;
    this._isMicrosoftSubmitting = false;
    this._isGoogleSubmitting = false;
    this.password = '';
    this.cdr.detectChanges();
  }

  //Show the user 2FA and if valid let them continue
  show2FA = (user_account: User_Account_Model) => {
    const dialogRef = this.dialog.open(TwoFactorAuthenticationComponent, { data: { user_account } });

    dialogRef.afterClosed()
      .pipe(takeUntil(this.destroy$))
      .subscribe((result: VerificationCheckResource_Model) => {
        if (result && result.valid) {
          this.authService.emitLoginStatus(this.authService.isLoggedIn);
        } else {
          this.resetForm();
        }
      });
  }

  //Show the user the results of logging in if it failed
  showResults = (token: UserToken_Model) => {
    const dialogRef = this.dialog.open(PopupMessageComponent, {
      data: { message: token.message, title: 'Error' }
    });

    dialogRef.afterClosed()
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => this.resetForm());
  }

  //Change the page
  changePage = (page: LoginPage) => {
    this.pageChange.emit(page);
  }

  //Show the user the signup page
  //Cache the contact type and merchants for fast load time.
  showSignUp = (page: LoginPage)  => {
    this.userService.contact_Types()
      .pipe(
        switchMap(() => this.merchantService.list()),
        takeUntil(this.destroy$)
      )
      .subscribe(() => this.changePage(page));
  }
}
