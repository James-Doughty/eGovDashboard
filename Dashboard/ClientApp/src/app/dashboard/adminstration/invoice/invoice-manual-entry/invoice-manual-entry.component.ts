import { Component, Inject, Input } from '@angular/core';
import { Invoice_Detail_Model } from '../../../../Model/Base/Invoice_Detail_Model';
import * as _ from 'lodash-es'; // Import lodash library
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Invoice_DetailService } from '../../../../service/Invoice_Detail.service';
import { MatButtonModule } from '@angular/material/button';
import { InputsModule } from '@progress/kendo-angular-inputs';
import { MAT_DIALOG_DATA, MatDialog, MatDialogRef } from '@angular/material/dialog';
import { Action_Result_Model } from '../../../../Model/Base/Action_Result_Model';
import { PopupMessageComponent } from '../../../../popup-message/popup-message.component';

@Component({
    selector: 'invoice-manual-entry',
    imports: [CommonModule, FormsModule, Invoice_DetailService, MatButtonModule,
        InputsModule, PopupMessageComponent],
    providers: [],
    templateUrl: './invoice-manual-entry.component.html',
    styleUrl: './invoice-manual-entry.component.scss'
})
export class InvoiceManualEntryComponent {
  @Input() public get invoice_Detail(): Invoice_Detail_Model
  {
    return this._invoice_Detail;
  }
  public set invoice_Detail(value: Invoice_Detail_Model) {
    if(value)
    {
      this._invoice_Detail = value;
    }
  }

  // Getters and setters using lodash's _.get and _.set
  get description(): string | undefined | null {
    return this._invoice_Detail.description;
  }
  set description(value: string | undefined | null) {
    this._invoice_Detail.description = value;
  }

  get processed(): number | undefined | null {
    return this._invoice_Detail.transactions_Processed;
  }
  set processed(value: number | undefined | null)
  {
    if (!_.isNaN(value)) {
      this._invoice_Detail.transactions_Processed = value;
    }
  }

  get totalrevenue(): number | undefined | null {
    return this._invoice_Detail.total_Revenue;
  }
  set totalrevenue(value: number | undefined | null) {
    this._invoice_Detail.total_Revenue= value;
  }

  get costpertransaction(): number | undefined | null {
    return this._invoice_Detail.cost_Per_Transaction;
  }
  set costpertransaction(value: number | undefined | null) {
    this._invoice_Detail.cost_Per_Transaction = value;
  }

  get discountfee(): number | undefined | null {
    return this._invoice_Detail.discount_Fee;
  }
  set discountfee(value: number | undefined | null) {
    this._invoice_Detail.discount_Fee = value;
  }

  get convienfeecollected(): number | undefined | null {
    return this._invoice_Detail.convience_Fee_Collected;
  }
  set convienfeecollected(value: number | undefined | null) {
    this._invoice_Detail.convience_Fee_Collected = value;
  }

  // Getter for action (determines whether it's an add or edit action)
  get action() {
    return this._invoice_Detail?.id ? "Edit" : "Add";
  }
  constructor(public dialogRef: MatDialogRef<InvoiceManualEntryComponent>,
    private dialog: MatDialog,
    @Inject(MAT_DIALOG_DATA) public _invoice_Detail: Invoice_Detail_Model,
    public invoice_DetailService: Invoice_DetailService) {    
  }

  save() {
    //CostPerTransaction * Transactions + (DiscountFee / 100) * Revenue
    this._invoice_Detail.amount_Due =
      (this._invoice_Detail.cost_Per_Transaction || 0) *
      (this._invoice_Detail.transactions_Processed || 0) +
      ((this._invoice_Detail.discount_Fee || 0) / 100) *
      (this._invoice_Detail.total_Revenue || 0);
    this._invoice_Detail.amount_Owed = this._invoice_Detail.amount_Due + (this._invoice_Detail.convience_Fee_Collected || 0);

    this.invoice_DetailService.save(this._invoice_Detail).subscribe((result: Action_Result_Model) => {
      if (result.valid) {
        this.dialogRef.close({ result });
      }
      else {
        const dialogRef = this.dialog.open(PopupMessageComponent, {
          data: {
            title: 'Invoice Details',
            message: 'Save failed' + result.exception
          }
        });
      }
    });
  }

  close() {
    this.dialogRef.close();
  }

}
