import { CommonModule } from '@angular/common';
import { Component, Inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Invoice_DetailService } from '../../../../service/Invoice_Detail.service';
import { MAT_DIALOG_DATA, MatDialog, MatDialogRef } from '@angular/material/dialog';
import { Invoice_Detail_Model } from '../../../../Model/Base/Invoice_Detail_Model';
import { GridModule } from '@progress/kendo-angular-grid';
import { InvoiceManualEntryComponent } from '../invoice-manual-entry/invoice-manual-entry.component';
import * as _ from 'lodash-es'; // Import lodash library
import { Invoice_Activity_TypeList_Model } from '../../../../Model/Base/Invoice_Activity_TypeList_Model';
import { Action_Result_Model } from '../../../../Model/Base/Action_Result_Model';
import { NoticeService } from '../../../../service/notice.service';
import { MatButtonModule } from '@angular/material/button';
import { ConfirmationDialogComponent } from '../../../../confirmation-dialog/confirmation-dialog.component';
import { PopupMessageComponent } from '../../../../popup-message/popup-message.component';


@Component({
    selector: 'app-invoice-manual-entries',
    imports: [CommonModule, FormsModule, Invoice_DetailService, GridModule, InvoiceManualEntryComponent,
        MatButtonModule],
    templateUrl: './invoice-manual-entries.component.html',
    styleUrl: './invoice-manual-entries.component.scss'
})
export class InvoiceManualEntriesComponent {
  public invoice_Details: Invoice_Detail_Model[] = [];
  public loading: boolean = false;
  public invoice_Activity_Type = Invoice_Activity_TypeList_Model;

  public constructor(private invoice_DetailService: Invoice_DetailService,
    public dialogRef: MatDialogRef<InvoiceManualEntriesComponent>,
    private dialog: MatDialog,
    private noticeService: NoticeService,
    @Inject(MAT_DIALOG_DATA) public invoiceId: number | undefined) {
    this.load_Invoice_Details(true);  
  }

  public load_Invoice_Details(initalLoad: boolean) {
    if (this.invoiceId) {
      this.loading = initalLoad;
      this.invoice_DetailService.getInvoice_Details_Additional_Charges(this.invoiceId).subscribe((e) => {
        this.invoice_Details = e;
        this.loading = false;
      });
    }
  }

  public showAddManualEntry() {
    var newModel: Invoice_Detail_Model = {
      id: null,
      invoice_Id: this.invoiceId,
      invoice_Activity_Type_Id: this.invoice_Activity_Type.Additional_Charges,
      transactions_Processed: null,
      total_Revenue: null,
      cost_Per_Transaction: null,
      discount_Fee: null,
      amount_Due: null,
      convience_Fee_Collected: null,
      amount_Owed: null,
      description: null
    }
    // After receiving the response message, open the popup
    const dialogRef = this.dialog.open(InvoiceManualEntryComponent, {
      data: newModel
    });

    // Handle the close event of the popup
    dialogRef.afterClosed().subscribe((result: Action_Result_Model | null | undefined) => {
      //Refresh page
      this.load_Invoice_Details(false);
      this.noticeService.updateParent(null);
    });
  }

  public showEditEntry(id: number) {
    var invoice_detail = _.find(this.invoice_Details, (i: Invoice_Detail_Model) => { return i.id === id });
    console.log(id, invoice_detail, this.invoice_Details);
    if (invoice_detail) {
      // After receiving the response message, open the popup
      const dialogRef = this.dialog.open(InvoiceManualEntryComponent,{
        data: _.cloneDeep(invoice_detail)
      });

      dialogRef.afterClosed().subscribe(() => {
        this.load_Invoice_Details(false);
        this.noticeService.updateParent(null);
      });
    }
  }

  close() {
    this.dialogRef.close();
  }

  removeEntry(id: number | undefined | null) {
    if (id) {
      var invoice_detail = _.find(this.invoice_Details, (i: Invoice_Detail_Model) => { return i.id === id });
      if (invoice_detail) {
        const dialogRef = this.dialog.open(ConfirmationDialogComponent, {
          data: {
            title: 'Confirmation',
            message: 'Are you sure you want to delete this record?',
            trueButton: 'Yes',
            falseButton: 'No',
          }
        });

        dialogRef.afterClosed().subscribe(result => {
          if (result) {
            if (invoice_detail) {
              this.invoice_DetailService.delete(invoice_detail).subscribe((result: Action_Result_Model) => {
                this.load_Invoice_Details(false);
                if (!result.valid) {
                  const dialogRef = this.dialog.open(PopupMessageComponent, {
                    data: {
                      title: 'Failed to Delete',
                      message: 'Unable to delete this record.' + result.exception
                    }
                  });
                }
              });
            }
          } else {

          }
        });
      }
    }
  }


}
