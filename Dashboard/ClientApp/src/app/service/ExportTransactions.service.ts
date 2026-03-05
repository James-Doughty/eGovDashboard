import { Injectable, NgModule } from '@angular/core';
import * as FileSaver from 'file-saver';
import * as _ from 'lodash-es';
import { first, sumBy } from 'lodash';
import { GridTransaction_Model } from '../Model/Base/GridTransaction_Model';
import * as XLSX from 'xlsx';

@NgModule({
})
export class ExportTransactionsService {

  // Function to export data to a CSV file
  exportToCSV(data: GridTransaction_Model[]) {
    const csvData = this.convertDataToCsv(data);
    const blob = new Blob([csvData], { type: 'text/csv;charset=utf-8' });
    FileSaver.saveAs(blob, `Transactions_${this.getFormattedDateString()}.csv`);
  }

  // Function to export data to an Excel file
  exportToExcel(data: GridTransaction_Model[]) {
    const excelData = this.convertDataToExcel(data);
    const workbook = XLSX.utils.book_new();
    const worksheet = XLSX.utils.json_to_sheet(excelData);
    XLSX.utils.book_append_sheet(workbook, worksheet, 'Transactions');
    const excelFile = XLSX.write(workbook, { type: 'binary', bookType: 'xlsx' });
    const blob = new Blob([this.s2ab(excelFile)], { type: 'application/octet-stream' });
    FileSaver.saveAs(blob, `Transactions_${this.getFormattedDateString()}.xlsx`);
  }


