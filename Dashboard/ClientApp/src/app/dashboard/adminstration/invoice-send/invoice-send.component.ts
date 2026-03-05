import { CommonModule, DatePipe } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { Invoices_Email_Model } from '../../../Model/Base/Invoices_Email_Model';
import { InvoicesEmailService } from '../../../service/InvoicesEmail.service';
import { GridModule } from '@progress/kendo-angular-grid';
import { MatCheckboxModule } from '@angular/material/checkbox';
import * as _ from 'lodash-es';
import { InvoiceSendEditComponent } from './invoice-send-edit/invoice-send-edit.component';
import { MatDialog } from '@angular/material/dialog';
import { PopupMessageComponent } from '../../../popup-message/popup-message.component';

@Component({
    selector: 'invoice-send',
    imports: [CommonModule, FormsModule, MatFormFieldModule, MatSelectModule, MatInputModule, InvoicesEmailService,
        GridModule, MatCheckboxModule, InvoiceSendEditComponent, PopupMessageComponent],
    providers: [DatePipe],
    templateUrl: './invoice-send.component.html',
    styleUrl: './invoice-send.component.scss'
})
export class InvoiceSendComponent {
  public invoice_email_send: Array<Invoices_Email_Model> = [];  
  public selectedInvoice: number | null | undefined;
  private _selectedMonth: number | null | undefined;
  private _selectedYear: number | null | undefined;

  // Array to hold the months
  public months: { name: string, value: number }[] = [];

  // Array to hold the years
  public years: number[] = [];

  constructor(private datePipe: DatePipe, private invoiceEmailService: InvoicesEmailService,
    private dialog: MatDialog) {    
    this.generateMonths();
    this.generateYears();
    this.getInvoices(this.selectedMonth, this.selectedYear); // Get the invoices for the current month and year by default
  }

  // Getter and setter for selectedMonth
  get selectedMonth(): number | null | undefined {
    return this._selectedMonth;
  }
  set selectedMonth(value: number | null | undefined) {
    if (this._selectedMonth !== value) {
      this._selectedMonth = value;
      this.getInvoices(this.selectedMonth, this.selectedYear);
    }
  }

  // Getter and setter for selectedYear
  get selectedYear(): number | null | undefined {
    return this._selectedYear;
  }
  set selectedYear(value: number | null | undefined) {
    if (this._selectedYear !== value) {
      this._selectedYear = value;
      this.getInvoices(this.selectedMonth, this.selectedYear);
    }
  }

  // Function to generate the months array
  generateMonths() {
    this.months = [];
    const currentYear = new Date().getFullYear(); // Get the current year
    for (let i = 0; i < 12; i++) {
      const date = new Date(currentYear, i, 1);
      const monthName = this.datePipe.transform(date, 'MMM');
      if (monthName) {
        this.months.push({ name: monthName, value: i + 1 });
      }
    }
    this.selectedMonth = new Date().getMonth() + 1; // Set the default selected month to the current month
  }

  // Function to generate the years array
  generateYears() {
    this.years = [];
    const currentYear = new Date().getFullYear(); // Get the current year
    const startYear = currentYear - 10; // Calculate the start year (10 years ago)
    for (let year = currentYear; year >= startYear; year--) {
      this.years.push(year);
    }
    this.selectedYear = currentYear; // Set the default selected year to the current year
  }

  getInvoices(month: number | null | undefined, year: number | null | undefined) {
    if (month && year) {
      this.invoiceEmailService.getInvoices(year, month).subscribe((e) => {
        if (e) {
          this.invoice_email_send = e;
        }
      });
    }
  }

  public selectInvoice(invoiceid: number | null | undefined) {
    this.selectedInvoice = invoiceid;
  }

  public changeCheckStatus(checked: boolean, $event: any) {
    $event.preventDefault();
    _.forEach(this.invoice_email_send, (i) => {
      i.send = checked;
    })
  }

  public edit_Email(item: Invoices_Email_Model) {
    // Open the terminal dialog
    this.dialog.open(InvoiceSendEditComponent, {
      data: item
    });
  }

  public send() {
    this.invoiceEmailService.save(this.invoice_email_send).subscribe(() => {
      this.dialog.open(PopupMessageComponent, {
        data: {
          title: 'Invoice Send Email',
          message: 'The email(s) are pending.'
        }
      });
      this.getInvoices(this.selectedMonth, this.selectedYear);
    }, (e) => {
      this.dialog.open(PopupMessageComponent, {
        data: {
          title: 'Invoice Send Email',
          message: 'A error occured on generating the email(s).'
        }
      });
    });
  }
}
