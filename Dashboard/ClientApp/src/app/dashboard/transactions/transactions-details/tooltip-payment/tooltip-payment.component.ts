import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { GridTransaction_Model } from '../../../../Model/Base/GridTransaction_Model';

@Component({
    selector: 'transaction-details-tooltip-payment',
    imports: [CommonModule],
    templateUrl: './tooltip-payment.component.html',
    styleUrls: ['./tooltip-payment.component.scss']
})
export class TooltipPaymentComponent {
  _transaction: GridTransaction_Model | null = null;

  @Input()
  get transaction() {
    return this._transaction;
  }
  set transaction(value: GridTransaction_Model | null) {
    this._transaction = value;
    
  }    

  get cardNumber() : string | null | undefined {
    const card = this._transaction?.iotp_Transaction_Detail_Card?.[0];
    return card?.number || '';    
  }

  get brand(): string | null | undefined {
    const transaction = this._transaction?.iotp_Transaction;
    return transaction?.description || '';
  }

  get cardExpiration(): Date  | null | undefined  {
    const card = this._transaction?.iotp_Transaction_Detail_Card?.[0];
    return card?.expiration || null;
  }

  get cardHolder(): string | null | undefined {
    const card = this._transaction?.iotp_Transaction_Detail_Card?.[0];
    return card?.card_Holder_Name || '';
  }

  get cardProcessReference(): (string | null | undefined)[] {
    return this._transaction?.iotp_Transaction_Detail_Card?.map(card => card.processor_Reference) || [];
  }

  get cardAuthorizationCode(): (string | null | undefined)[] {
    return this._transaction?.iotp_Transaction_Detail_Card?.map(card => card.authorization_Code) || [];
  }

  get achParticipant_Id(): string | null | undefined {
    const ach = this._transaction?.iotp_Transaction_Detail_Ach?.[0];
    return ach?.participant_Id;
  }

  get achHeader(): string | null | undefined  {
    const ach = this._transaction?.iotp_Transaction_Detail_Ach?.[0];
    return ach?.ach_Header || '';
  }

  get achAccount(): string | null | undefined  {
    const ach = this._transaction?.iotp_Transaction_Detail_Ach?.[0];
    return ach?.account || '';
  }

  get achRouting(): string | null | undefined  {
    const ach = this._transaction?.iotp_Transaction_Detail_Ach?.[0];
    return ach?.routing || '';
  }

}
