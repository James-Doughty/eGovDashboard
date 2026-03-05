import { Component } from '@angular/core';
import { User_Account_Model } from '../../Model/Base/User_Account_Model';
import { FormsModule, NgForm } from '@angular/forms';
import { MaskedTextBoxModule } from '@progress/kendo-angular-inputs';
import { ContactTypeComponent } from '../contact-type/contact-type.component';
import { UserStatusComponent } from '../user-status/user-status.component';
import { RoleComponent } from '../role/role.component';
import { GoogleAuthService } from '../../service/GoogleAuth.service';
import { MicrosoftAuthService } from '../../service/MicrosoftAuth.service';
import { ScriptService } from '../../service/Script.service';
import { FormPasswordComponent } from '../../form-password/form-password.component';
import { PasswordConfig } from '../../Model/Custom/PasswordConfig';
import { MatDialog } from '@angular/material/dialog';
import { PasswordChangeComponent } from '../password-change/password-change.component';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { UserPayloadService } from '../../service/UserPayload.service';
import { DropDownsModule } from '@progress/kendo-angular-dropdowns';
import { PasswordConfigResult } from '../../Model/Custom/PasswordConfigResult';
import { UserAccess_Payload_Model } from '../../Model/Base/UserAccess_Payload_Model';
import { switchMap } from 'rxjs';
import { UserAccountService } from '../../service/UserAccount.service';
import { GoogleSignInComponent } from '../../login/googlesignin/googlesignin.component';
import { PopupMessageComponent } from '../../popup-message/popup-message.component';
import { Action_Result_Model } from '../../Model/Base/Action_Result_Model';

@Component({
    selector: 'account',
    imports: [
        FormsModule,
        MaskedTextBoxModule,
        ContactTypeComponent,
        UserStatusComponent,
        GoogleAuthService,
        MicrosoftAuthService,
        RoleComponent,
        ScriptService,
        MatCheckboxModule,
        FormPasswordComponent,
        DropDownsModule,
        UserAccountService,
        GoogleSignInComponent,
        PopupMessageComponent
    ],
    providers: [],
    templateUrl: './account.component.html',
    styleUrls: ['./account.component.scss']
})
export class AccountComponent {
  private _passwordChanged: boolean = false;
  private _isProcessing: boolean = false;
  private _isLoading: boolean = false;
  private _user_payload: UserAccess_Payload_Model | undefined;
  private _passwordConfigResult: PasswordConfigResult | null | undefined;

