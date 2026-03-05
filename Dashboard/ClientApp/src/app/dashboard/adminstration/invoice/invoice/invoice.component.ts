import { CommonModule, DatePipe } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';
import { InvoicesService } from '../../../../service/Invoices.service';
import { Invoices_Model } from '../../../../Model/Base/Invoices_Model';
import { InvoiceDetailsComponent } from '../invoice-details/invoice-details.component';

@Component({
    selector: 'invoice',
    imports: [CommonModule, FormsModule, MatFormFieldModule, MatSelectModule, MatInputModule, InvoicesService,
        InvoiceDetailsComponent],
    providers: [DatePipe],
    templateUrl: './invoice.component.html',
    styleUrl: './invoice.component.scss'
})
export class InvoiceComponent {
  public invoices: Array<Invoices_Model> = [];
  public selectedInvoice: number | null | undefined;
  private _selectedMonth: number | null | undefined;
  private _selectedYear: number | null | undefined;

  // Array to hold the months
  public months: { name: string, value: number }[] = [];

  // Array to hold the years
  public years: number[] = [];

  constructor(private datePipe: DatePipe, private invoiceService: InvoicesService) {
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
    if(month && year){
      this.invoiceService.getInvoices(year, month).subscribe((e) => {
        if (e) {
          this.invoices = e;
        }
      });
    }
  }

  public selectInvoice(invoiceid: number | null | undefined) {
    this.selectedInvoice = invoiceid;
  }

}
