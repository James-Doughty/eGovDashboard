import { Component, EventEmitter, Input, Output } from '@angular/core';

import { FormsModule } from '@angular/forms';
import { User_Status_Model } from '../../Model/Base/User_Status_Model';
import { User_Status_WebApi } from '../../WebApi/Base/User_Status_WebApi';

@Component({
    selector: 'user-status-list-filter',
    imports: [FormsModule],
    providers: [User_Status_WebApi],
    templateUrl: './user-status-list-filter.component.html',
    styleUrls: ['./user-status-list-filter.component.scss']
})
export class UserStatusListFilterComponent {
  public user_statuses: Array<User_Status_Model> = [];
  private _selectedUser_StatusId: number | null | undefined = -1;

  @Output() idEvent: EventEmitter<number | null | undefined> = new EventEmitter<number | null | undefined>();
  @Input() id: number | null | undefined;

  get selectedUser_StatusId(): number | null | undefined {
    return this._selectedUser_StatusId;
  };
  set selectedUser_StatusId(value: number | null | undefined) {
    if (value?.toString() === "-1") {
      value = null;
    }
    this._selectedUser_StatusId = value;
    this.idEvent.emit(this._selectedUser_StatusId);
  };

  constructor(private user_status_WebApi: User_Status_WebApi) {
  }

  ngOnInit() {
    this.user_status_WebApi.List().subscribe((results) => {
      this.user_statuses = results;

      // Set the selectedAccountTypeId if account_type_id is provided
      if (this.id) {
        this._selectedUser_StatusId = this.id;
      }
    });
  }
}
