/*
TESTED 6/11/2024
*/
import { Component, EventEmitter, Output } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { PasswordResetService } from '../../service/PasswordReset.service';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { PopupMessageComponent } from '../../popup-message/popup-message.component';
import { UserToken_Model } from '../../Model/Base/UserToken_Model';
import { AuthService } from '../../service/Auth.service';
import { LoginPage } from '../../Model/Custom/LoginPage';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';

@Component({
    selector: 'forgotaccount',
    imports: [FormsModule, RouterModule, MatDialogModule, PasswordResetService, MatInputModule, MatFormFieldModule],
    templateUrl: './forgotaccount.component.html',
    styleUrls: ['./forgotaccount.component.scss']
})
export class ForgotaccountComponent {
  public LoginPage = LoginPage;
  private _email: string = "";
  public isFormSubmitted = false;
  public isSubmitting = false;

  @Output() pageChange = new EventEmitter<LoginPage>(); // Define the EventEmitter


  public get email(): string {
    return this._email;
  }

  public set email(value: string) {
    this._email = value;
  }

  constructor(
    private passwordResetService: PasswordResetService,
    private authService: AuthService,
    private dialog: MatDialog) {
  }

  public resetPassword = (forgotAccountForm: NgForm) => {
    this.authService.access_token = null;
    this.authService.googleReCaptchaToken = null;

    this.isFormSubmitted = true;
    console.log('resetPassword Valid', forgotAccountForm.valid);
    if (forgotAccountForm.valid) {
      this.isSubmitting = true;
      this.passwordResetService.Reset(this.email).subscribe(
        {
          next: this.handleUpdateResponse.bind(this),
          error: this.handleError.bind(this)
        });
    }
  }

  private handleUpdateResponse = (token: UserToken_Model) => {
      if(token.message !== null) {
        this.showResults(token);
      }
      this.isSubmitting = false;
  }

  private handleError = (obj: any) => {
    console.log(obj);
    this.isSubmitting = false;
  }

  private showResults = (token: UserToken_Model) => {
    // After receiving the response message, open the popup
    this.dialog.open(PopupMessageComponent, {
      data: {
        message: token.message,
        title : token.valid ? "Message Sent": "Error"
      }
    });
  }

  // Emit the event when the button is clicked
  public changePage = (page: LoginPage) => {
    this.pageChange.emit(page);
  }

}
