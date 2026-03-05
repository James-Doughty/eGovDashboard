/*
 TESTED 6/14/2024
*/
import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Output } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import * as _ from 'lodash-es';
import { User_Account_Model } from '../../Model/Base/User_Account_Model';
import { GoogleAuthService } from '../../service/GoogleAuth.service';
import { ScriptService } from '../../service/Script.service';
import { MicrosoftAuthService } from '../../service/MicrosoftAuth.service';
import { MatDialog } from '@angular/material/dialog';
import { MerchantService } from '../../service/Merchant.service';
import { Merchant_Model } from '../../Model/Base/Merchant_Model';
import { ContactTypeComponent } from '../../dashboard/contact-type/contact-type.component';
import { MaskedTextBoxModule } from '@progress/kendo-angular-inputs';
import { UserStatusComponent } from '../../dashboard/user-status/user-status.component';
import { RoleComponent } from '../../dashboard/role/role.component';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { FormPasswordComponent } from '../../form-password/form-password.component';
import { DropDownsModule } from '@progress/kendo-angular-dropdowns';
import { GoogleRecaptchaService } from '../../service/GoogleRecaptcha';
import { PasswordConfig } from '../../Model/Custom/PasswordConfig';
import { PasswordConfigResult } from '../../Model/Custom/PasswordConfigResult';
import { UserAccountService } from '../../service/UserAccount.service';
import { LoginPage } from '../../Model/Custom/LoginPage';
import { TwoFactorAuthenticationComponent } from '../twofactorauthentication/twofactorauthentication.component';
import { VerificationCheckResource_Model } from '../../Model/Base/VerificationCheckResource_Model';
import { Contact_Type_Model } from '../../Model/Base/Contact_Type_Model';
import { Action_Result_Model } from '../../Model/Base/Action_Result_Model';
import { PopupMessageComponent } from '../../popup-message/popup-message.component';
import { GoogleSignInComponent } from '../googlesignin/googlesignin.component';
import { PhoneNumberPipe } from '../../Pipe/PhoneNumberPipe';

@Component({
    selector: 'signup',
    imports: [
        FormsModule,
        CommonModule,
        MaskedTextBoxModule,
        UserStatusComponent,
        GoogleAuthService,
        MicrosoftAuthService,
        RoleComponent,
        ScriptService,
        MatCheckboxModule,
        FormPasswordComponent,
        DropDownsModule,
        MerchantService,
        UserAccountService,
        ContactTypeComponent,
        TwoFactorAuthenticationComponent,
        GoogleSignInComponent,
        PhoneNumberPipe
    ],
    templateUrl: './signup.component.html',
    styleUrl: './signup.component.scss'
})
export class SignupComponent {
  public LoginPage = LoginPage;
  @Output() pageChange = new EventEmitter<LoginPage>(); // Define the EventEmitter

  public merchants: Array<Merchant_Model> = [];
  public contact_Types: Array<Contact_Type_Model> = [];

  public merchantSelected: number | null = null;
  public processing: boolean = false;
  public _passwordConfigResult: PasswordConfigResult | null | undefined;
  public enable_Forms_Authentication: boolean = false;

  // User account model with initial values
  public user_account: User_Account_Model = {
    id: null,
    firstName: null,
    lastName: null,
    phone: null,
    email: null,
    contactTypeId: null,
    roleId: null,
    merchant_Terminal_Access: [],
    user_Status_Id: null,
    forms: {
      accountVerified: false,
      password: null,
      passwordExpiration: null,
      passwordExpired: false,
      two_Factor_Authentication: null,
      userName: null
    },
    google: {
      email: null,
      emailVerified: false,
      userId: null
    },
    microsoft: {
      email: null,
      emailVerified: false,
      oid: null,
      tid: null
    }
  };

  // Password configuration model
  public passwordConfig: PasswordConfig =
    {
      readonly: false,
      visible: true,
      value: null,
      checkPasswordUsage: false
    };

  // Setter for passwordConfigResult
  public set passwordConfigResult(value: PasswordConfigResult) {
    this._passwordConfigResult = value;
    if (this._passwordConfigResult.valid) {
      if (this.user_account.forms) {
        this.user_account.forms.password = this._passwordConfigResult.value;
      }
    }
  }

  // Getter for passwordValid
  public get passwordValid() {
    return this._passwordConfigResult?.valid;
  }

  // Array to store user merchants
  public userMerchants: Array<any> = [];

  // Getter for isGoogleLinked
  get isGoogleLinked() {
    return this.user_account?.google?.userId;
  }

  // Getter for isMicrosoftLinked
  get isMicrosoftLinked() {
    return this.user_account?.microsoft?.oid;
  }

  // Getter for firstName
  get firstName(): string | null | undefined {
    return this.user_account.firstName;
  }
  // Setter for firstName
  set firstName(value: string | null | undefined) {
    this.user_account.firstName = value;
  }

  // Getter for lastName
  get lastName(): string | null | undefined {
    return this.user_account.lastName;
  }
  // Setter for lastName
  set lastName(value: string | null | undefined) {
    this.user_account.lastName = value;
  }

  // Getter for phone
  get phone(): string | null | undefined {
    return this.user_account.phone;
  }
  // Setter for phone
  set phone(value: string | null | undefined) {
    this.user_account.phone = value;
  }

  // Getter for email
  get email(): string | null | undefined {
    return this.user_account.email;
  }
  // Setter for email
  set email(value: string | null | undefined) {
    this.user_account.email= value;
  }

  // Getter for contact type
  get contactTypeId(): number | null | undefined {
    return this.user_account.contactTypeId;
  }
  // Getter for contact type
  set contactTypeId(value : number | null | undefined) {
    this.user_account.contactTypeId = value;
  }

