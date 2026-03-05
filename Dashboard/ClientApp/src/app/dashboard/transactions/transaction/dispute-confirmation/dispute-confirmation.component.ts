import { Component, EventEmitter, Inject, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { disputeConfirmation } from '../../../../Model/Custom/DisputeConfirmation';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { PopupMessageComponent } from '../../../../popup-message/popup-message.component';
import { InputsModule } from '@progress/kendo-angular-inputs';
import { FormsModule } from '@angular/forms';
import { Dispute_WebApi } from '../../../../WebApi/Base/Dispute_WebApi';
import { GridTransaction_Merchant_Terminal_Split_Model } from '../../../../Model/Base/GridTransaction_Merchant_Terminal_Split_Model';
import { DisputeRequests_Model } from '../../../../Model/Base/DisputeRequests_Model';
import { DisputeRequest_Model } from '../../../../Model/Base/DisputeRequest_Model';
import { Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model } from '../../../../Model/Base/Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model';

@Component({
  selector: 'dispute-confirmation',
  imports: [CommonModule, FormsModule, InputsModule],
  providers: [Dispute_WebApi],
  templateUrl: './dispute-confirmation.component.html',
  styleUrls: ['./dispute-confirmation.component.scss']
})
export class DisputeConfirmationComponent {
  private _preventBankTransmit: boolean = false;
  private _pullOff: boolean = false;
  private _return: boolean = false;
  private _comments: string | null | undefined = null;
  private _disputeRequest: DisputeRequest_Model | null | undefined = undefined;

  @Output() processingEvent: EventEmitter<boolean> = new EventEmitter<boolean>();

  // Get the capture date of the transaction
  public get capture_Date() {
    return this.disputeConfirmation?.iotp_Transaction_Detail?.iotp_Transaction?.capture_Date;
  }

  // Get the transaction ID
  public get iotptrans_Id() {
    return this.disputeConfirmation?.iotp_Transaction_Detail?.iotp_Transaction?.iotptrans_Id;
  }

  // Get split amount from the split model
  public split_Amount(split: Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model | null | undefined) {
    this.disputeConfirmation.iotp_Transaction_Detail?.merchant_Terminal_Split
    return split?.split_Amount;
  }

  // Calculate the disputeable amount for the split
  public disputeable_Amount(): number {
    if (this.disputeConfirmation.iotp_Transaction_Detail?.merchant_Terminal_Split) {
      var disputable = this.disputeConfirmation.iotp_Transaction_Detail?.merchant_Terminal_Split?.filter((item) => item.access && !item.service_Fee);
      return disputable.reduce((total, dispute) => total + (dispute.split_Amount || 0), 0);
    }       
    return 0;
  }

  public disputablable_Amount() {
    if (this.disputeConfirmation.iotp_Transaction_Detail?.merchant_Terminal_Split) {
      var nonserviceFee = this.disputeConfirmation.iotp_Transaction_Detail?.merchant_Terminal_Split?.filter((item) => !item.service_Fee);
      return nonserviceFee.reduce((total, fee) => total + (fee.split_Amount || 0), 0);
    }
    return this.total_Amount();
  }

  public disputedAmount = (): number => {
    if (this.disputeConfirmation.iotp_Transaction_Detail?.iotp_Trans_Refund) {
      const refunds = this.disputeConfirmation.iotp_Transaction_Detail?.iotp_Trans_Refund;
      return refunds.reduce((total, refund) => total + (refund.split_Amount || 0), 0);
    }
    return 0;
  };

  public service_fee_Amount = (): number => {
    if (this.disputeConfirmation.iotp_Transaction_Detail?.merchant_Terminal_Split) {
      var serviceFee = this.disputeConfirmation.iotp_Transaction_Detail?.merchant_Terminal_Split?.filter((item) => item.service_Fee);
      return serviceFee.reduce((total, fee) => total + (fee.split_Amount || 0), 0);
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

  public total_Amount() {
    return this.disputeConfirmation.iotp_Transaction_Detail?.iotp_Transaction?.amount ?? 0;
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
    if (this.disputeConfirmation.iotp_Transaction_Detail?.iotp_Transaction_Detail_Ach) {
      return this.disputeConfirmation.iotp_Transaction_Detail?.iotp_Transaction_Detail_Ach.length > 0;
    }
    return false;
  }

  // Check if the transaction involves a credit card
  get isCreditCard() {
    if (this.disputeConfirmation.iotp_Transaction_Detail?.iotp_Transaction_Detail_Card) {
      return this.disputeConfirmation.iotp_Transaction_Detail?.iotp_Transaction_Detail_Card?.length > 0
    }
    else {
      return false;
    }
  }

  constructor(
    public dialogRef: MatDialogRef<PopupMessageComponent>,
    @Inject(MAT_DIALOG_DATA) public disputeConfirmation: disputeConfirmation,
    private dispute_WebApi: Dispute_WebApi
  ) {
    var split = this.disputeConfirmation.iotp_Transaction_Detail?.merchant_Terminal_Split?.find((item) => item.access && !item.service_Fee);
    this._disputeRequest = {
      mid: split?.mid,
      tid: split?.tid,
      disputeAmount: 0,
      originalAmount: split?.split_Amount,
    }
  }

  ngOnInit() {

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

  // Handle the dispute button click
  onDisputeClick = (): void => {
    var request: DisputeRequests_Model = {
      dispute: this._disputeRequest,
      iotptrans_Id: this.disputeConfirmation.iotp_Transaction_Detail?.iotp_Transaction?.iotptrans_Id,
      preventBankTransmit: this.preventBankTransmit,
      pullOff: this.pullOff,
      return: this.Return,
      iotp_Transaction_Id: this.disputeConfirmation.iotp_Transaction_Detail?.id,
      comments: this.comments
    };

    // Emit processing event to indicate the start of processing
    this.processingEvent.emit(true);

    // Call the API to process the dispute request
    this.dispute_WebApi.Process(request).subscribe(
      (response) => {
        // Emit processing event to indicate the end of processing
        this.processingEvent.emit(false);
        console.log('response', response);
        // Close the dialog and pass the response data
        this.dialogRef.close({ disputeResponse: response });
      },
      (error) => {
        // Handle errors
        console.error('Error during dispute processing:', error);
        // Emit processing event to indicate the end of processing
        this.processingEvent.emit(false);
        // Display an error message
        this.dialogRef.close({ error: 'Error during dispute processing. Please try again later.' });
      }
    );
  }

  // Handle changes in the dispute amount input
  public changeDisputeAmount($event: number) {
    if (this._disputeRequest) {
      this._disputeRequest.disputeAmount = $event;
    }
  }
}
