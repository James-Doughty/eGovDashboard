import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { GridTransaction_Model } from '../../../../Model/Base/GridTransaction_Model';
import { GroupByPipe } from '../../../../Pipe/GroupByPipe';
import { GridTransaction_Iotp_Trans_History_Model } from '../../../../Model/Base/GridTransaction_Iotp_Trans_History_Model';

@Component({
    selector: 'transaction-details-tooltip-status-history',
    imports: [CommonModule, GroupByPipe],
    templateUrl: './tooltip-status-history.component.html',
    styleUrls: ['./tooltip-status-history.component.scss']
})
export class TooltipStatusComponent {
  _transaction: GridTransaction_Model | null = null;

  @Input()
  get transaction(): GridTransaction_Model | null {
    return this._transaction;
  }
  set transaction(value: GridTransaction_Model | null) {
    this._transaction = value;

  }    

  get iotp_Trans_History(): GridTransaction_Iotp_Trans_History_Model[] | null | undefined {
    return this._transaction?.iotp_Trans_History;
  }

}
