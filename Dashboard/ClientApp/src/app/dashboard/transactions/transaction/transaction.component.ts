/*
TESTED 8/5/2024
*/
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { Iotp_Transaction_Detail_Result_Oasis_Model } from '../../../Model/Base/Iotp_Transaction_Detail_Result_Oasis_Model';
import { Iotp_Transaction_Detail_Result_Iotp_Trans_History_Model } from '../../../Model/Base/Iotp_Transaction_Detail_Result_Iotp_Trans_History_Model';
import { GroupByPipe } from '../../../Pipe/GroupByPipe';
import { Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model } from '../../../Model/Base/Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { RefundConfirmationComponent } from './refund-confirmation/refund-confirmation.component';
import { VoidConfirmationComponent } from './void-confirmation/void-confirmation.component';
import { VoidCancelConfirmationComponent } from './void-cancel/void-cancel.component';
import { CommentComponent } from './comment/comment.component';
import { RefundCancelConfirmationComponent } from './refund-cancel/refund-cancel.component';
import { Iotp_Transaction_Detail_Result_IOTP_Trans_Refund_Model } from '../../../Model/Base/Iotp_Transaction_Detail_Result_IOTP_Trans_Refund_Model';
import { RefundResponses_Model } from '../../../Model/Base/RefundResponses_Model';
import { PopupMessageComponent } from '../../../popup-message/popup-message.component';
import { VoidResponse_Model } from '../../../Model/Base/VoidResponse_Model';
import { RefundResponse_Model } from '../../../Model/Base/RefundResponse_Model';
import { CurrencyToTextPipe } from '../../../Pipe/currency-to-text';
import { TransactionGridService } from '../../../service/TransactionGrid.service';
import { ControlList_Model } from '../../../Model/Base/ControlList_Model';
import { SecurityService } from '../../../service/Security.service';
import { ReportviewerComponent } from '../../reportviewer/reportviewer.component';
import { ProfileService } from '../../../service/Profile.service';
import { Buffer } from 'buffer';
import { Profile_Request_Model } from '../../../Model/Base/Profile_Request_Model';
import { Profile_Returns_Model } from '../../../Model/Base/Profile_Returns_Model';
import { ReceiptService } from '../../../service/Receipt.service';
import { catchError, map, of } from 'rxjs';
import { TransactionService } from '../../../service/Transaction.service';
import { Iotp_Transaction_Detail_Result_Comment_Model } from '../../../Model/Base/Iotp_Transaction_Detail_Result_Comment_Model';
import { ConfirmationDialogComponent } from '../../../confirmation-dialog/confirmation-dialog.component';
import { CommentService } from '../../../service/Comment.service';
import { Action_Result_Model } from '../../../Model/Base/Action_Result_Model';


@Component({
    selector: 'dashboard-transaction',
    imports: [CommonModule, GroupByPipe, RefundConfirmationComponent, MatDialogModule, PopupMessageComponent,
      VoidConfirmationComponent, CommentComponent, RefundCancelConfirmationComponent, RouterModule, CurrencyToTextPipe,
      SecurityService, ReportviewerComponent, ProfileService, ReceiptService, TransactionService,
      ConfirmationDialogComponent, CommentService ],
    providers: [MatDialog],
    templateUrl: './transaction.component.html',
    styleUrls: ['./transaction.component.scss']
})
export class TransactionComponent {

  public isRefreshing: boolean = false;  // Flag indicating if data is being refreshed
  public creatingProfile: boolean = false;  // Flag indicating if a profile is being created
  public intialLoad: boolean = false;  // Flag indicating if the initial load is occurring

  public ControlList_Model = ControlList_Model;  // Model reference for control list

  id: number | undefined = undefined;  // Transaction ID

  // Getter for the transaction details
  get transaction() {
    return this.transactionService.transactionDetail;
  }

  // Getter for void transaction details
  get Void() {
    return this.transactionService.Void;
  }

  // Getter for void cancel details
  get voidCancel() {
    return this.transactionService.voidCancel;
  }

  // Getter for customer details
  get customer() {
    return this.transactionService.customer;
  }

  // Getter for comments
  get comments() {
    return this.transactionService.comments;    
  }

  // Getter for CSS styles
  get css() {
    return this.transactionService.css;
  }

  // Getter for deposit details
  get deposit(): Iotp_Transaction_Detail_Result_Oasis_Model | undefined {
    return this.transactionService.deposit;
  }

  // Getter for chargeback details
  get chargeBack(): string {
    return this.transactionService.chargeBack;
  }

