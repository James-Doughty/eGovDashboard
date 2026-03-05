/*
TESTED 7/24/2024
*/
import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { GridTransaction_Model } from '../../../../Model/Base/GridTransaction_Model';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { GridTransaction_Oasis_Model } from '../../../../Model/Base/GridTransaction_Oasis_Model';

@Component({
    selector: 'transaction-details-tooltip-oasis',
    imports: [CommonModule, FontAwesomeModule],
    templateUrl: './tooltip-oasis.component.html',
    styleUrls: ['./tooltip-oasis.component.scss']
})
export class TooltipOasisComponent {
  _transaction: GridTransaction_Model | null = null;
  _deposit: GridTransaction_Oasis_Model | undefined = undefined;
  _chargeBack: GridTransaction_Oasis_Model[] | undefined = undefined;

  @Input()
  get transaction(): GridTransaction_Model | null {
    return this._transaction;
  }
  set transaction(value: GridTransaction_Model | null) {
    this._transaction = value;
    if (this._transaction) {
      const iotptransId = this._transaction.iotp_Transaction?.iotptrans_Id;
      this._deposit = this._transaction.oasis?.find((item) => item.iotptrans_Id === iotptransId);
      this._chargeBack = this._transaction.oasis?.filter((item) => item.iotptrans_Id !== iotptransId);
    } else {
      this._deposit = undefined;
      this._chargeBack = undefined;
    }
  }

  get deposit(): GridTransaction_Oasis_Model | undefined {
    return this._deposit;
  }

  get chargeBack(): string {
    return this._chargeBack?.map((item) => item.cr_Number)?.join(',') ?? '';
  }

  public parseReDoc = (): Array<string> => {
    var re_docs_ids: Array<string> = [];
    if (this.deposit?.re_Number?.trim()) {
      var re_docs: Array<any> = JSON.parse(this.deposit?.re_Number);
      re_docs.forEach((re) => {
        re_docs_ids.push(re.RE_DOC_ID);
      });
    }
    return re_docs_ids;
  }
}
