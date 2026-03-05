import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Account_Type_Model } from '../../Model/Base/Account_Type_Model';
import { AccountTypeService } from '../../service/AccountType.service';

@Component({
    selector: 'account-type',
    imports: [FormsModule],
    templateUrl: './account-type.component.html',
    styleUrls: ['./account-type.component.scss']
})
export class AccountTypeComponent implements OnInit {
  public account_Types: Account_Type_Model[] = [];
  private _type: number | null | undefined = null;
  private _required: boolean = true;
  public isLoading: boolean = false;

  @Output() typeChange: EventEmitter<number | null | undefined> = new EventEmitter<number | null | undefined>();
  @Output() loadedEvent = new EventEmitter();

  // Getter for the type
  @Input() get type(): number | null | undefined {
    return this._type;
  }

  // Setter for the type
  set type(value: number | null | undefined) {
    if (value !== null && typeof value !== 'undefined' && value.toString() !== 'undefined'
      && value.toString() !== 'null') {
      this._type = value;
    }
    else {
      this._type = undefined;
    }
    
    // Emit changes
    this.typeChange.emit(this._type);
  }

  // Getter for the type
  @Input() get required(): boolean {
    return this._required;
  }

  // Setter for the type
  set required(value: boolean) {
    this._required = value;
  }

  constructor(private accountTypeService: AccountTypeService) { }

  // Get the account types
  ngOnInit() {
    this.fetchAccountTypes();
  }

  // Fetch account types
  private fetchAccountTypes = (): void => {
    this.isLoading = true;
    this.accountTypeService.accountTypes(true).subscribe(
      {
        next: (results) => {
          this.account_Types = results;
          this.isLoading = false;
          this.loadedEvent.emit(true);
        },
        error: (error) => {
          console.error('Error fetching account types:', error);
          this.isLoading = false;
          this.loadedEvent.emit(true);
        }
      }
    );
  }
}