  // Getter for transaction history
  get iotp_Trans_History(): Iotp_Transaction_Detail_Result_Iotp_Trans_History_Model[] | null | undefined {
    return this.transactionService.iotp_Trans_History;
  }

  // Method to parse ReDoc data
  public parseReDoc = (re_doc: string | null): any => {
    return this.transactionService.parseReDoc(re_doc);
  }

  // Getter for void cancellation eligibility
  get isVoidCancelable() {
    return this.transactionService.isVoidCancelable;
  }

  // Getter for ACH details
  get ach() {
    return this.transactionService.ach;
  }

  // Getter for card details
  get card() {
    return this.transactionService.card;
  }

  // Getter for processor reference
  get processor_Reference() {
    return this.transactionService.processor_Reference;
  }

  // Getter for merchant terminal split details
  get merchant_Terminal_Split(): Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model[] | null | undefined {
    return this.transactionService.merchant_Terminal_Split;
  }

  // Method to get the refund amount based on transaction ID
  refundAmount = (tid: string | null | undefined): number => {
    return this.transactionService.refundAmount(tid);
  };

  constructor(
    private route: ActivatedRoute,  // Injecting ActivatedRoute for route parameters
    private dialog: MatDialog,  // Injecting MatDialog for dialog handling
    private router: Router,  // Injecting Router for navigation
    private transactionGridService: TransactionGridService,  // Injecting TransactionGridService
    private transactionService: TransactionService,  // Injecting TransactionService
    private securityService: SecurityService,  // Injecting SecurityService
    private commentService: CommentService
  ) { }

  // ngOnInit lifecycle hook
  ngOnInit() {
    this.route.paramMap.subscribe(params => {
      // Get the 'iotp_Transaction_Id' parameter from the URL
      var id = params.get('id');
      if (id) {
        this.intialLoad = true;
        this.id = parseInt(atob(id));  // Decode and parse the ID
        // Fetch transaction details using the ID
        this.fetchTransactionDetails(this.id);
      } else {
        this.transactionGridService.load = true;
        this.router.navigate(['/transactions']);  // Redirect if no ID is found
      }
    });
  }

  // Method to fetch transaction details
  fetchTransactionDetails = (id: number | undefined) => {
    this.isRefreshing = true;

    if (id) {
      this.transactionService.fetchTransactionDetails(id).subscribe((results) => {
        this.isRefreshing = false;
        this.intialLoad = false;
        console.log('results', results);
        this.transactionGridService.refreshRecord(id).subscribe(() => { });
      }, (error) => {
        console.error('Error fetching transaction details:', error);
        this.showErrorMessage('Error Fetching Details', 'An error occurred while fetching the transaction details. Please try again later.');
        this.isRefreshing = false;
        this.intialLoad = false;
      });
    }
  }

  // Getter for the payment amount
  public get paymentAmount() {
    return this.transaction?.amount;
  }

  // Getter for the total refund amount
  public get refundTotalAmount() {
    return this.transactionService.refundTotalAmount;
  }

  // Getter for the total void amount
  public get voidTotalAmount() {
    return this.transactionService.voidTotalAmount;
  }

  // Method to show the refund dialog
  public showRefund = (split: Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model) => {
    const dialogRef = this.dialog.open(RefundConfirmationComponent, {
      data: {
        refundConfirmation: {
          split: split,
          iotp_Transaction: this.transactionService.transaction
        }
      }
    });

    dialogRef.componentInstance.refundConfirmation = {
      split: [],
      iotp_Transaction_Detail: this.transactionService.transaction
    }

    dialogRef.componentInstance.refundConfirmation.split?.push(split);

    dialogRef.componentInstance.processingEvent.subscribe((isProcessing) => {
      this.isRefreshing = isProcessing;
    });

    dialogRef.afterClosed().subscribe((data: { refundResponse: RefundResponses_Model }) => {
      if (data.refundResponse.response?.some(r => r.processState !== 'CompletedOk')) {
        const message = data.refundResponse.response.map(r => r.statusDesc).join('\n');
        this.showErrorMessage('Error in Refunding', message);
      }
      this.fetchTransactionDetails(this.id);
    }, (error) => {
      console.error('Error during refund dialog:', error);
      this.showErrorMessage('Error in Refunding', 'An unexpected error occurred. Please try again later.');
    });
  }

  // Method to show an error message in a popup
  private showErrorMessage(title: string, message: string) {
    this.dialog.open(PopupMessageComponent, {
      data: {
        title: title,
        message: message
      }
    });
  }