  // User account model with initial values
  private _user_account: User_Account_Model = {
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

  // Array to store user merchants
  public userMerchants: Array<any> = [];

  // Password configuration model
  public passwordConfig: PasswordConfig =
    {
      readonly: true,
      visible: true,
      value: null,
      checkPasswordUsage: true
    };

  get passwordChanged(): boolean {
    return this._passwordChanged;
  }
  // Setter for firstName
  set passwordChanged(value: boolean) {
    this._passwordChanged = value;
  }

  get isLoading() {
    return this._isLoading;
  }
  get isProcessing() {
    return this._isProcessing;
  }

  // Setter for passwordConfigResult
  public set passwordConfigResult(value: PasswordConfigResult) {
    this._passwordConfigResult = value;
  }

  // Getter for passwordValid
  public get passwordValid() {
    if (this._passwordChanged) {
      return this._passwordConfigResult?.valid;
    }
    else {
      return true;
    }
  }

  // Getter for isGoogleLinked
  get isGoogleLinked() {
    return this._user_account?.google?.userId;
  }

  // Getter for isMicrosoftLinked
  get isMicrosoftLinked() {
    return this._user_account?.microsoft?.oid;
  }

  // Getter for firstName
  get firstName(): string | null | undefined {
    return this._user_account?.firstName;
  }
  // Setter for firstName
  set firstName(value: string | null | undefined) {
    this._user_account.firstName = value;
  }

  // Getter for lastName
  get lastName(): string | null | undefined {
    return this._user_account?.lastName;
  }
  // Setter for lastName
  set lastName(value: string | null | undefined) {
    this._user_account.lastName = value;
  }

  // Getter for phone
  get phone(): string | null | undefined {
    return this._user_account?.phone;
  }
  // Setter for phone
  set phone(value: string | null | undefined) {
    this._user_account.phone = value;
  }

  // Getter for email
  get email(): string | null | undefined {
    return this._user_account?.email;
  }
  // Setter for email
  set email(value: string | null | undefined) {
    this._user_account.email = value;
  }

  // Getter for contact type
  get contactTypeId(): number | null | undefined {
    return this._user_account?.contactTypeId;
  }

  // Getter for role
  get roleId(): number | null | undefined {
    return this._user_account?.roleId;
  }

  // Getter for user status
  get userStatusId(): number | null | undefined {
    return this._user_account?.user_Status_Id;
  }

  // Getter for user name
  get userName(): string | null | undefined {
    return this._user_account?.forms?.userName;
  }
  // Setter for user name
  set userName(value: string | null | undefined) {
    if (this._user_account.forms) {
      this._user_account.forms.userName = value;
    }
  }

  // Getter for password expiration
  get passwordExpiration(): Date | null | undefined {
    return this._user_account?.forms?.passwordExpiration;
  }

  // Getter for 2FA
  get two_factor_authentication(): string | null | undefined {
    return this._user_account?.forms?.two_Factor_Authentication;
  }
  // Getter for 2FA
  set two_factor_authentication(value: string | null | undefined) {
    if (this._user_account.forms) {
      this._user_account.forms.two_Factor_Authentication = value;
    }
  }

  constructor(
    private userAccountService: UserAccountService,
    private googleAuthService: GoogleAuthService,
    private microsoftAuthService: MicrosoftAuthService,
    private dialog: MatDialog,
    private userPayloadService: UserPayloadService) {
  }

  //Init the account info
  ngOnInit() {
    this._isLoading = true;
    this.initUserAccount();
  }

  private initUserAccount = (): void => {
    this.userAccountService.current().pipe(
      switchMap(user_account => {
        this._user_account = user_account;
        return this.userPayloadService.get_User();
      })
    ).subscribe({
      next: (user_payload) => {
        this._user_payload = user_payload;
        if (this._user_payload?.merchant_Terminal_Access) {
          this.userMerchants = this._user_payload.merchant_Terminal_Access;
        }
        this._isLoading = false;
      }, error: (err: any) => {
        this._isProcessing = false;
        this.openPopup('Load Failed', 'Unable load you account.');
      }
    });
  }

  //Save the user
  public onSaveClick = () => {
    this._isProcessing = true;
    this.userAccountService.save(this._user_account).subscribe(
      {
        next: (value: Action_Result_Model) => {
          this._isProcessing = false;
          if (value.valid) {
            this.openPopup('Save Successful', 'Your information has been updated.');
            this._user_account = value.object;
          }
          else {
            this.openPopup('Save Failed', 'Unable to save your changes.' + value.exception);
          }
        }, error: (err: any) => {
          this._isProcessing = false;
          this.openPopup('Save Failed', 'Unable to save your changes.');
        }
      });
  }

  //Clear out the password if the username is blank this is to disable forms auth
  clearPasswordsOnBlankUsername = (): void => {
    if (!this.userName) {
      if (this._user_account.forms) {
        this._user_account.forms.password = null;
      }
    }
  }

  //Allow the user to enter a new password, if unchecked then cancel the password change
  openPasswordChangePopup = (): void => {
    if (this._user_account?.forms?.password) {
      this._user_account.forms.password = null;
    }
    else {
      const dialogRef = this.dialog.open(PasswordChangeComponent);
      this._passwordChanged = false;
      // Subscribe to the dialog's afterClosed event to handle any actions after the dialog is closed
      dialogRef.afterClosed().subscribe((result: PasswordConfigResult | null | undefined) => {
        console.log('password updated', result);
        if (result) {
          if (result.valid) {
            this._passwordChanged = true;
            if (this._user_account?.forms) {
              this._user_account.forms.password = result.value;
              console.log('password updated user account', this._user_account);
            }
          }
        }
      });
    }
  }

  //See if the form is valid to save
  saveEnabled = (userForm: NgForm): boolean => {
    if (userForm.valid) {
      if (this._isProcessing) {
        return false;
      }
      if (this.passwordValid) {
        return true;
      }
      else {
        return false;
      }
    }
    else {
      return false;
    }
  }

  // Handle Google login
  loginWithGoogle = (account: any): void => {
    if (this._user_account.google) {
      //Set the email
      this._user_account.google.email = this.googleAuthService.getEmail(account.credential);
      //Set the userId
      this._user_account.google.userId = this.googleAuthService.getUserId(account.credential);
    }
  }

  // Handle Microsoft login
  loginWithMicrosoft = (): void => {
    this.microsoftAuthService.getAccount().subscribe({
      next: (value: any) => {
        if (value && this._user_account.microsoft) {
          //Set the oid
          this._user_account.microsoft.emailVerified = true;
          //Set the oid
          this._user_account.microsoft.email = value.idTokenClaims.email;
          //Set the oid
          this._user_account.microsoft.oid = value.idTokenClaims.oid;
          //Set the tid
          this._user_account.microsoft.tid = value.idTokenClaims.tid;
        }
      },
      error: (err: any) => {
        this.openPopup('Microsoft', 'Unable to connect to a Microsoft account');
      }
    });
  }

  //Remove Microsoft account
  unlinkMicrosoftAccount = (): void => {
    if (this._user_account.microsoft) {
      //Set the oid
      this._user_account.microsoft.oid = null;
      //Set the tid
      this._user_account.microsoft.tid = null;
    }
  }

  //Remove Google account
  unlinkGoogleAccount = (): void => {
    if (this._user_account.google) {
      //Set the email
      this._user_account.google.email = null;
      //Set the userId
      this._user_account.google.userId = null;
    }
  }

  //Display a messsage to the user
  private openPopup = (title: string, message: string): void => {
    this.dialog.open(PopupMessageComponent, {
      data: { title, message }
    });
  }

}
