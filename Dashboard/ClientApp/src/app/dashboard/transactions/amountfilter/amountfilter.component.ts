/*
TESTED 7/24/2024
*/
import { Component, EventEmitter, Input, Output } from '@angular/core';

import { FormsModule } from '@angular/forms';
import { amountFilter } from '../../../Model/Custom/AmountFilter';
import { InputsModule } from '@progress/kendo-angular-inputs';

@Component({
    selector: 'transactions-amountfilter',
    imports: [FormsModule, InputsModule],
    templateUrl: './amountfilter.component.html',
    styleUrls: ['./amountfilter.component.scss']
})
export class AmountfilterComponent {
  private _amountFilter: amountFilter =
    {
      min: undefined,
      max:undefined
    }

  @Output() amountFilterEvent: EventEmitter<amountFilter> = new EventEmitter<amountFilter>;

  @Input() get amountFilter() {
    return this._amountFilter;
  }
  set amountFilter(value: amountFilter | undefined) {
    if (value) {
      this._amountFilter = value;
    }
  }
  get min() {
    return this._amountFilter?.min;
  }
  set min(value: number | null | undefined) {
    this._amountFilter.min = value;
  }

  get max() {
    return this._amountFilter?.max;
  }
  set max(value: number | null | undefined) {
    this._amountFilter.max = value;
  }

  clear = () => {
    this._amountFilter.min = undefined;
    this._amountFilter.max = undefined;
    this.amountFilterEvent.emit(this._amountFilter);
  }

  emitChange = () => {
    this.amountFilterEvent.emit(this._amountFilter);
  }

}
