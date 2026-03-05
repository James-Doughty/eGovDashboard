/*
TESTED 7/24/2024
*/
import { Component, Input } from '@angular/core';

import { GridTransaction_Iotp_Customer_Model } from '../../../../Model/Base/GridTransaction_Iotp_Customer_Model';
import { PhoneNumberPipe } from '../../../../Pipe/PhoneNumberPipe';
import { GridTransaction_Model } from '../../../../Model/Base/GridTransaction_Model';

@Component({
    selector: 'transaction-details-tooltip-customer',
    imports: [PhoneNumberPipe],
    templateUrl: './tooltip-customer.component.html',
    styleUrls: ['./tooltip-customer.component.scss']
})
export class TooltipCustomerComponent {
  _transaction: GridTransaction_Model | null = null;

  @Input()
  get transaction(): GridTransaction_Model | null {
    return this._transaction;
  }
  set transaction(value: GridTransaction_Model | null) {
    this._transaction = value;
  }    

  get customer(): GridTransaction_Iotp_Customer_Model | null | undefined {
    return this._transaction?.iotp_Customer;
  }

}
