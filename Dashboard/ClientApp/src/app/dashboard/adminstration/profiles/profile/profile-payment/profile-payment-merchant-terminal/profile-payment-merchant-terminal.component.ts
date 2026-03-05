import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { TerminalService } from '../../../../../../service/Terminal.service';
import { Terminal_Model } from '../../../../../../Model/Base/Terminal_Model';
import * as _ from 'lodash-es'
import { MerchantService } from '../../../../../../service/Merchant.service';
import { Merchant_Model } from '../../../../../../Model/Base/Merchant_Model';
import { switchMap } from 'rxjs';

@Component({
    selector: 'profile-payment-merchant-terminal',
    imports: [CommonModule, FormsModule, TerminalService, MerchantService],
    templateUrl: './profile-payment-merchant-terminal.component.html',
    styleUrl: './profile-payment-merchant-terminal.component.scss'
})
export class ProfilePaymentMerchantTerminalComponent {
  private _merchants: Array<Merchant_Model> = [];
  private _merchantId: number | null | undefined = null;
  private _terminals: Array<Terminal_Model> = [];
  private _terminalId: number | null | undefined = null;

  @Output() terminalChange: EventEmitter<Terminal_Model | null | undefined> = new EventEmitter<Terminal_Model | null | undefined>();
  @Output() merchantChange: EventEmitter<Merchant_Model | null | undefined> = new EventEmitter<Merchant_Model | null | undefined>();

  get merchants() {
    return this._merchants;
  }

  get terminals() {
    return this._terminals;
  }

  get merchantId() {
    return this._merchantId?.toString();
  }
  set merchantId(value: string | null | undefined) {
    var merch = null;
    if (value) {
      this._merchantId = parseInt(value);
      merch = _.find(this._merchants, (m) => m.id === this._merchantId);
    }
    this.merchantChange.emit(merch);
    this.load_Terminals(this._merchantId);
  }

  get terminalId() {
    return this._terminalId?.toString();
  }
  set terminalId(value: string | null | undefined) {
    var term = null;
    if (value) {
      this._terminalId = parseInt(value);
      term = _.find(this._terminals, (t) => t.id === this._terminalId);;
    }
    console.log('term', term);
    this.terminalChange.emit(term);
  }

  constructor(private terminalService: TerminalService, private merchantService: MerchantService) {

  }

  ngOnInit() {
    this.load_Merchants();
  }

  private load_Merchants() {
    this.merchantService.by_User_Id().pipe(
      switchMap(results => {
        this._merchants = results;
        return this._merchants; // Return the merchants
      })
    ).subscribe();
  }

  private load_Terminals(merchantId: number | null | undefined) {
    if (!merchantId) {
      this._terminals = []; // Set _terminals to an empty array if merchantId is null or undefined
      return;
    }

    this.terminalService.by_Merchant_Id(merchantId).pipe(
      switchMap(result => {
        this._terminals = result; // Assign result to _terminals
        return result; // Return the result to continue the observable chain
      })
    ).subscribe();
  }
}
