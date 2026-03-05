import { Component } from '@angular/core';

import { FormPasswordComponent } from '../../form-password/form-password.component';
import { PasswordConfig } from '../../Model/Custom/PasswordConfig';
import { PasswordConfigResult } from '../../Model/Custom/PasswordConfigResult';
import { MatDialogRef } from '@angular/material/dialog';

@Component({
    selector: 'app-password-change',
    imports: [FormPasswordComponent],
    templateUrl: './password-change.component.html',
    styleUrls: ['./password-change.component.scss']
})
export class PasswordChangeComponent {
  public _passwordConfigResult: PasswordConfigResult | null | undefined;

  public passwordConfig: PasswordConfig =
    {
      readonly: false,
      visible: true,
      value: null,
      checkPasswordUsage: true
    };

  public set passwordConfigResult(value: PasswordConfigResult) {
    this._passwordConfigResult = value;
  }

  public get passwordValid() {
    return this._passwordConfigResult?.valid;
  }

  constructor(
    public dialogRef: MatDialogRef<PasswordChangeComponent>
  ) {

  }

  public onSaveClick()
  {
    this.dialogRef.close(this._passwordConfigResult);
  }

  public onCloseClick() {
    this.dialogRef.close();
  }

}
