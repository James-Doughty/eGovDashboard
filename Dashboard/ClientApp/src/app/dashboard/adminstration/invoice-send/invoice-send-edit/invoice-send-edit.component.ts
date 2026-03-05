import { CommonModule } from '@angular/common';
import { Component, Inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { EditorModule } from '@progress/kendo-angular-editor';
import { Invoices_Email_Model } from '../../../../Model/Base/Invoices_Email_Model';
import * as _ from 'lodash-es';

@Component({
    selector: 'invoice-send-edit',
    imports: [CommonModule, FormsModule, MatButtonModule, EditorModule],
    templateUrl: './invoice-send-edit.component.html',
    styleUrl: './invoice-send-edit.component.scss'
})
export class InvoiceSendEditComponent {
  public emailAddressesList: string[] = [];
  public _eMail_Address: string | null | undefined;
  public _subject: string | null | undefined;
  public _message: string | null | undefined;

  public get eMail_Address(): string | null | undefined {
    return this._eMail_Address?.replaceAll(",", "\n");
  }
  public set eMail_Address(value: string | null | undefined) {
    if (this._eMail_Address != value?.replace(/\n/g, "_")) {
      this._eMail_Address = value?.trim().replace(/\n/g, ",");
    }
  }

  public get subject(): string | null | undefined {
    return this._subject;
  }
  public set subject(value: string | null | undefined) {
    this._subject = value;
  }

  public get body(): string {
    if (this._message == null) {
      this._message = '';
    }
    return this._message;
  }
  public set body(value: string) {
    this._message = value;
  }

  constructor(public dialogRef: MatDialogRef<InvoiceSendEditComponent>,
    @Inject(MAT_DIALOG_DATA) public invoices_Email_Model: Invoices_Email_Model) {
    this._message = invoices_Email_Model.message;
    this._eMail_Address = invoices_Email_Model.eMail_Address;
    this._subject = invoices_Email_Model.subject;
  }

  public save() {
    this.invoices_Email_Model.message = this._message;
    this.invoices_Email_Model.eMail_Address = this._eMail_Address;
    this.invoices_Email_Model.subject = this._subject;
    this.dialogRef.close();
  }

  public close() {
    this.dialogRef.close();
  }

}
