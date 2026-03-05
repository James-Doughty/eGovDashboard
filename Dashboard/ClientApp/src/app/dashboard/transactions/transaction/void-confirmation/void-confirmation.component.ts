/*
TESTED 8/5/2024
*/
import { Component, EventEmitter, Inject, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { VoidRequest_Model } from '../../../../Model/Base/VoidRequest_Model';
import { Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model } from '../../../../Model/Base/Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { PopupMessageComponent } from '../../../../popup-message/popup-message.component';
import { VoidConfirmation } from '../../../../Model/Custom/VoidConfirmation';
import { Void_WebApi } from '../../../../WebApi/Base/Void_WebApi';
import { FormsModule } from '@angular/forms';
import { InputsModule } from '@progress/kendo-angular-inputs';

@Component({
    selector: 'void-confirmation',
    imports: [CommonModule, FormsModule, InputsModule],
    providers: [Void_WebApi],
    templateUrl: './void-confirmation.component.html',
    styleUrls: ['./void-confirmation.component.scss']
})
export class VoidConfirmationComponent {
  // Private properties to manage form data and state
  private _preventBankTransmit: boolean = false;
  private _pullOff: boolean = false;
  private _return: boolean = false;
  private _comments: string | null | undefined = null;

  // EventEmitter to notify when processing starts or stops
  @Output() processingEvent: EventEmitter<boolean> = new EventEmitter<boolean>();

  // Getter for merchant terminal splits
  public get splits() {
    return this.voidConfirmation?.iotp_Transaction_Detail_Result?.merchant_Terminal_Split;
  }

  // Check if the transaction is for a credit card
  get isCreditCard() {
    if (this.voidConfirmation?.iotp_Transaction_Detail_Result?.iotp_Transaction_Detail_Card) {
      return this.voidConfirmation?.iotp_Transaction_Detail_Result?.iotp_Transaction_Detail_Card?.length > 0
    }
    else {
      return false;
    }
  }

  // Check if the transaction is for an ACH
  get isAch() {
    if (this.voidConfirmation.iotp_Transaction_Detail_Result?.iotp_Transaction_Detail_Ach) {
      return this.voidConfirmation.iotp_Transaction_Detail_Result?.iotp_Transaction_Detail_Ach.length > 0;
    }
    return false;
  }

  // Get merchant name from the split model
  public merchant_Name(split: Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model | null | undefined) {
    return split?.merchant_Name;
  }

  // Get terminal name from the split model
  public terminal_Name(split: Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model | null | undefined) {
    return split?.terminal_Name;
  }

  // Get capture date of the transaction
  public get capture_Date() {
    return this.voidConfirmation?.iotp_Transaction_Detail_Result?.iotp_Transaction?.capture_Date;
  }

  // Get the transaction ID
  public get iotptrans_Id() {
    return this.voidConfirmation?.iotp_Transaction_Detail_Result?.iotp_Transaction?.iotptrans_Id;
  }

  // Get split amount from the split model
  public split_Amount(split: Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model | null | undefined) {
    return split?.split_Amount;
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

  // Getter and setter for comments property
  public get comments() {
    return this._comments;
  }
  public set comments(value: string | null | undefined) {
    this._comments = value;
  }

  constructor(
    public dialogRef: MatDialogRef<PopupMessageComponent>,
    @Inject(MAT_DIALOG_DATA) public voidConfirmation: VoidConfirmation,
    private void_WebApi: Void_WebApi
  ) { }

  ngOnInit() {
    // Log the received voidConfirmation data
    console.log('voidConfirmation', this.voidConfirmation);
  }

  // Close the dialog when the user clicks the close button
  onCloseClick = (): void => {
    this.dialogRef.close();
  }

  // Handle checkbox change for prevent bank transmit option
  public onPreventBankTransmitSelect(event: any) {
    this._preventBankTransmit = event.target.checked;
  }

  // Handle the void button click
  onVoidClick = (): void => {
    // Prepare the request object
    var request: VoidRequest_Model = {
      iotptrans_Id: this.voidConfirmation.iotp_Transaction_Detail_Result?.iotp_Transaction?.iotptrans_Id,
      preventBankTransmit: this.preventBankTransmit,
      pullOff: this.pullOff,
      return: this.Return,
      iotp_Transaction_Id: this.voidConfirmation.iotp_Transaction_Detail_Result?.iotp_Transaction?.id,
      comments: this.comments
    };

    // Emit processing event to indicate the start of processing
    this.processingEvent.emit(true);

    // Call the API to process the void request
    this.void_WebApi.Process(request).subscribe(
      (response) => {
        // Emit processing event to indicate the end of processing
        this.processingEvent.emit(false);
        // Close the dialog and pass the response data
        this.dialogRef.close({ voidResponse: response });
      },
      (error) => {
        // Handle errors
        console.error('Error during void processing:', error);
        // Emit processing event to indicate the end of processing
        this.processingEvent.emit(false);
        // Display an error message
        this.dialogRef.close({ error: 'Error during void processing. Please try again later.' });
      }
    );
  }
}


/*
import { Component, EventEmitter, Inject, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { VoidRequest_Model } from '../../../../Model/Base/VoidRequest_Model';
import { Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model } from '../../../../Model/Base/Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { PopupMessageComponent } from '../../../../popup-message/popup-message.component';
import { VoidConfirmation } from '../../../../Model/Custom/VoidConfirmation';
import { Void_WebApi } from '../../../../WebApi/Base/Void_WebApi';
import { FormsModule } from '@angular/forms';
import { InputsModule } from '@progress/kendo-angular-inputs';

@Component({
  selector: 'void-confirmation',
  standalone: true,
  imports: [CommonModule, FormsModule, InputsModule],
  providers: [Void_WebApi],
  templateUrl: './void-confirmation.component.html',
  styleUrls: ['./void-confirmation.component.scss']
})
export class VoidConfirmationComponent {
  private _preventBankTransmit: boolean = false;
  private _pullOff: boolean = false;
  private _return: boolean = false;
  private _comments: string | null | undefined = null;

  @Output() processingEvent: EventEmitter<boolean> = new EventEmitter<boolean>();

  public get splits() {
    return this.voidConfirmation?.iotp_Transaction_Detail_Result?.merchant_Terminal_Split;
  }

  get isCreditCard() {
    if (this.voidConfirmation?.iotp_Transaction_Detail_Result?.iotp_Transaction_Detail_Card) {
      return this.voidConfirmation?.iotp_Transaction_Detail_Result?.iotp_Transaction_Detail_Card?.length > 0
    }
    else {
      return false;
    }
  }

  get isAch() {
    if (this.voidConfirmation.iotp_Transaction_Detail_Result?.iotp_Transaction_Detail_Ach) {
      return this.voidConfirmation.iotp_Transaction_Detail_Result?.iotp_Transaction_Detail_Ach.length > 0;
    }
    return false;
  }


  public merchant_Name(split: Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model | null | undefined) {
    return split?.merchant_Name;
  }

  public terminal_Name(split: Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model | null | undefined) {
    return split?.terminal_Name;
  }

  public get capture_Date() {
    return this.voidConfirmation?.iotp_Transaction_Detail_Result?.iotp_Transaction?.capture_Date;
  }

  public get iotptrans_Id() {
    return this.voidConfirmation?.iotp_Transaction_Detail_Result?.iotp_Transaction?.iotptrans_Id;
  }

  public split_Amount(split: Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model | null | undefined) {
    return split?.split_Amount;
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


  public get comments() {
    return this._comments;
  }
  public set comments(value: string | null | undefined) {
    this._comments = value;
  }

  constructor(
    public dialogRef: MatDialogRef<PopupMessageComponent>,
    @Inject(MAT_DIALOG_DATA) public voidConfirmation: VoidConfirmation,
    private void_WebApi: Void_WebApi
  ) {

  }

  ngOnInit() {
    console.log('voidConfirmation',this.voidConfirmation);
  }


  onCloseClick = (): void => {
    // Close the dialog when the user clicks the close button
    this.dialogRef.close();
  }

  public onPreventBankTransmitSelect(event: any) {
    this._preventBankTransmit = event.target.checked;
  }

  onVoidClick = (): void => {
    var request: VoidRequest_Model = {
      iotptrans_Id: this.voidConfirmation.iotp_Transaction_Detail_Result?.iotp_Transaction?.iotptrans_Id,
      preventBankTransmit: this.preventBankTransmit,
      pullOff: this.pullOff,
      return: this.Return,
      iotp_Transaction_Id: this.voidConfirmation.iotp_Transaction_Detail_Result?.iotp_Transaction?.id,
      comments: this.comments
    };
    this.processingEvent.emit(true);
    this.void_WebApi.Process(request)
      .subscribe((response) => {
        this.processingEvent.emit(false);
        this.dialogRef.close({ voidResponse: response });
      });
  }
}
*/
