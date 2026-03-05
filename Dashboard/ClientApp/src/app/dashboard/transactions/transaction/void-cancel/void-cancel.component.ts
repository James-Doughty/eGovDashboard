/*
TEST 8/5/2024
*/

import { Component, EventEmitter, Inject, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { PopupMessageComponent } from '../../../../popup-message/popup-message.component';
import { Void_WebApi } from '../../../../WebApi/Base/Void_WebApi';
import { VoidCancelRequest_Model } from '../../../../Model/Base/VoidCancelRequest_Model';
import { VoidCancelConfirmation } from '../../../../Model/Custom/VoidCancelConfirmation';
import { FormsModule } from '@angular/forms';
import { InputsModule } from '@progress/kendo-angular-inputs';

@Component({
    selector: 'void-cancel',
    imports: [CommonModule, FormsModule, InputsModule],
    providers: [Void_WebApi],
    templateUrl: './void-cancel.component.html',
    styleUrls: ['./void-cancel.component.scss']
})
export class VoidCancelConfirmationComponent {
  private _comments: string | null | undefined = null;

  @Output() processingEvent: EventEmitter<boolean> = new EventEmitter<boolean>();

  // Getter for merchant terminal splits
  public get splits() {
    return this.voidCancelConfirmation?.iotp_Transaction_Detail_Result?.merchant_Terminal_Split;
  }

  // Getter for the transaction ID
  public get iotptrans_Id() {
    return this.voidCancelConfirmation?.iotp_Transaction_Detail_Result?.iotp_Transaction?.iotptrans_Id;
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
    @Inject(MAT_DIALOG_DATA) public voidCancelConfirmation: VoidCancelConfirmation,
    private void_WebApi: Void_WebApi
  ) { }

  ngOnInit() {
    // Initialization logic, if any
  }

  // Close the dialog when the user clicks the close button
  onCloseClick = (): void => {
    this.dialogRef.close();
  }

  // Handle the void cancel button click
  onVoidClick = (): void => {
    // Prepare the request object
    var request: VoidCancelRequest_Model = {
      iotptrans_Id: this.voidCancelConfirmation.iotp_Transaction_Detail_Result?.iotp_Transaction?.iotptrans_Id,
      comments: this.comments,
      iotp_Transaction_Id: this.voidCancelConfirmation.iotp_Transaction_Detail_Result?.id
    };

    // Emit processing event to indicate the start of processing
    this.processingEvent.emit(true);

    // Call the API to process the void cancel request
    this.void_WebApi.Cancel(request).subscribe(
      (response) => {
        // Emit processing event to indicate the end of processing
        this.processingEvent.emit(false);
        // Close the dialog and pass the response data
        this.dialogRef.close({ voidResponse: response });
      },
      (error) => {
        // Handle errors
        console.error('Error during void cancel processing:', error);
        // Emit processing event to indicate the end of processing
        this.processingEvent.emit(false);
        // Display an error message
        this.dialogRef.close({ error: 'Error during void cancel processing. Please try again later.' });
      }
    );
  }
}



/*
import { Component, EventEmitter, Inject, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { PopupMessageComponent } from '../../../../popup-message/popup-message.component';
import { Void_WebApi } from '../../../../WebApi/Base/Void_WebApi';
import { VoidCancelRequest_Model } from '../../../../Model/Base/VoidCancelRequest_Model';
import { VoidCancelConfirmation } from '../../../../Model/Custom/VoidCancelConfirmation';
import { FormsModule } from '@angular/forms';
import { InputsModule } from '@progress/kendo-angular-inputs';

@Component({
  selector: 'void-cancel',
  standalone: true,
  imports: [CommonModule, FormsModule, InputsModule],
    providers: [Void_WebApi],
  templateUrl: './void-cancel.component.html',
  styleUrls: ['./void-cancel.component.scss']
})
export class VoidCancelConfirmationComponent {
  private _comments: string | null | undefined = null;

  @Output() processingEvent: EventEmitter<boolean> = new EventEmitter<boolean>();

  public get splits() {
    return this.voidCancelConfirmation?.iotp_Transaction_Detail_Result?.merchant_Terminal_Split;
  }

  public get iotptrans_Id() {
    return this.voidCancelConfirmation?.iotp_Transaction_Detail_Result?.iotp_Transaction?.iotptrans_Id;
  }

  public get comments() {
    return this._comments;
  }
  public set comments(value: string | null | undefined) {
    this._comments = value;
  }

  constructor(
    public dialogRef: MatDialogRef<PopupMessageComponent>,
    @Inject(MAT_DIALOG_DATA) public voidCancelConfirmation: VoidCancelConfirmation,
    private void_WebApi: Void_WebApi
  ) {

  }

  ngOnInit() {
  }

  onCloseClick = (): void => {
    // Close the dialog when the user clicks the close button
    this.dialogRef.close();
  }

  onVoidClick = (): void => {
    var request: VoidCancelRequest_Model = {
      iotptrans_Id: this.voidCancelConfirmation.iotp_Transaction_Detail_Result?.iotp_Transaction?.iotptrans_Id,
      comments: this.comments,
      iotp_Transaction_Id: this.voidCancelConfirmation.iotp_Transaction_Detail_Result?.id
    };
    this.processingEvent.emit(true);
    this.void_WebApi.Cancel(request)
      .subscribe((response) => {
        this.processingEvent.emit(false);
        this.dialogRef.close({ voidResponse: response });
      });
  }
}
*/
