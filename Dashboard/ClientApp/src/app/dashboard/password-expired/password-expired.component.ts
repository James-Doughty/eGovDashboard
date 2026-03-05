/*
 TESTED 6/27/2024
*/
import { Component, EventEmitter, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { PasswordComplexityDirective } from '../../directive/password-complexity.directive';
import { PasswordReset_WebApi } from '../../WebApi/Base/PasswordReset_WebApi';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { UserToken_Model } from '../../Model/Base/UserToken_Model';
import { PopupMessageComponent } from '../../popup-message/popup-message.component';
import { FormPasswordComponent } from '../../form-password/form-password.component';
import { PasswordConfig } from '../../Model/Custom/PasswordConfig';
import { PasswordConfigResult } from '../../Model/Custom/PasswordConfigResult';
import { finalize, tap } from 'rxjs';
import { UserAccountService } from '../../service/UserAccount.service';

@Component({
    selector: 'password-expired',
    imports: [FormsModule, MatDialogModule, FormPasswordComponent],
    providers: [UserAccountService, PasswordReset_WebApi, PasswordComplexityDirective],
    templateUrl: './password-expired.component.html',
    styleUrls: ['./password-expired.component.scss']
})
export class PasswordExpiredComponent {
  public processing: boolean = false;
  public _passwordConfigResult: PasswordConfigResult | null | undefined;
  public passwordConfig: PasswordConfig =
    {
      readonly: false,
      visible: true,
      value: null,
      checkPasswordUsage: true
    };

  @Output() statusChanged: EventEmitter<boolean | null | undefined> = new EventEmitter<boolean | null | undefined>();

  public set passwordConfigResult(value: PasswordConfigResult) {
    this._passwordConfigResult = value;
  }

  public get passwordValid() {
    return this._passwordConfigResult?.valid;
  }

  constructor(private userAccountService: UserAccountService,
    private dialog: MatDialog,
    private passwordComplexityDirective: PasswordComplexityDirective) {

  }

  public onSaveClick() {

    console.log('onSaveClick', this._passwordConfigResult);
    //Validate the form
    if (this._passwordConfigResult?.valid && this._passwordConfigResult.value) {
      this.processing = true;
      //Save the password
      this.userAccountService.update_Password(this._passwordConfigResult.value).pipe(
        tap((e) => this.showResults({ valid: e.valid, message: e.message, expiration: null },
          e.valid ? 'Update Successful' : 'Update Failed')),
        finalize(() => this.processing = false)
      )
        .subscribe();
    }
  }

  showResults(token: UserToken_Model, title: string) {
    // After receiving the response message, open the popup
    const dialogRef = this.dialog.open(PopupMessageComponent, {
      data: {
        message: token.message,
        title: title
      }
    });

    dialogRef.afterClosed().subscribe(() => {
      console.log('token.valid', token.valid);
      this.statusChanged.emit(token.valid);
    });
  }

  public passwordRequirement() {
    return this.passwordComplexityDirective.requirement;
  }

}