  // Getter for user status
  get userStatusId(): number | null | undefined {
    return this.user_account.user_Status_Id;
  }

  // Getter for user name
  get userName(): string | null | undefined {
    return this.user_account?.forms?.userName;
  }
  // Setter for user name
  set userName(value: string | null | undefined) {
    if (this.user_account.forms) {
      this.user_account.forms.userName = value;
    }
  }

  // Getter for password expiration
  get passwordExpiration(): Date | null | undefined {
    return this.user_account?.forms?.passwordExpiration;
  }

  // Getter for 2FA
  get two_factor_authentication(): string | null | undefined {
    return this.user_account?.forms?.two_Factor_Authentication;
  }
  // Getter for 2FA
  set two_factor_authentication(value: string | null | undefined) {
    if (this.user_account.forms) {
      this.user_account.forms.two_Factor_Authentication    }
  }

  constructor(
    private googleAuthService: GoogleAuthService,
    private merchantService: MerchantService,
    private dialog: MatDialog,
    private googleRecaptchaService: GoogleRecaptchaService,
    private microsoftAuthService: MicrosoftAuthService,
    private userAccountService: UserAccountService) {
  }

  //private authService: AuthService,


  defaultUserName() {
    if (this.userName === '' || this.userName === null)
      this.userName = this.email;
  }

  //Init the account info
  ngOnInit() {
    this.getMerchants();
    this.getContactTypes();
    this.loadGoogleScript();
  }

  loadGoogleScript() {
    this.googleRecaptchaService.loadGoogleRecaptcha();
   }


  private getMerchants = (): void => {
    this.merchantService.list().subscribe((results) => {
      if (results) {
        this.merchants = results;
      }
    }
    );
  }

  private getContactTypes = (): void => {
    this.userAccountService.contact_Types().subscribe((results) => {
      if (results) {
        this.contact_Types = results;
      }
    }
    );
  }

  //Clear out the password if the username is blank this is to disable forms auth
  clearPasswordsOnBlankUsername = (): void => {
    if (!this.userName) {
      console.log('clear');
      if (this.user_account.forms) {
        this.user_account.forms.password = null;
      }
    }
  }

  //Remove Microsoft account
  unlinkMicrosoftAccount = (): void => {
    if (this.user_account.microsoft) {
      //Set the oid
      this.user_account.microsoft.oid = null;
      //Set the tid
      this.user_account.microsoft.tid = null;
    }
  }

  //Remove Google account
  unlinkGoogleAccount = (): void => {
    if (this.user_account.google) {
      //Set the email
      this.user_account.google.email = null;
      //Set the userId
      this.user_account.google.userId = null;
    }
  }

  // Handle Google login
  loginWithGoogle = (account: any): void => {
    if (this.user_account.google) {
      //Set the email
      this.user_account.google.email = this.googleAuthService.getEmail(account.credential);
      //Set the userId
      this.user_account.google.userId = this.googleAuthService.getUserId(account.credential);
    }
  }

  handleCredentialResponse(account: any) {
    if (this.user_account.google) {
      //Set the email
      this.user_account.google.email = this.googleAuthService.getEmail(account.credential);
      //Set the userId
      this.user_account.google.userId = this.googleAuthService.getUserId(account.credential);
    }
  }

  // Handle Microsoft login
  loginWithMicrosoft = (): void => {
    this.microsoftAuthService.getAccount().subscribe({
      next: (value: any) => {
        if (value && this.user_account.microsoft) {
          //Set the oid
          this.user_account.microsoft.oid = _.get(value, 'idTokenClaims.oid');
          //Set the tid
          this.user_account.microsoft.tid = _.get(value, 'idTokenClaims.tid');
        }
      },
      error: (err: any) => {

      }
    });
  }

  //Save the user
  public onSaveClick = () => {
    this.user_account.merchant_Terminal_Access?.push({
      id: this.merchantSelected,
      merchant_Level_Access: false,
      merchant_Name: null,
      mid: null,
      short_Name: null,
      terminals: []
    });

    if (this.enable_Forms_Authentication) {
      console.log('show2FA', this.user_account);
      this.show2FA();
    }
    else {
      this.processing = true;
      this.userAccountService.sign_Up(this.user_account).subscribe((results) => {
        this.showResults(results);
      });
    }
  }

  // Show 2fa in a dialog
  show2FA() {
    const dialogRef = this.dialog.open(TwoFactorAuthenticationComponent, { data: { user_account: this.user_account } });

    dialogRef.afterClosed().subscribe((results?: VerificationCheckResource_Model) => {
      if (results?.valid) {
        // Perform any necessary actions after the popup is closed
        this.processing = true;
        this.userAccountService.sign_Up(this.user_account).subscribe((results) => {
          this.showResults(results);
        });
      }
    });
  }

  private showResults(results: Action_Result_Model) {
    this.processing = false;
    const dialogRef = this.dialog.open(PopupMessageComponent, {
      data: { title: "Sign Up", message: results.message }
    });

    dialogRef.afterClosed().subscribe(() => {
      if (results.valid) {
        this.changePage(LoginPage.Login)
      }
    });

  }


  //See if the form is valid to save
  saveEnabled = (userForm: NgForm): boolean => {
    if (userForm.valid) {
      if (this.processing) {
        return false;
      }

      if (!this.enable_Forms_Authentication && !this.isMicrosoftLinked && !this.isGoogleLinked) {
        return false;
      }

      if (this.passwordValid || !this.enable_Forms_Authentication) {
        return true;
      }
      return false;
    }
    else {
      return false;
    }
  }

  // Emit the event when the button is clicked
  changePage(page: LoginPage) {
    this.pageChange.emit(page);
  }
}
