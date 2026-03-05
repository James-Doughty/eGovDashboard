/*
TEST 8/5/2024
*/
import { Component, EventEmitter, Inject, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { refundConfirmation } from '../../../../Model/Custom/RefundConfirmation';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { PopupMessageComponent } from '../../../../popup-message/popup-message.component';
import { InputsModule } from '@progress/kendo-angular-inputs';
import { FormsModule } from '@angular/forms';
import { Refund_WebApi } from '../../../../WebApi/Base/Refund_WebApi';
import { GridTransaction_Merchant_Terminal_Split_Model } from '../../../../Model/Base/GridTransaction_Merchant_Terminal_Split_Model';
import { RefundRequests_Model } from '../../../../Model/Base/RefundRequests_Model';
import { RefundRequest_Model } from '../../../../Model/Base/RefundRequest_Model';

@Component({
    selector: 'refund-confirmation',
    imports: [CommonModule, FormsModule, InputsModule],
    providers: [Refund_WebApi],
    templateUrl: './refund-confirmation.component.html',
    styleUrls: ['./refund-confirmation.component.scss']
})
export class RefundConfirmationComponent {
  private _preventBankTransmit: boolean = false;
  private _pullOff: boolean = false;
  private _return: boolean = false;
  private _comments: string | null | undefined = null;
  private _refundRequest: RefundRequest_Model[] | null | undefined = [];

  @Output() processingEvent: EventEmitter<boolean> = new EventEmitter<boolean>();

  // Getter for the splits in the transaction
  public get splits() {
    return this.refundConfirmation?.split;
  }

  // Retrieve the merchant name from the split
  public merchant_Name(split: GridTransaction_Merchant_Terminal_Split_Model | null | undefined) {
    return split?.merchant_Name;
  }

  // Retrieve the terminal name from the split
  public terminal_Name(split: GridTransaction_Merchant_Terminal_Split_Model | null | undefined) {
    return split?.terminal_Name;
  }

  // Get the capture date of the transaction
  public get capture_Date() {
    return this.refundConfirmation?.iotp_Transaction_Detail?.iotp_Transaction?.capture_Date;
  }

  // Get the transaction ID
  public get iotptrans_Id() {
    return this.refundConfirmation?.iotp_Transaction_Detail?.iotp_Transaction?.iotptrans_Id;
  }

  // Get the split amount from the split model
  public split_Amount(split: GridTransaction_Merchant_Terminal_Split_Model | null | undefined) {
    return split?.split_Amount;
  }

  // Calculate the refundable amount for the split
  public refundable_Amount(split: GridTransaction_Merchant_Terminal_Split_Model | null | undefined): number {
    if (split) {
      return split?.refundable_Amount ?? 0;
    }
    return 0;
  }

  // Calculate the refunded amount for the split
  public refunded_Amount(split: GridTransaction_Merchant_Terminal_Split_Model | null | undefined) {
    var split_Amount = this.split_Amount(split);
    if (split_Amount) {
      return split_Amount - this.refundable_Amount(split);
    }
    return 0;
  }

  // Getter and setter for preventBankTransmit property
  public get preventBankTransmit() {
    return this._preventBankTransmit;
  }
  public set preventBankTransmit(value: boolean) {
    this._preventBankTransmit = value;
  }

  // Getter and setter for pullOff property
  public get pullOff() {
    return this._pullOff;
  }
  public set pullOff(value: boolean) {
    this._pullOff = value;
  }

  // Getter and setter for return property
  public get Return() {
    return this._return;
  }
  public set Return(value: boolean) {
    this._return = value;
  }

  // Calculate the refund amount for the split
  public refundAmount(split: GridTransaction_Merchant_Terminal_Split_Model | null | undefined): number {
    if (split) {
      return split?.refundable_Amount ?? 0;
    }
    return 0;
  }

  // Getter and setter for comments property
  public get comments() {
    return this._comments;
  }
  public set comments(value: string | null | undefined) {
    this._comments = value;
  }

  // Check if the transaction involves ACH
  get isAch() {
    if (this.refundConfirmation.iotp_Transaction_Detail?.iotp_Transaction_Detail_Ach) {
      return this.refundConfirmation.iotp_Transaction_Detail?.iotp_Transaction_Detail_Ach.length > 0;
    }
    return false;
  }

  // Check if the transaction involves a credit card
  get isCreditCard() {
    if (this.refundConfirmation.iotp_Transaction_Detail?.iotp_Transaction_Detail_Card) {
      return this.refundConfirmation.iotp_Transaction_Detail?.iotp_Transaction_Detail_Card?.length > 0
    }
    else {
      return false;
    }
  }

  constructor(
    public dialogRef: MatDialogRef<PopupMessageComponent>,
    @Inject(MAT_DIALOG_DATA) public refundConfirmation: refundConfirmation,
    private refund_WebApi: Refund_WebApi
  ) { }

  ngOnInit() {
    // Initialize refund requests based on the provided split data
    this.refundConfirmation.split?.forEach((item) => {
      var refund: RefundRequest_Model = {
        mid: item.mid,
        tid: item.tid,
        originalAmount: item.refundable_Amount,
        refundAmount: item.split_Amount
      };
      this._refundRequest?.push(refund);
    });
  }

  // Close the dialog when the user clicks the close button
  onCloseClick = (): void => {
    this.dialogRef.close();
  }

  // Handle checkbox change for prevent bank transmit option
  public onPreventBankTransmitSelect(event: any) {
    this._preventBankTransmit = event.target.checked;
  }

  // Handle checkbox change for pull off option
  public onPullOffSelect(event: any) {
    this._pullOff = event.target.checked;
  }

  // Handle checkbox change for return option
  public onReturnSelect(event: any) {
    this._return = event.target.checked;
  }

  // Handle the refund button click
  onRefundClick = (): void => {
    var request: RefundRequests_Model = {
      refund: this._refundRequest,
      iotptrans_Id: this.refundConfirmation.iotp_Transaction_Detail?.iotp_Transaction?.iotptrans_Id,
      preventBankTransmit: this.preventBankTransmit,
      pullOff: this.pullOff,
      return: this.Return,
      iotp_Transaction_Id: this.refundConfirmation.iotp_Transaction_Detail?.id,
      comments: this.comments
    };

    // Emit processing event to indicate the start of processing
    this.processingEvent.emit(true);

    // Call the API to process the refund request
    this.refund_WebApi.Process(request).subscribe(
      (response) => {
        // Emit processing event to indicate the end of processing
        this.processingEvent.emit(false);
        console.log('response', response);
        // Close the dialog and pass the response data
        this.dialogRef.close({ refundResponse: response });
      },
      (error) => {
        // Handle errors
        console.error('Error during refund processing:', error);
        // Emit processing event to indicate the end of processing
        this.processingEvent.emit(false);
        // Display an error message
        this.dialogRef.close({ error: 'Error during refund processing. Please try again later.' });
      }
    );
  }

  // Handle changes in the refund amount input
  public changeRefundAmount($event: number, split: GridTransaction_Merchant_Terminal_Split_Model | null | undefined) {
    if (split) {
      var request = this._refundRequest?.find((item) => item.tid == split.tid);
      if (request) {
        request.refundAmount = $event;
      }
    }
  }
}


/*
import { Component, EventEmitter, Inject, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { refundConfirmation } from '../../../../Model/Custom/RefundConfirmation';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { PopupMessageComponent } from '../../../../popup-message/popup-message.component';
import { InputsModule } from '@progress/kendo-angular-inputs';
import { FormsModule } from '@angular/forms';
import { Refund_WebApi } from '../../../../WebApi/Base/Refund_WebApi';
import { GridTransaction_Merchant_Terminal_Split_Model } from '../../../../Model/Base/GridTransaction_Merchant_Terminal_Split_Model';
import { RefundRequests_Model } from '../../../../Model/Base/RefundRequests_Model';
import { RefundRequest_Model } from '../../../../Model/Base/RefundRequest_Model';

@Component({
  selector: 'refund-confirmation',
  standalone: true,
  imports: [CommonModule, FormsModule, InputsModule],
  providers: [Refund_WebApi],
  templateUrl: './refund-confirmation.component.html',
  styleUrls: ['./refund-confirmation.component.scss']
})
export class RefundConfirmationComponent {
  private _preventBankTransmit: boolean = false;
  private _pullOff: boolean = false;
  private _return: boolean = false;
  private _comments: string | null | undefined = null;
  private _refundRequest: RefundRequest_Model[] | null | undefined = [];

  @Output() processingEvent: EventEmitter<boolean> = new EventEmitter<boolean>();

  public get splits() {
    return this.refundConfirmation?.split;
  }

  public merchant_Name(split: GridTransaction_Merchant_Terminal_Split_Model | null | undefined) {
    return split?.merchant_Name;
  }

  public terminal_Name(split: GridTransaction_Merchant_Terminal_Split_Model | null | undefined) {
    return split?.terminal_Name;
  }

  public get capture_Date() {
    return this.refundConfirmation?.iotp_Transaction_Detail?.iotp_Transaction?.capture_Date;
  }

  public get iotptrans_Id() {
    return this.refundConfirmation?.iotp_Transaction_Detail?.iotp_Transaction?.iotptrans_Id;
  }

  public split_Amount(split: GridTransaction_Merchant_Terminal_Split_Model | null | undefined) {
    return split?.split_Amount;
  }

  public refundable_Amount(split: GridTransaction_Merchant_Terminal_Split_Model | null | undefined): number {
    if (split) {
      return split?.refundable_Amount ?? 0;
    }
    return 0;
  }

  public refunded_Amount(split: GridTransaction_Merchant_Terminal_Split_Model | null | undefined) {
    var split_Amount = this.split_Amount(split);
    if (split_Amount) {
      return split_Amount - this.refundable_Amount(split);
    }
    else {
      return 0;
    }
  }

  public get preventBankTransmit() {
    return this._preventBankTransmit;
  }
  public set preventBankTransmit(value: boolean) {
    this._preventBankTransmit = value;
  }

  public get pullOff() {
    return this._pullOff;
  }
  public set pullOff(value: boolean) {
    this._pullOff = value;
  }

  public get Return() {
    return this._return;
  }
  public set Return(value: boolean) {
    this._return = value;
  }

  public refundAmount(split: GridTransaction_Merchant_Terminal_Split_Model | null | undefined): number {
    if (split) {
      return split?.refundable_Amount ?? 0;
    }
    return 0;
  }

  public get comments() {
    return this._comments;
  }
  public set comments(value: string | null | undefined) {
    this._comments = value;
  }

  get isAch() {
    if (this.refundConfirmation.iotp_Transaction_Detail?.iotp_Transaction_Detail_Ach) {
        return this.refundConfirmation.iotp_Transaction_Detail?.iotp_Transaction_Detail_Ach.length > 0;
    }
    return false;
  }

  get isCreditCard() {
    if (this.refundConfirmation.iotp_Transaction_Detail?.iotp_Transaction_Detail_Card) {
      return this.refundConfirmation.iotp_Transaction_Detail?.iotp_Transaction_Detail_Card?.length > 0
    }
    else {
      return false;
    }
  }
  constructor(
    public dialogRef: MatDialogRef<PopupMessageComponent>,
    @Inject(MAT_DIALOG_DATA) public refundConfirmation: refundConfirmation,
    private refund_WebApi: Refund_WebApi
  ) {
  }

  ngOnInit() {
    this.refundConfirmation.split?.forEach((item) => {
      var refund: RefundRequest_Model = {
        mid: item.mid,
        tid: item.tid,
        originalAmount: item.refundable_Amount,
        refundAmount: item.split_Amount
      };
      this._refundRequest?.push(refund);
    });
  }

  onCloseClick = (): void => {
    // Close the dialog when the user clicks the close button
    this.dialogRef.close();
  }

  public onPreventBankTransmitSelect(event: any) {
    this._preventBankTransmit = event.target.checked;
  }

  public onPullOffSelect(event: any) {
    this._pullOff = event.target.checked;
  }

  public onReturnSelect(event: any) {
    this._return = event.target.checked;
  }

  onRefundClick = (): void => {
    var request: RefundRequests_Model = {
      refund: this._refundRequest,
      iotptrans_Id: this.refundConfirmation.iotp_Transaction_Detail?.iotp_Transaction?.iotptrans_Id,
      preventBankTransmit: this.preventBankTransmit,
      pullOff: this.pullOff,
      return: this.Return,
      iotp_Transaction_Id: this.refundConfirmation.iotp_Transaction_Detail?.id,
      comments: this.comments
    };
    this.processingEvent.emit(true);
    this.refund_WebApi.Process(request)
      .subscribe((response) => {
        this.processingEvent.emit(false);
        console.log('response', response);
        this.dialogRef.close({ refundResponse: response });
      });
  }

  public changeRefundAmount($event: number, split: GridTransaction_Merchant_Terminal_Split_Model | null | undefined) {
    if (split) {
      var request = this._refundRequest?.find((item) => item.tid == split.tid);
      if (request) {
        request.refundAmount = $event;
      }
    }
  }
}
*/
