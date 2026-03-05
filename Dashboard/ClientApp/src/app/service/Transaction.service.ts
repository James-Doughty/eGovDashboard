import { Injectable, NgModule } from "@angular/core";
import { Iotp_Transaction_Detail_Result_Model } from "../Model/Base/Iotp_Transaction_Detail_Result_Model";
import { Iotp_Transaction_Detail_Result_Oasis_Model } from "../Model/Base/Iotp_Transaction_Detail_Result_Oasis_Model";
import { Iotp_Transaction_Detail_Result_WebApi } from "../WebApi/Base/Iotp_Transaction_Detail_Result_WebApi";
import { Observable, catchError, map, of } from "rxjs";
import { Iotp_Transaction_Detail_Result_Iotp_Trans_History_Model } from "../Model/Base/Iotp_Transaction_Detail_Result_Iotp_Trans_History_Model";
import * as _ from 'lodash-es';
import { Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model } from "../Model/Base/Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model";
import { ReceiptService } from "./Receipt.service";
import { ReportDataRenderResponse_Model } from "../Model/Base/ReportDataRenderResponse_Model";
import { Iotp_Transaction_Detail_Result_IOTP_Trans_Refund_Model } from "../Model/Base/Iotp_Transaction_Detail_Result_IOTP_Trans_Refund_Model";
import { Profile_Request_Model } from "../Model/Base/Profile_Request_Model";
import { ProfileService } from "./Profile.service";
import { Profile_Returns_Model } from "../Model/Base/Profile_Returns_Model";
import { Action_Result_Model } from "../Model/Base/Action_Result_Model";

@Injectable({
  providedIn: 'root'
})
@NgModule({
  imports: [ReceiptService, ProfileService],
  providers: [Iotp_Transaction_Detail_Result_WebApi]
})
export class TransactionService {

  private _transaction: Iotp_Transaction_Detail_Result_Model | undefined;
  private _deposit: Iotp_Transaction_Detail_Result_Oasis_Model | undefined = undefined;
  private _chargeBack: Iotp_Transaction_Detail_Result_Oasis_Model[] | undefined = undefined;
  private _processor_Reference: any = [];

  get transaction() {
    return this._transaction;
  }

  get transactionDetail() {
    return this._transaction?.iotp_Transaction;
  }

  get Void() {
    return this._transaction?.iotp_Transaction?.void?.find((v) => (v.voidableAmount ? v.voidableAmount : 0) > 0 && !v.voidCancelable);
  }

  get voidCancel() {
    return this._transaction?.iotp_Transaction?.void?.find((v) => v.voidCancelable);
  }

  get customer() {
    return this._transaction?.iotp_Customer;
  }

  get comments() {
    return this._transaction?.comment;
  }

  get ach() {
    if (this._transaction?.iotp_Transaction_Detail_Ach) {
      if (this._transaction?.iotp_Transaction_Detail_Ach?.length > 0) {
        return this._transaction?.iotp_Transaction_Detail_Ach[0];
      }
    }
    return null
  }

  get card() {
    if (this._transaction?.iotp_Transaction_Detail_Card) {
      if (this._transaction?.iotp_Transaction_Detail_Card?.length > 0) {
        return this._transaction?.iotp_Transaction_Detail_Card[0];
      }
    }
    return null;
  }  
  get deposit(): Iotp_Transaction_Detail_Result_Oasis_Model | undefined {
    return this._deposit;
  }

  get chargeBack(): string {
    return this._chargeBack?.map((item) => item.cr_Number)?.join(',') ?? '';
  }

  get iotp_Trans_History(): Iotp_Transaction_Detail_Result_Iotp_Trans_History_Model[] | null | undefined {
    return this._transaction?.iotp_Trans_History;
  }

  get css() {
    var brand: string | undefined;
    if (this.card?.iotp_Brand_Id === 1) {
      brand = "visa";
    }
    else if (this.card?.iotp_Brand_Id === 7) {
      brand = "mastercard";
    }
    else if (this.card?.iotp_Brand_Id === 2) {
      brand = "american-express";
    }
    else if (this.card?.iotp_Brand_Id === 4) {
      brand = "discover";
    }
    else {
      brand = this._transaction?.iotp_Transaction?.description?.replace('/', '-').replace(' ', '-');
    }
    brand = brand + "-logo";
    return brand;
  }

  get isVoidCancelable() {
    return _.find(this._transaction?.iotp_Transaction?.void, ((v) => v.voidCancelable));
  }
  get processor_Reference() {
    return this._processor_Reference;
  }

  get merchant_Terminal_Split(): Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model[] | null | undefined {
    return this._transaction?.merchant_Terminal_Split;
  }

  get refundTotalAmount() {
    if (this._transaction?.iotp_Trans_Refund) {
      return this._transaction.iotp_Trans_Refund.reduce((sum, refund) => sum + (refund.split_Amount ?? 0), 0);
    }
    return 0;
  }

