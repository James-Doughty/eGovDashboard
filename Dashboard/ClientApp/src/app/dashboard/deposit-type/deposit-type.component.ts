import { Component, EventEmitter, Input, Output } from '@angular/core';

import { FormsModule } from '@angular/forms';

@Component({
    selector: 'deposit-type',
    imports: [FormsModule],
    templateUrl: './deposit-type.component.html',
    styleUrls: ['./deposit-type.component.scss']
})
export class DepositTypeComponent {
  private _deposit_type: boolean = false;

  @Output() typeEvent: EventEmitter<boolean> = new EventEmitter<boolean>();

  @Input()
  get type(): boolean | undefined | null {
    return this._deposit_type;
  };
  set type(value: boolean | undefined | null) {
    if (value) {
      this._deposit_type = value;
    }
  };

  get deposit_type_input(): string {
    return this._deposit_type.toString();
  };
  set deposit_type_input(value: string) {
    this._deposit_type = JSON.parse(value.toLowerCase());
    this.typeEvent.emit(this._deposit_type);
  };
}
