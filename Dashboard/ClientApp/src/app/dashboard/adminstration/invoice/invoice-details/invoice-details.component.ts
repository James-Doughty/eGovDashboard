import { Component, Input } from '@angular/core';
import { Invoice_DetailService } from '../../../../service/Invoice_Detail.service';
import { Invoice_Detail_Model } from '../../../../Model/Base/Invoice_Detail_Model';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { GridModule } from '@progress/kendo-angular-grid';
import { MatDialog } from '@angular/material/dialog';
import { InvoiceManualEntriesComponent } from '../invoice-manual-entries/invoice-manual-entries.component';
import { NoticeService } from '../../../../service/notice.service';
import { MatButtonModule } from '@angular/material/button';
import * as _ from 'lodash-es'; // Import lodash library

@Component({
    selector: 'invoice-details',
    imports: [CommonModule, FormsModule, Invoice_DetailService, GridModule, InvoiceManualEntriesComponent,
        MatButtonModule, NoticeService],
    templateUrl: './invoice-details.component.html',
    styleUrl: './invoice-details.component.scss'
})
export class InvoiceDetailsComponent {

  private invoice_Id: number | null | undefined;
  public invoice_details: Invoice_Detail_Model[] = [];

  constructor(private dialog: MatDialog,
    private invoice_detailService: Invoice_DetailService,
    private noticeService: NoticeService) {
    this.noticeService.getUpdateNotice().subscribe(() => {
      this.getInvoices(this.invoice_Id);
    });
  }

  @Input() get Invoice_Id(): number | null | undefined {
    return this.invoice_Id;
  }
  set Invoice_Id(invoice_Id: number | null | undefined) {
    this.invoice_Id = invoice_Id;
    this.getInvoices(this.invoice_Id);
  }

  getInvoices(invoice_Id: number | null | undefined) {
    if (invoice_Id) {
      this.invoice_detailService.getInvoice_Details(invoice_Id).subscribe((e) => {
        if (e) {
          this.invoice_details = e;
        }
      });
    }
  }

  // Show add terminal
  showAddEditManualEntries = () => {
    // Open the terminal dialog
    const dialogRef = this.dialog.open(InvoiceManualEntriesComponent, {
      data: this.invoice_Id
    });
    // Handle the close event of the popup
    dialogRef.afterClosed().subscribe((result: any) => {
      // Refresh page
      this.getInvoices(this.invoice_Id);
    });
  }

  sumUp(field: string) {
    return _.sumBy(this.invoice_details, field);
  }

  generateInvoice() {

  }
}