  // Method to show the print receipt dialog
  public showPrintReceipt() {
    if (this.transaction && this.transaction.iotptrans_Id) {
      this.transactionService.generateReceipt(this.transaction.iotptrans_Id, "pdf")
        .subscribe((data) => {
          if (data) {
            const url = window.URL.createObjectURL(data as Blob);
            window.open(url);
            window.URL.revokeObjectURL(url);
          } else {
            console.error('Failed to generate the receipt');
          }
        }, (error) => {
          console.error('Error generating receipt:', error);
        });
    }
  }

  // Method to show the email receipt dialog
  public showEmailReceipt = () => {
    if (this.transaction && this.transaction.iotptrans_Id) {
      this.transactionService.generateReceipt(this.transaction.iotptrans_Id, "CSV")
        .subscribe((data) => {
          if (data) {
            const csv = atob(data as string);
            const subject = encodeURIComponent(this.transaction?.iotptrans_Id ?? '');
            const mailtoLink = `mailto:?subject=${subject}&body=${encodeURIComponent(csv)}`;
            window.location.href = mailtoLink;
          } else {
            console.error('Failed to generate the receipt');
          }
        }, (error) => {
          console.error('Error generating receipt:', error);
        });
    }
  }

  // Method to show the void transaction dialog
  public showVoid = () => {
    if (this.transaction) {
      const dialogRef = this.dialog.open(VoidConfirmationComponent, {
        data: {
          voidConfirmation: {
            iotp_Transaction_Detail_Result: this.transactionService.transaction
          }
        }
      });

      dialogRef.componentInstance.voidConfirmation = {
        iotp_Transaction_Detail_Result: this.transactionService.transaction
      };

      dialogRef.componentInstance.processingEvent.subscribe((isProcessing) => {
        this.isRefreshing = isProcessing;
      });

      dialogRef.afterClosed().subscribe((data: { voidResponse: VoidResponse_Model }) => {
        if (data.voidResponse.processState !== 'CompletedOk' && data.voidResponse.statusDesc) {
          this.showErrorMessage('Error in Void', data.voidResponse.statusDesc);
        }
        this.fetchTransactionDetails(this.id);
      }, (error) => {
        console.error('Error during void dialog:', error);
        this.showErrorMessage('Error in Void', 'An unexpected error occurred. Please try again later.');
      });
    }
  }

  // Method to show the void cancel dialog
  public showVoidCancel = () => {
    if (this.transaction) {
      const dialogRef = this.dialog.open(VoidCancelConfirmationComponent, {
        data: {
          voidConfirmation: {
            iotp_Transaction_Detail_Result: this.transactionService.transaction
          }
        }
      });

      dialogRef.componentInstance.voidCancelConfirmation = {
        iotp_Transaction_Detail_Result: this.transactionService.transaction
      };

      dialogRef.componentInstance.processingEvent.subscribe((isProcessing) => {
        this.isRefreshing = isProcessing;
      });

      dialogRef.afterClosed().subscribe((data: { voidResponse: VoidResponse_Model }) => {
        if (data.voidResponse.processState !== 'CompletedOk' && data.voidResponse.statusDesc) {
          this.showErrorMessage('Error in Void Cancel', data.voidResponse.statusDesc);
        }
        this.fetchTransactionDetails(this.id);
      }, (error) => {
        console.error('Error during void cancel dialog:', error);
        this.showErrorMessage('Error in Void Cancel', 'An unexpected error occurred. Please try again later.');
      });
    }
  }

  // Method to show the refund cancel dialog
  public showRefundCancel = (split: Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model) => {
    if (this.transaction) {
      const dialogRef = this.dialog.open(RefundCancelConfirmationComponent, {
        data: {
          refundConfirmation: {
            iotp_Transaction_Detail_Result: this.transactionService.transaction,
            merchant_Terminal_Split: split,
            iotp_Trans_Refund: this.findRefund(split.tid)
          }
        }
      });

      dialogRef.componentInstance.refundCancelConfirmation = {
        iotp_Transaction_Detail_Result: this.transactionService.transaction,
        merchant_Terminal_Split: split,
        iotp_Trans_Refund: this.findRefund(split.tid)
      };

      dialogRef.componentInstance.processingEvent.subscribe((isProcessing) => {
        this.isRefreshing = isProcessing;
      });

      dialogRef.afterClosed().subscribe((data: { refundResponse: RefundResponse_Model }) => {
        if (data.refundResponse.processState !== 'CompletedOk' && data.refundResponse.statusDesc) {
          this.showErrorMessage('Error in Refund Cancel', data.refundResponse.statusDesc);
        }
        this.fetchTransactionDetails(this.id);
      }, (error) => {
        console.error('Error during refund cancel dialog:', error);
        this.showErrorMessage('Error in Refund Cancel', 'An unexpected error occurred. Please try again later.');
      });
    }
  }