  get voidTotalAmount() {
    if (this._transaction?.iotp_Transaction?.void) {
      return this._transaction?.iotp_Transaction?.void.filter((_void) => _void.voidCancelable).reduce((sum, _void) => sum + (_void.voidableAmount ?? 0), 0);
    }
    return 0;
  }


  public parseReDoc = (re_doc: string | null): any => {
    if (re_doc?.trim()) {
      console.log('re_doc', re_doc);
      return JSON.parse(re_doc);
    }
  }

  // Get the refund amount based on the tid
  public refundAmount = (tid: string | null | undefined): number => {
    if (tid && this._transaction?.iotp_Trans_Refund) {
      const refunds = this._transaction.iotp_Trans_Refund.filter((refund) => refund.tid === tid);
      return refunds.reduce((total, refund) => total + (refund.split_Amount || 0), 0);
    }
    return 0;
  };

  constructor(/*
    private transactionService: TransactionGridService,*/
    private profileService: ProfileService,
    private iotp_Transaction_Detail_Result_WebApi: Iotp_Transaction_Detail_Result_WebApi,
    private receiptService: ReceiptService) {

  }

  public fetchTransactionDetails(id: number): Observable<Iotp_Transaction_Detail_Result_Model | undefined | null> {
    return this.iotp_Transaction_Detail_Result_WebApi.By_Id({ id })
      .pipe(
        map((results: Iotp_Transaction_Detail_Result_Model | undefined) => {
          this._transaction = results;
          if (results) {
            // Additional processing can be done here if needed
            const iotptransId = results.iotp_Transaction?.iotptrans_Id;
            this._deposit = results.oasis?.find((item) => item.iotptrans_Id === iotptransId);
            this._chargeBack = results.oasis?.filter((item) => item.iotptrans_Id !== iotptransId);
            this._processor_Reference = results.iotp_Transaction_Detail_Card?.map(card => ({
              processor_Reference: card.processor_Reference,
              account_Type: card.account_Type
            }));
            
            // Returning the processed result, if needed
            return results;
          }
          return results;
        }),
        catchError((error) => {
          console.error('Error fetching transaction details:', error);
          // You can either handle the error globally or pass it up to the caller
          return of(null); // Return an observable with a null value as a fallback
        })
      );
  }

  generateReceipt(iotptrans_Id: string, format: string): Observable<Blob | string | null> {
    console.log('generateReceipt');
    return this.receiptService.generateReceipt({
      iotptrans_Id: iotptrans_Id,
      format: format
    })
      .pipe(
        map((results) => {
          if (results.valid) {
            const reportDataRenderResponse = results.object as ReportDataRenderResponse_Model;
            if (reportDataRenderResponse.file && format == "pdf") {
              // Convert base64 to Blob
              return this.base64ToBlob(reportDataRenderResponse.file, 'application/pdf');
            }
            else if (reportDataRenderResponse.file && format == "pdf") {
              return atob(reportDataRenderResponse.file);
            }
          }
          return null;
        }),
        catchError((error) => {
          console.error('Error generating receipt:', error);
          return of(null); // Return null as a fallback
        })
      );
  }

  findRefund = (tid: string | null | undefined): Iotp_Transaction_Detail_Result_IOTP_Trans_Refund_Model | null | undefined => {
    if (tid && this._transaction?.iotp_Trans_Refund) {
      const refunds = this._transaction.iotp_Trans_Refund.filter((refund) => refund.tid === tid);
      if (refunds) {
        if (refunds.length > 0) {
          return refunds[refunds.length - 1];
        }
      }
    }
    return null;
  }

  saveProfile(profileRequest: Profile_Request_Model): Observable<Action_Result_Model | null> {
    return this.profileService.Store(profileRequest)
      .pipe(
        map((results) => {
          if (results.valid) {
            this._transaction = results.object as Iotp_Transaction_Detail_Result_Model;
            const iotptransId = this._transaction.iotp_Transaction?.iotptrans_Id;
            this._deposit = this._transaction.oasis?.find((item) => item.iotptrans_Id === iotptransId);
            this._chargeBack = this._transaction.oasis?.filter((item) => item.iotptrans_Id !== iotptransId);
            this._processor_Reference = this._transaction.iotp_Transaction_Detail_Card?.map(card => ({
              processor_Reference: card.processor_Reference,
              account_Type: card.account_Type
            }));
            // Return the processed result
          }
          return results; // Return null if not valid
        }),
        catchError((error) => {
          console.error('Error saving profile:', error);
          return of(null); // Return an observable with a null value as a fallback
        })
      );
  }

  private base64ToBlob(base64: string, contentType: string): Blob {
    const byteCharacters = atob(base64);
    const byteNumbers = new Array(byteCharacters.length);
    for (let i = 0; i < byteCharacters.length; i++) {
      byteNumbers[i] = byteCharacters.charCodeAt(i);
    }
    const byteArray = new Uint8Array(byteNumbers);
    return new Blob([byteArray], { type: contentType });
  }
}
