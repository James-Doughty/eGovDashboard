/*
TEST 8/5/2024
*/
import { Component, EventEmitter, Inject, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Comment } from '../../../../Model/Custom/Comment';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { PopupMessageComponent } from '../../../../popup-message/popup-message.component';
import { Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model } from '../../../../Model/Base/Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model';
import { CommentRequest_Model } from '../../../../Model/Base/CommentRequest_Model';
import { InputsModule } from '@progress/kendo-angular-inputs';
import { FormsModule } from '@angular/forms';
import { CommentService } from '../../../../service/Comment.service';

@Component({
    selector: 'app-comment',
  imports: [CommonModule, FormsModule, InputsModule, CommentService],
    providers: [],
    templateUrl: './comment.component.html',
    styleUrls: ['./comment.component.scss']
})
export class CommentComponent {
  private _comments: string | null | undefined = null;

  @Output() processingEvent: EventEmitter<boolean> = new EventEmitter<boolean>();

  // Getter for merchant terminal splits
  public get splits() {
    return this.comment?.iotp_Transaction_Detail_Result?.merchant_Terminal_Split;
  }

  // Retrieve the merchant name from the split
  public merchant_Name(split: Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model | null | undefined) {
    return split?.merchant_Name;
  }

  // Retrieve the terminal name from the split
  public terminal_Name(split: Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model | null | undefined) {
    return split?.terminal_Name;
  }

  // Get the capture date of the transaction
  public get capture_Date() {
    return this.comment?.iotp_Transaction_Detail_Result?.iotp_Transaction?.capture_Date;
  }

  // Get the transaction ID
  public get iotptrans_Id() {
    return this.comment?.iotp_Transaction_Detail_Result?.iotp_Transaction?.iotptrans_Id;
  }

  // Get the split amount from the split model
  public split_Amount(split: Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model | null | undefined) {
    return split?.split_Amount;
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
    @Inject(MAT_DIALOG_DATA) public comment: Comment,
    private commentService: CommentService
  ) { }

  ngOnInit() {
    // Initialization logic if necessary
    if (this.comment.comment != null) {
      this._comments = this.comment.comment.comments;
    }
  }

  // Close the dialog when the user clicks the close button
  onCloseClick = (): void => {
    this.dialogRef.close();
  }

  // Handle the add comment button click
  onSaveClick = (): void => {
    // Prepare the request object
    var request: CommentRequest_Model = {
      iotptrans_Id: this.comment?.iotp_Transaction_Detail_Result?.iotp_Transaction?.iotptrans_Id,
      iotp_Transaction_Id: this.comment?.iotp_Transaction_Detail_Result?.iotp_Transaction?.id,
      comments: this.comments,
      id: this.comment.comment?.id
    };

    // Emit processing event to indicate the start of processing
    this.processingEvent.emit(true);

    // Call the API to add the comment    
    this.commentService.save(request).subscribe(
      (response) => {
        // Emit processing event to indicate the end of processing
        this.processingEvent.emit(false);
        // Close the dialog and pass the response data
        this.dialogRef.close({ response });
      },
      (error) => {
        // Handle errors
        console.error('Error during comment submission:', error);
        // Emit processing event to indicate the end of processing
        this.processingEvent.emit(false);
        // Display an error message
        this.dialogRef.close({ error: 'Error during comment submission. Please try again later.' });
      }
    );
  }

  // Check if there are comments present
  hasComments = (): boolean => {
    return this.comments ? this.comments.length > 0 : false;
  }
}
