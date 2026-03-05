import { Component, EventEmitter, Input, Output } from '@angular/core';

import { Role_Model } from '../../Model/Base/Role_Model';
import { Role_WebApi } from '../../WebApi/Base/Role_WebApi';
import { FormsModule } from '@angular/forms';

@Component({
    selector: 'role-list-filter',
    imports: [FormsModule],
    providers: [Role_WebApi],
    templateUrl: './role-list-filter.component.html',
    styleUrls: ['./role-list-filter.component.scss']
})
export class RoleListFilterComponent {
  public roles: Array<Role_Model> = [];
  private _selectedRoleId: number | null | undefined = -1;

  @Output() idEvent: EventEmitter<number | null | undefined> = new EventEmitter<number | null | undefined>();
  @Input() id: number | null | undefined;

  get selectedRoleId(): number | null | undefined {
    return this._selectedRoleId;
  };
  set selectedRoleId(value: number | null | undefined) {
    if (value?.toString() === "-1") {
      value = null;
    }
    this._selectedRoleId = value;
    this.idEvent.emit(this._selectedRoleId);
  };

  constructor(private role_WebApi: Role_WebApi) {
  }

  ngOnInit() {
    this.role_WebApi.By_User_Id().subscribe((results) => {
      this.roles = results;

      // Set the selectedAccountTypeId if account_type_id is provided
      if (this.id) {
        this._selectedRoleId = this.id;
      }
    });
  }
}
