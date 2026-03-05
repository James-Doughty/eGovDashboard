import { Component, EventEmitter, Input, Output } from '@angular/core';

import { User_Status_Model } from '../../Model/Base/User_Status_Model';
import { User_Status_WebApi } from '../../WebApi/Base/User_Status_WebApi';
import { FormsModule } from '@angular/forms';

@Component({
    selector: 'user-status',
    imports: [FormsModule],
    providers: [User_Status_WebApi],
    templateUrl: './user-status.component.html',
    styleUrls: ['./user-status.component.scss']
})
export class UserStatusComponent {
  public user_statuses: Array<User_Status_Model> = [];
  private _selectedUser_StatusId: number | null | undefined = -1;
  private _isLoading: boolean = false;

  @Output() idEvent: EventEmitter<number | null | undefined> = new EventEmitter<number | null | undefined>();
  @Output() isLoadingChange: EventEmitter<boolean> = new EventEmitter<boolean>();

  @Input() get isLoading(): boolean {
    return this._isLoading;
  }
  set isLoading(value: boolean) {
    this._isLoading = value;
    this.isLoadingChange.emit(this._isLoading);
  }
  @Input() get id(): number | null | undefined {
    return this._selectedUser_StatusId;
  };
  set id(value: number | null | undefined) {
    if (value?.toString() === "-1") {
      value = null;
    }
    this._selectedUser_StatusId = value;
    this.idEvent.emit(this._selectedUser_StatusId);
  };

  constructor(private user_status_WebApi: User_Status_WebApi) {
  }

  ngOnInit() {
    this.isLoading = true;
    this.user_status_WebApi.List().subscribe((results) => {
      this.user_statuses = results;
      this.isLoading = false;
    });
  }
}
