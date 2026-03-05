import { Component, Inject } from '@angular/core';

import { FormsModule } from '@angular/forms';
import { MatDialogModule, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { Iotp_Brand_Model } from '../../../../Model/Base/Iotp_Brand_Model';
import { Iotp_Brand_WebApi } from '../../../../WebApi/Base/Iotp_Brand_WebApi';

@Component({
    selector: 'payment-brand-edit',
    imports: [FormsModule, MatDialogModule, Iotp_Brand_WebApi],
    templateUrl: './payment-brand-edit.component.html',
    styleUrls: ['./payment-brand-edit.component.scss']
})
export class PaymentBrandEditComponent {
  private item: Iotp_Brand_Model;
  public processing: boolean = false;
  public errorMessage: string | null = null;

  constructor(
    public dialogRef: MatDialogRef<PaymentBrandEditComponent>,
    public iotp_Brand_WebApi: Iotp_Brand_WebApi,
    @Inject(MAT_DIALOG_DATA) public data: { item: Iotp_Brand_Model }
  ) {
    console.log('data', data);
    this.item = {
      deposit_Location: this.data.item?.deposit_Location,
      description: this.data.item?.description,
      discount_Fee: this.data.item?.discount_Fee,
      id: this.data.item?.id,
      is_Credit_Card: this.data.item?.is_Credit_Card,
      ticket_Number: this.data.item?.ticket_Number,
      brandId: this.data.item?.brandId,
    }
  }

  public get action() {
    return this.item.id ? "Edit" : "Add"
  }

  public get brandId() {
    return this.item.brandId;
  }
  set brandId(value: string | null | undefined) {
    this.item.brandId = value;
  }

  public get description() {
    return this.item.description;
  }
  set description(value: string | null | undefined) {
    this.item.description = value;
  }

  public get deposit_Location() {
    return this.item.deposit_Location;
  }
  set deposit_Location(value: string | null | undefined) {
    this.item.deposit_Location = value;
  }

  public get discount_Fee() {
    return this.item.discount_Fee;
  }
  set discount_Fee(value: number | null | undefined) {
    this.item.discount_Fee = value;
  }

  public get is_Credit_Card() {
    return this.item.is_Credit_Card;
  }
  set is_Credit_Card(value: boolean | null | undefined) {
    this.item.is_Credit_Card = value;
  }

  public get ticket_Number() {
    return this.item.ticket_Number;
  }
  set ticket_Number(value: string | null | undefined) {
    this.item.ticket_Number = value;
  }


  // Method to save changes
  public onSaveClick(): void {
    // Implement your save logic here
    this.processing = true;
    this.iotp_Brand_WebApi.Save(this.item).subscribe({
      next: ((results) => {
        if (results.valid) {
          this.data.item = results.object;
          // Close the dialog when the user clicks the close button
          this.dialogRef.close(this.data.item);
        }
      }),
      error: ((errors: any) => {
        this.errorMessage = errors;
        this.processing = false;
      })
    });
  }

  // Method to close the dialog
  public onCloseClick(): void {
    // Implement any cleanup logic if needed
    this.dialogRef.close();
  }
  
}