  private convertDataToCsv(data: GridTransaction_Model[]): string {
    const headers = [
      'Company',
      'First Name',
      'Last Name',
      'Address 1',
      'Address 2',
      'City',
      'State',
      'ZIP',
      'Email',
      'Phone',
      'Status Description',
      'Description',
      'Iotptrans Id',
      'Transaction Type',
      'Amount',
      'Capture Date',
      'Settle Date',
      'Refund Amount',
      'Card Number',
      'Expiration',
      'Auth Code',
      'Account Number',
      'Routing Number',
      'Par ID',
      'CR',
      'Charge Back'
    ];

    const csvRows: string[] = [];
    csvRows.push(headers.join(','));

    data.forEach((transaction) => {
      const rowData = [
        // Extract the properties here, as shown in the previous example
        '"' + (transaction.iotp_Customer?.company?.replace(/"/g, '""') || '') + '"',
        '"' + (transaction.iotp_Customer?.first_Name?.replace(/"/g, '""') || '') + '"',
        '"' + (transaction.iotp_Customer?.last_Name?.replace(/"/g, '""') || '') + '"',
        '"' + (transaction.iotp_Customer?.address_1?.replace(/"/g, '""') || '') + '"',
        '"' + (transaction.iotp_Customer?.address_2?.replace(/"/g, '""') || '') + '"',
        '"' + (transaction.iotp_Customer?.city?.replace(/"/g, '""') || '') + '"',
        '"' + (transaction.iotp_Customer?.state?.replace(/"/g, '""') || '') + '"',
        '"' + (transaction.iotp_Customer?.zip?.replace(/"/g, '""') || '') + '"',
        '"' + (transaction.iotp_Customer?.email?.replace(/"/g, '""') || '') + '"',
        '"' + (transaction.iotp_Customer?.phone?.replace(/"/g, '""') || '') + '"',
        '"' + (transaction.iotp_Transaction?.status_Description?.replace(/"/g, '""') || '') + '"',
        '"' + (transaction.iotp_Transaction?.description?.replace(/"/g, '""') || '') + '"',
        '"' + (transaction.iotp_Transaction?.iotptrans_Id?.replace(/"/g, '""') || '') + '"',
        '"' + (transaction.iotp_Transaction?.transaction_Type?.replace(/"/g, '""') || '') + '"',
        '"' + (transaction.iotp_Transaction?.amount || '') + '"',
        '"' + (transaction.iotp_Transaction?.capture_Date || '') + '"',
        '"' + (transaction.iotp_Transaction?.settle_Date || '') + '"',
        '"' + (sumBy(transaction.iotp_Trans_Refund, 'split_Amount') || '') + '"',
        '"' + (first(transaction.iotp_Transaction_Detail_Card)?.number?.replace(/"/g, '""') || '') + '"',
        '"' + (first(transaction.iotp_Transaction_Detail_Card)?.expiration || '') + '"',
        '"' + (first(transaction.iotp_Transaction_Detail_Card)?.authorization_Code?.replace(/"/g, '""') || '') + '"',
        '"' + (first(transaction.iotp_Transaction_Detail_Ach)?.account?.replace(/"/g, '""') || '') + '"',
        '"' + (first(transaction.iotp_Transaction_Detail_Ach)?.routing?.replace(/"/g, '""') || '') + '"',
        '"' + (first(transaction.iotp_Transaction_Detail_Ach)?.participant_Id?.replace(/"/g, '""') || '') + '"',
        '"' + (transaction?.oasis?.find((item) => item.iotptrans_Id == transaction?.iotp_Transaction?.iotptrans_Id)?.cr_Number?.replace(/"/g, '""') || '') + '"',
        '"' + (transaction?.oasis?.filter((item) => item.iotptrans_Id != transaction?.iotp_Transaction?.iotptrans_Id).map((item) => item.cr_Number)?.join(',')?.replace(/"/g, '""') || '') + '"'
      ];

      csvRows.push(rowData.join(','));
    });
    return csvRows.join('\n');
  }

  // Helper function to convert data for Excel format
  private convertDataToExcel(data: GridTransaction_Model[]): any[] {
    const excelData: any[] = [];

    // Iterate through each transaction and convert to Excel-friendly format
    data.forEach((transaction) => {
      const excelRow = {
        'Company': transaction.iotp_Customer?.company || '',
        'First Name': transaction.iotp_Customer?.first_Name || '',
        'Last Name': transaction.iotp_Customer?.last_Name || '',
        'Address 1': transaction.iotp_Customer?.address_1,
        'Address 2': transaction.iotp_Customer?.address_2,
        'City': transaction.iotp_Customer?.city,
        'State': transaction.iotp_Customer?.state,
        'ZIP': transaction.iotp_Customer?.zip,
        'Email': transaction.iotp_Customer?.email,
        'Phone': transaction.iotp_Customer?.phone,
        'Status Description': transaction.iotp_Transaction?.status_Description,
        'Description': transaction.iotp_Transaction?.description,
        'Iotptrans Id': transaction.iotp_Transaction?.iotptrans_Id,
        'Transaction Type': transaction.iotp_Transaction?.transaction_Type,
        'Amount': transaction.iotp_Transaction?.amount,
        'Capture Date': transaction.iotp_Transaction?.capture_Date,
        'Settle Date': transaction.iotp_Transaction?.settle_Date,
        'Refund Amount': sumBy(transaction.iotp_Trans_Refund, 'split_Amount'),
        'Card Number': first(transaction.iotp_Transaction_Detail_Card)?.number,
        'Expiration': first(transaction.iotp_Transaction_Detail_Card)?.expiration,
        'Auth Code': first(transaction.iotp_Transaction_Detail_Card)?.authorization_Code,
        'Account Number': first(transaction.iotp_Transaction_Detail_Ach)?.account,
        'Routing Number': first(transaction.iotp_Transaction_Detail_Ach)?.routing,
        'Par ID': first(transaction.iotp_Transaction_Detail_Ach)?.participant_Id,
        'CR': transaction?.oasis?.find((item) => item.iotptrans_Id == transaction?.iotp_Transaction?.iotptrans_Id)?.cr_Number,
        'Charge Back': transaction?.oasis?.filter((item) => item.iotptrans_Id != transaction?.iotp_Transaction?.iotptrans_Id).map((item) => item.cr_Number)?.join(',')
      };
      excelData.push(excelRow);
    });

    return excelData;
  }

  // Function to generate the formatted date string
  private getFormattedDateString(): string {
    const now = new Date();
    const month = String(now.getMonth() + 1).padStart(2, '0'); // Months are 0-indexed, so add 1
    const day = String(now.getDate()).padStart(2, '0');
    const year = String(now.getFullYear());
    const hour = String(now.getHours()).padStart(2, '0');
    const minute = String(now.getMinutes()).padStart(2, '0');
    const second = String(now.getSeconds()).padStart(2, '0');

    return `${month}${day}${year}${hour}${minute}${second}`;
  }

  // Helper function to convert string to ArrayBuffer
  private s2ab(s: string): ArrayBuffer {
    const buf = new ArrayBuffer(s.length);
    const view = new Uint8Array(buf);
    for (let i = 0; i !== s.length; ++i) view[i] = s.charCodeAt(i) & 0xFF;
    return buf;
  }
}
