import { Component } from '@angular/core';

import { FormsModule } from '@angular/forms';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { Iotp_Brand_WebApi } from '../../../WebApi/Base/Iotp_Brand_WebApi';
import { Iotp_Brand_Model } from '../../../Model/Base/Iotp_Brand_Model';
import { GridModule } from '@progress/kendo-angular-grid';
import { PaymentBrandEditComponent } from './payment-brand-edit/payment-brand-edit.component';

@Component({
    selector: 'payment-brand',
    imports: [FormsModule, MatDialogModule, Iotp_Brand_WebApi, GridModule],
    templateUrl: './payment-brand.component.html',
    styleUrls: ['./payment-brand.component.scss']
})
export class PaymentBrandComponent {
  private iotp_Brand_Model: Array<Iotp_Brand_Model> = [];
  public isLoading: boolean = false;

  public get grid() {
    // Sort the iotp_Brand_Model array by the "description" property, handling null or undefined
    return this.iotp_Brand_Model.sort((a, b) => {
      const descriptionA = (a.description || '').toLowerCase();
      const descriptionB = (b.description || '').toLowerCase();
      return descriptionA.localeCompare(descriptionB);
    });
  }

  constructor(private iotp_Brand_WebApi: Iotp_Brand_WebApi,
    private dialog: MatDialog) {

  }

  ngOnInit() {
    this.loadData();
  }

  private loadData = () => {
    this.isLoading = true;
    this.iotp_Brand_WebApi.List().subscribe((result) => {
      this.iotp_Brand_Model = result;
      this.isLoading = false;
    });
  }

  // Method to edit a brand
  public showEditBrand(brand: Iotp_Brand_Model): void {
    this.openDialog(brand);
  }

  // Method to edit a brand
  public showAddBrand(): void {
    this.openDialog(null);
  }

  // Method to open the add/edit dialog
  public openDialog(item?: Iotp_Brand_Model | null | undefined): void {
    const dialogRef = this.dialog.open(PaymentBrandEditComponent, {
      data: { item: item || {} }, // Pass the item data to the dialog if editing
    });

    dialogRef.afterClosed().subscribe((result: Iotp_Brand_Model) => {
      // Handle the result when the dialog is closed
      if (result) {
        if (result.id) {
          this.loadData();
        }
      } else {
        console.log('Dialog closed without changes');
      }
    });
  }

}
