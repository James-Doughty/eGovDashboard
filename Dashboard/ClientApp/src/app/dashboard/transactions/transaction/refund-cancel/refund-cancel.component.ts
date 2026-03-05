/*
TEST 8/5/2024
*/
import { Component, EventEmitter, Inject, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { PopupMessageComponent } from '../../../../popup-message/popup-message.component';
import { Refund_WebApi } from '../../../../WebApi/Base/Refund_WebApi';
import { RefundCancelRequest_Model } from '../../../../Model/Base/RefundCancelRequest_Model';
import { RefundCancelConfirmation } from '../../../../Model/Custom/RefundCancelConfirmation';
import { FormsModule } from '@angular/forms';
import { InputsModule } from '@progress/kendo-angular-inputs';

@Component({
    selector: 'refund-cancel',
    imports: [CommonModule, FormsModule, InputsModule],
    providers: [Refund_WebApi],
    templateUrl: './refund-cancel.component.html',
    styleUrls: ['./refund-cancel.component.scss']
})
export class RefundCancelConfirmationComponent {
  private _comments: string | null | undefined = null;

  @Output() processingEvent: EventEmitter<boolean> = new EventEmitter<boolean>();

  // Getter for the merchant terminal splits
  public get splits() {
    return this.refundCancelConfirmation?.iotp_Transaction_Detail_Result?.merchant_Terminal_Split;
  }

  // Getter for the transaction ID
  public get iotptrans_Id() {
    return this.refundCancelConfirmation?.iotp_Transaction_Detail_Result?.iotp_Transaction?.iotptrans_Id;
  }

  // Getter and setter for comments property
  public get comments() {
    return this._comments;
  }
  public set comments(value: string | null | undefined) {
    this._comments = value;
  }

  constructor(
    public dialogRef: MatDialogRef<PopupMessageComponent>,
    @Inject(MAT_DIALOG_DATA) public refundCancelConfirmation: RefundCancelConfirmation,
    private refund_WebApi: Refund_WebApi
  ) { }

  ngOnInit() {
    // Initialization logic if necessary
  }

  // Close the dialog when the user clicks the close button
  onCloseClick = (): void => {
    this.dialogRef.close();
  }

  // Handle the refund cancel button click
  onRefundClick = (): void => {
    // Prepare the request object
    var request: RefundCancelRequest_Model = {
      iotp_Transaction_Id: this.refundCancelConfirmation.iotp_Transaction_Detail_Result?.iotp_Transaction?.id,
      iotptrans_Id: this.refundCancelConfirmation.iotp_Trans_Refund?.iotptrans_Id,
      comments: this.comments,
      mid: this.refundCancelConfirmation.merchant_Terminal_Split?.mid,
      tid: this.refundCancelConfirmation.merchant_Terminal_Split?.tid
    };

    // Emit processing event to indicate the start of processing
    this.processingEvent.emit(true);

    // Call the API to process the refund cancellation request
    this.refund_WebApi.Cancel(request).subscribe(
      (response) => {
        // Emit processing event to indicate the end of processing
        this.processingEvent.emit(false);
        // Close the dialog and pass the response data
        this.dialogRef.close({ refundResponse: response });
      },
      (error) => {
        // Handle errors
        console.error('Error during refund cancellation:', error);
        // Emit processing event to indicate the end of processing
        this.processingEvent.emit(false);
        // Display an error message
        this.dialogRef.close({ error: 'Error during refund cancellation. Please try again later.' });
      }
    );
  }
}


/*
import { Component, EventEmitter, Inject, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { PopupMessageComponent } from '../../../../popup-message/popup-message.component';
import { Refund_WebApi } from '../../../../WebApi/Base/Refund_WebApi';
import { RefundCancelRequest_Model } from '../../../../Model/Base/RefundCancelRequest_Model';
import { RefundCancelConfirmation } from '../../../../Model/Custom/RefundCancelConfirmation';
import { FormsModule } from '@angular/forms';
import { InputsModule } from '@progress/kendo-angular-inputs';

@Component({
  selector: 'refund-cancel',
  standalone: true,
  imports: [CommonModule, FormsModule, InputsModule],
  providers: [Refund_WebApi],
  templateUrl: './refund-cancel.component.html',
  styleUrls: ['./refund-cancel.component.scss']
})
export class RefundCancelConfirmationComponent {
  private _comments: string | null | undefined = null;

  @Output() processingEvent: EventEmitter<boolean> = new EventEmitter<boolean>();

  public get splits() {
    return this.refundCancelConfirmation?.iotp_Transaction_Detail_Result?.merchant_Terminal_Split;
  }

  public get iotptrans_Id() {
    return this.refundCancelConfirmation?.iotp_Transaction_Detail_Result?.iotp_Transaction?.iotptrans_Id;
  }

  public get comments() {
    return this._comments;
  }
  public set comments(value: string | null | undefined) {
    this._comments = value;
  }
  constructor(
    public dialogRef: MatDialogRef<PopupMessageComponent>,
    @Inject(MAT_DIALOG_DATA) public refundCancelConfirmation: RefundCancelConfirmation,
    private refund_WebApi: Refund_WebApi
  ) {

  }

  ngOnInit() {
  }

  onCloseClick = (): void => {
    // Close the dialog when the user clicks the close button
    this.dialogRef.close();
  }

  onRefundClick = (): void => {
    var request: RefundCancelRequest_Model = {
      iotp_Transaction_Id: this.refundCancelConfirmation.iotp_Transaction_Detail_Result?.iotp_Transaction?.id,
      iotptrans_Id: this.refundCancelConfirmation.iotp_Trans_Refund?.iotptrans_Id,
      comments: this.comments,
      mid: this.refundCancelConfirmation.merchant_Terminal_Split?.mid,
      tid: this.refundCancelConfirmation.merchant_Terminal_Split?.tid
    };
    this.processingEvent.emit(true);
    this.refund_WebApi.Cancel(request)
      .subscribe((response) => {
        this.processingEvent.emit(false);
        this.dialogRef.close({ refundResponse: response });;
      });
  }

}
*/
