import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { GridTransaction_Model } from '../../../../Model/Base/GridTransaction_Model';
import { GridTransaction_Merchant_Terminal_Split_Model } from '../../../../Model/Base/GridTransaction_Merchant_Terminal_Split_Model';

@Component({
    selector: 'transaction-details-tooltip-payment-split',
    imports: [CommonModule],
    templateUrl: './tooltip-payment-split.component.html',
    styleUrls: ['./tooltip-payment-split.component.scss']
})
export class TooltipPaymentSplitComponent {
  _transaction: GridTransaction_Model | null = null;

  @Input()
  get transaction(): GridTransaction_Model | null {
    return this._transaction;
  }
  set transaction(value: GridTransaction_Model | null) {
    this._transaction = value;
  }

  get merchant_Terminal_Split(): GridTransaction_Merchant_Terminal_Split_Model[] | null | undefined {
    return this._transaction?.merchant_Terminal_Split;
  }

  // Get the refund amount based on the tid
  refundAmount = (tid: string | null | undefined): number => {
    if (tid && this._transaction?.iotp_Trans_Refund) {
      const refunds = this._transaction.iotp_Trans_Refund.filter((refund) => refund.tid === tid);
      return refunds.reduce((total, refund) => total + (refund.split_Amount || 0), 0);
    }

    return 0;
  };
}