  // Method to find a refund by transaction ID
  findRefund = (tid: string | null | undefined): Iotp_Transaction_Detail_Result_IOTP_Trans_Refund_Model | null | undefined => {
    return this.transactionService.findRefund(tid);
  }

  // Method to show the add comment dialog
  public showComment = (comment?: Iotp_Transaction_Detail_Result_Comment_Model | null | undefined) => {
    if (this.transaction) {
      const dialogRef = this.dialog.open(CommentComponent);            
      dialogRef.componentInstance.comment = {
        iotp_Transaction_Detail_Result: this.transactionService.transaction,
        comment : comment
      };

      dialogRef.componentInstance.processingEvent.subscribe((isProcessing) => {
        this.isRefreshing = isProcessing;
      });

      dialogRef.afterClosed().subscribe((result: any) => {
        this.fetchTransactionDetails(this.id);
      }, (error) => {
        console.error('Error during add comment dialog:', error);
        this.showErrorMessage('Error Adding Comment', 'An unexpected error occurred. Please try again later.');
      });
    }
  }

  public deleteComment(comment: Iotp_Transaction_Detail_Result_Comment_Model) {
    const dialogRef = this.dialog.open(ConfirmationDialogComponent, {
      data: {
        title: 'Confirmation',
        message: 'Are you sure you want to delete this comment?',
        trueButton: 'Yes',
        falseButton: 'No',
      }
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        if (comment) {
          this.commentService.delete({
            comments: comment.comments,
            id: comment.id,
            iotptrans_Id: this.transaction?.iotptrans_Id,
            iotp_Transaction_Id : this.transaction?.id
          }).subscribe((result: Action_Result_Model) => {
            if (!result.valid) {
              this.openPopup('Failed to Delete', 'Unable to delete this record.' + result.exception);
            }
            else {
              this.fetchTransactionDetails(this.id);
            }
          });
        }
      }
    });
  }

  // Method to close the transaction view and refresh the grid
  public close() {
    this.transactionGridService.refreshRecord(this.id)
      .pipe(
        map(() => {
          console.log('close transaction');          
          this.router.navigate(['/transactions']);
        }),
        catchError((error) => {
          console.error('Error during close operation:', error);
          this.showErrorMessage('Error Closing', 'An error occurred while closing the transaction view.');
          return of(null);
        })
      )
      .subscribe();
  }

  // Method to view the Epay report
  public viewEpay() {
    if (this.transaction && this.transaction.ePayURL) {
      const parts = this.transaction.ePayURL.split('/');
      const system = parts[1];
      const folder = decodeURIComponent(parts[2]);
      const report = parts[3];

      const dialogRef = this.dialog.open(ReportviewerComponent, {
        data: {
          system: system,
          folder: folder,
          report: report,
          parameters: `IotpTransId=${this.transaction.iotptrans_Id}`
        }
      });

      dialogRef.afterClosed().subscribe((result: any) => {
        this.fetchTransactionDetails(this.id);
      }, (error) => {
        console.error('Error during Epay view:', error);
        this.showErrorMessage('Error Viewing Epay', 'An unexpected error occurred. Please try again later.');
      });
    }
  }

  // Method to check if Epay is available
  hasEpay() {
    return this.transaction?.ePayURL;
  }

  // Method to save a profile
  public saveProfile() {
    if (!this.transaction) return;

    const profile_Request: Profile_Request_Model = {
      card: null,
      customer: null,
      profile_Merchant_Terminal: null,
      account_Id: null,
      profile_Id: null,
      default_Account: null,
      iotp_Trans_Id: this.transactionService.transactionDetail?.iotptrans_Id,
      returns: Profile_Returns_Model.Iotp_Transaction_Detail
    };

    this.creatingProfile = true;
    this.transactionService.saveProfile(profile_Request).subscribe((result) => {
      this.creatingProfile = false;
      if (!result?.valid) {
        this.showErrorMessage("Error Saving Profile", result?.exception ?? "");
      }
    }, (error) => {
      this.creatingProfile = false;
      console.error('Error saving profile:', error);
    });
  }

  // ngAfterViewChecked lifecycle hook
  ngAfterViewChecked() {
    this.securityService.apply();
  }

  // Method to show the profile
  showProfile(profileId: string) {
    if (this.id) {
      this.router.navigate(['/profile', Buffer.from(profileId.toString()).toString('base64'), 'transaction/' + Buffer.from(this.id.toString()).toString('base64')]);
    }
  }

  //Display a messsage to the user
  private openPopup = (title: string, message: string): void => {
    this.dialog.open(PopupMessageComponent, {
      data: { title, message }
    });
  }

}
