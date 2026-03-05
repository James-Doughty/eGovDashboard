/*
 TESTED 6/14/2024
*/
import { Component, Inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { UserAccountService } from '../../service/UserAccount.service';
import { User_Account_Model } from '../../Model/Base/User_Account_Model';
import { MAT_DIALOG_DATA, MatDialog, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { TwilioService } from '../../service/Twilio.service';
import { PopupMessageComponent } from '../../popup-message/popup-message.component';
import { PhoneNumberPipe } from '../../Pipe/PhoneNumberPipe';


@Component({
    selector: 'twofactorauthentication',
    imports: [FormsModule, UserAccountService, MatDialogModule, TwilioService],
    providers: [
        PhoneNumberPipe
    ],
    templateUrl: './twofactorauthentication.component.html',
    styleUrls: ['./twofactorauthentication.component.scss']
})
export class TwoFactorAuthenticationComponent {
  public isLoading: boolean = false;
  public isProcessing: boolean = false;
  private to: string | null | undefined = null;
  private sid: string | undefined = undefined;
  public verificationCodeSent: boolean = false;
  public two_factor_authentication: string | null = null;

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

  verificationCode: Array<string | null> = []; // Array to hold the dynamic input fields

  constructor(
    public dialogRef: MatDialogRef<TwoFactorAuthenticationComponent>,
    public dialog: MatDialog,
    public userAccount: UserAccountService,
    @Inject(MAT_DIALOG_DATA) public data: { user_account: User_Account_Model },
    private twilioService: TwilioService,
    private phoneNumberPipe: PhoneNumberPipe) {
  }

  ngOnInit() {
    console.log('2fa', this.data);
    this.user_account = this.data.user_account;   
    this.initializeVerificationCode(6);
  }

  public isInitActiveAccount() {
    return this.data.user_account.id && !this.data.user_account.forms?.accountVerified;
  }

  initializeVerificationCode(length: number): void {
    this.verificationCode = Array(length).fill(null);
  }

  public get maskedEmail(): string | null {
    if (!this.user_account.email) {
      return null;
    }

    if (this.isInitActiveAccount()) {
      return this.user_account.email;
    }

    const email = this.user_account.email.trim();
    const atIndex = email.indexOf('@');
    if (atIndex <= 2) {
      return email; // Return the original email if it's too short to mask
    }

    const maskedPart = 'x'.repeat(atIndex - 2);
    return `${email.slice(0, 2)}${maskedPart}${email.slice(atIndex)}`;
  }

  public get maskedPhone(): string | null {
    if (!this.user_account.phone) {
      return null;
    }

    if (this.isInitActiveAccount()) {
      return this.user_account.phone;
    }

    var phone = this.user_account.phone.trim();
    if (phone.length <= 4) {
      return phone; // Return the original phone if it's too short to mask
    }
    phone = this.phoneNumberPipe.transform(phone);
    // Mask the phone number while keeping the formatting
    const maskedPart = phone.slice(0, phone.length - 9).replace(/\d/g, 'x'); // Mask the area code and the first 3 digits after that
    const visiblePart = phone.slice(-9); // Keep the last 4 digits and the dash in front of them

    return `${maskedPart}${visiblePart}`;
  }


  public get maskedOther(): string | null {
    if (!this.user_account.forms?.two_Factor_Authentication) {
      return null;
    }
    if (this.user_account.forms.two_Factor_Authentication.trim() === this.user_account.phone?.trim() ||
      this.user_account.forms.two_Factor_Authentication.trim() === this.user_account.email?.trim()) {
      return null;
    }

    const atIndex = this.user_account.forms?.two_Factor_Authentication.indexOf('@');
    if (atIndex > 0) {
      var email = this.user_account.forms.two_Factor_Authentication.trim();
      if (atIndex <= 2) {
        return email; // Return the original email if it's too short to mask
      }

      const maskedPart = 'x'.repeat(atIndex - 2);
      return `${email.slice(0, 2)}${maskedPart}${email.slice(atIndex)}`;

    }
    else {
      var phone = this.user_account.forms.two_Factor_Authentication.trim();
      if (phone.length <= 4) {
        return phone; // Return the original phone if it's too short to mask
      }
      phone = this.phoneNumberPipe.transform(phone);
      // Mask the phone number while keeping the formatting
      const maskedPart = phone.slice(0, phone.length - 9).replace(/\d/g, 'x'); // Mask the area code and the first 3 digits after that
      const visiblePart = phone.slice(-9); // Keep the last 4 digits and the dash in front of them

      return `${maskedPart}${visiblePart}`;

    }
  }

  public send2FA(method?: string) {
    if (!method) {
      if (this.two_factor_authentication && this.user_account.forms) {
        this.to = this.two_factor_authentication;
      } 
      else if (this.user_account.forms?.two_Factor_Authentication) {
        this.to = this.user_account.forms?.two_Factor_Authentication;
      }
      if (this.to) {
        const atIndex = this.to.indexOf('@');
        if (atIndex > 0) {
          method = 'email';
        }
        else {
          method = 'sms';
        }
      }
    }
    else {
      if (method === 'email') {
        this.to = this.user_account.email;
      }
      else if (method === 'sms') {
        this.to = this.user_account.phone;
      }
    }
    if (this.to) {
      this.to = this.to.trim();
      this.twilioService.sendVerificationCode(this.to, method).subscribe((results) => {
        console.log(results);
        if (results.status == "pending") {
          this.verificationCodeSent = true;
          if (results.service_sid) {
            this.sid = results.service_sid;
          }
        }
        else if (results.status) {
          this.openPopup("Error in 2FA", results.status);
        }
      });
    }
  }

  public verify() {
    const code = Object.values(this.verificationCode).join('');
    if (this.to) {
      this.isProcessing = true;
      this.twilioService.verifyCode(this.to, code, this.sid).subscribe((results) => {
        if (results.valid) {
          if (this.isInitActiveAccount() && this.user_account.forms) {
            this.user_account.forms.two_Factor_Authentication = this.two_factor_authentication;
            this.user_account.forms.accountVerified = true;
            this.userAccount.save(this.user_account).subscribe(() => {
              this.dialogRef.close(results);
            });
          }
          else {
            this.dialogRef.close(results);
          }
        }
        else {
          this.openPopup('2FA Failed','Your 2FA failed please try again.');
          this.isProcessing = false;
        }
      });
    }
  }

  private openPopup(title: string, message: string): void {
    this.dialog.open(PopupMessageComponent, {
      data: { title, message }
    });
  }


  moveToNext(event: any, index: number): void {
    if (this.verificationCode[index]) {
      console.log('moveNext', this.verificationCode[index]);
      if (event.target.value.length === 1 && index < this.verificationCode.length - 1) {
        const nextElement = document.getElementById(`digit${index + 1}`);
        if (nextElement) {
          (nextElement as HTMLInputElement).focus();
        }
      }
      else if (index = this.verificationCode.length - 1) {
        this.verify();
      }
    }
  }

  selectText(index: number) {
    const element = document.getElementById(`digit${index}`);
    if (element) {
      (element as HTMLInputElement).select();
    }
  }

  resend() {
    this.verificationCodeSent = false;
    this.initializeVerificationCode(6);
  }

  public onCloseClick = (): void => {
    // Close the dialog when the user clicks the close button
    this.dialogRef.close();
  }

  handlePaste(event: ClipboardEvent): void {
    event.preventDefault();
    const pasteData = event.clipboardData?.getData('text');
    if (pasteData) {
      const pasteDataArray = pasteData.split('');
      for (let i = 0; i < this.verificationCode.length; i++) {
        this.verificationCode[i] = pasteDataArray[i] || null;
      }
      if (pasteDataArray.length == this.verificationCode.length) {
        this.verify();
      }
    }
  }

}
