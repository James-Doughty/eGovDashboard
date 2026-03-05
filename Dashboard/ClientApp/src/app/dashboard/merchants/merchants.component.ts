import { Component, EventEmitter, Input, Output } from '@angular/core';

import { Merchant_Model } from '../../Model/Base/Merchant_Model';
import { FormsModule } from '@angular/forms';
import { Merchant_WebApi } from '../../WebApi/Base/Merchant_WebApi';

@Component({
    selector: 'merchants',
    imports: [FormsModule],
    providers: [Merchant_WebApi],
    templateUrl: './merchants.component.html',
    styleUrls: ['./merchants.component.scss']
})
export class MerchantsComponent {
  public merchants: Array<Merchant_Model> = [];
  private _selectedMerchantId: number | null | undefined = null;
  private _required: boolean = true;

  @Output() merchantidEvent: EventEmitter<number | null | undefined> = new EventEmitter<number | null | undefined>();
  @Input() merchantid: number | null | undefined;
  @Output() loadedEvent = new EventEmitter();

  @Input() get required(): boolean {
    return this._required;
  };
  set required(value: boolean) {
    this._required = value;
  };

  get selectedMerchantId(): number | null | undefined {
    return this._selectedMerchantId;
  };
  set selectedMerchantId(value: number | null | undefined) {
    if (value !== null && typeof value !== 'undefined' && value.toString() !== 'undefined'
      && value.toString() !== 'null') {
      this._selectedMerchantId = value;
    }
    else {
      this._selectedMerchantId = undefined;
    }
    this.merchantidEvent.emit(this._selectedMerchantId);
  };

  constructor(private merchant_WebApi: Merchant_WebApi) {
  }

  ngOnInit() {
    this.merchant_WebApi.By_User_Id().subscribe(
      {
        next: (results) => {
          this.merchants = results;

          // Sort merchants by merchant_Name
          this.merchants.sort((a, b) => {
            if (a.merchant_Name && b.merchant_Name) {
              return a.merchant_Name.localeCompare(b.merchant_Name);
            } else if (a.merchant_Name) {
              return -1; // Place items with null/undefined names at the end
            } else if (b.merchant_Name) {
              return 1; // Place items with null/undefined names at the end
            } else {
              return 0; // Both names are null/undefined, maintain their original order
            }
          });
          this.loadedEvent.emit(true);

          // Set the selectedMerchantId if account_type_id is provided
          if (this.merchantid) {
            this._selectedMerchantId = this.merchantid;
          }
        },
        error: (value: any) => {
          this.loadedEvent.emit(true);
        }
      });
  }
}
