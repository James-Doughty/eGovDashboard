import { ChangeDetectorRef, Component, EventEmitter, Input, Output } from '@angular/core';

import { FormsModule } from '@angular/forms';
import { Contact_Type_WebApi } from '../../WebApi/Base/Contact_Type_WebApi';
import { Contact_Type_Model } from '../../Model/Base/Contact_Type_Model';

@Component({
    selector: 'contact-type',
    imports: [FormsModule],
    providers: [Contact_Type_WebApi],
    templateUrl: './contact-type.component.html',
    styleUrls: ['./contact-type.component.scss']
})
export class ContactTypeComponent {
  public contact_Types: Array<Contact_Type_Model> = [];
  private _selectedContactTypeId: number | null | undefined = null;
  private _readonly: boolean = false;
  private _isLoading: boolean = false;

  @Output() typeEvent: EventEmitter<number | null | undefined> = new EventEmitter<number | null | undefined>();
  @Output() isLoadingChange: EventEmitter<boolean> = new EventEmitter<boolean>();

  @Input() get isLoading(): boolean {
    return this._isLoading;
  }
  set isLoading(value: boolean) {
    this._isLoading = value;
    this.isLoadingChange.emit(this._isLoading);
  }
  @Input() get type(): number | null | undefined {
    return this._selectedContactTypeId;
  };
  set type(value: number | null | undefined) {
    this._selectedContactTypeId = value;
    this.typeEvent.emit(this._selectedContactTypeId);
  };

  @Input() get readonly(): boolean {
    return this._readonly;
  };
  set readonly(value: boolean) {
    this._readonly = value;
  };

  constructor(private contactType_WebApi: Contact_Type_WebApi) {
  }

  ngOnInit() {
    this.isLoading = true;
    this.contactType_WebApi.List().subscribe((results) => {
      this.contact_Types = results;

      // Set the selectedContactTypeId if contact_type_id is provided
      if (this.type) {
        this._selectedContactTypeId = this.type;
      }
      this.isLoading = false;
      console.log('this.isLoading', this.isLoading);
    });
  }

  resolve = () => {
    if (this._selectedContactTypeId) {
      var type = this.contact_Types.find((c) => c.id == this._selectedContactTypeId);
      if (type) {
        return type.contact_Description
      }
    }
    return null;
  }

}
