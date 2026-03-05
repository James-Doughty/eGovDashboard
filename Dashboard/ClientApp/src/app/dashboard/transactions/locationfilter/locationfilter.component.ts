import { Component, EventEmitter, Input, Output } from '@angular/core';

import { UserMerchant_Filter_Model } from '../../../Model/Custom/UserMerchant_Filter_Model';
import { UserTerminal_Filter_Model } from '../../../Model/Custom/UserTerminal_Filter_Model';
import { FormsModule } from '@angular/forms';
import { UserPayloadService } from '../../../service/UserPayload.service';

@Component({
    selector: 'transactions-locationfilter',
    imports: [FormsModule],
    templateUrl: './locationfilter.component.html',
    styleUrls: ['./locationfilter.component.scss']
})
export class LocationfilterComponent {
  private _userMerchant_Filter: UserMerchant_Filter_Model[] | null | undefined = [];
  private _filter: string = "";

  @Output() userMerchant_FilterEvent: EventEmitter<UserMerchant_Filter_Model[] | null | undefined> = new EventEmitter<UserMerchant_Filter_Model[] | null | undefined>();
  @Output() filterEvent: EventEmitter<string> = new EventEmitter<string>();

  @Input()
  get userMerchant_Filter() {
    return this._userMerchant_Filter;
  }
  set userMerchant_Filter(value: UserMerchant_Filter_Model[] | null | undefined) {
    if (value) {
      this._userMerchant_Filter = value;
    }
  }

  get merchants() {
    if (this._filter) {
      return this._userMerchant_Filter?.filter(f =>
        this.doesMerchantMatchFilter(f, this._filter.toLowerCase())
      );
    } else {
      return this._userMerchant_Filter;
    }
  }

  private doesMerchantMatchFilter(merchant: UserMerchant_Filter_Model, filter: string): boolean {
    if (merchant.merchant_Name?.toLowerCase().includes(filter)) {
      return true;
    }

    if (merchant.terminals) {
      for (const terminal of merchant.terminals) {
        if (terminal.terminal_Name?.toLowerCase().includes(filter)) {
          return true;
        }
      }
    }

    return false;
  }

  @Input() get filter() {
    return this._filter;
  }
  set filter(value: string | undefined) {
    if (value != undefined) {
      this._filter = value;
      this.filterEvent.emit(value);
    }
  }

  ngOnInit() {
    console.log('reset', this._userMerchant_Filter);
    this._userMerchant_Filter?.forEach((m) => {
      if (m.showTerminals) {
        const count = m.terminals?.reduce((acc, t) => acc + (t.include ? 1 : 0), 0);
        m.showTerminals = (count? count: 0) > 0 || m.include;
      }
    });
  }

  onMerchantSelect = (event: any, merchant: UserMerchant_Filter_Model): void => {
    merchant.showTerminals = event.target.checked;
    merchant.include = event.target.checked;

    if (!merchant.include) {
      merchant.terminals?.forEach((t) => t.include = false);
    }

    this.userMerchant_FilterEvent.emit(this._userMerchant_Filter);
  }

  onTerminalSelect = (event: any, merchant: UserMerchant_Filter_Model, terminal: UserTerminal_Filter_Model): void => {
    terminal.include = event.target.checked;

    if (terminal.include) {
      merchant.include = true;
    }

    this.userMerchant_FilterEvent.emit(this._userMerchant_Filter);
  }

  onMerchantExpand = (merchant: UserMerchant_Filter_Model): void => {
    merchant.showTerminals = !merchant.showTerminals;
  }

  clear = () => {
    this.filter = "";
    this._userMerchant_Filter?.forEach((m) => {
      m.include = false;
      m.showTerminals = false;
      m.terminals?.forEach(t => {
        t.include = false;
      });
    });
    this.userMerchant_FilterEvent.emit(this._userMerchant_Filter);
  }
}
