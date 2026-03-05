import { ChangeDetectorRef, Component, EventEmitter, Input, Output } from '@angular/core';

import { Role_Model } from '../../Model/Base/Role_Model';
import { Role_WebApi } from '../../WebApi/Base/Role_WebApi';
import { FormsModule } from '@angular/forms';

@Component({
    selector: 'role',
    imports: [FormsModule],
    providers: [Role_WebApi],
    templateUrl: './role.component.html',
    styleUrls: ['./role.component.scss']
})
export class RoleComponent {
  public roles: Array<Role_Model> = [];
  private _selectedRoleId: number | null | undefined;
  private _readonly: boolean = false;
  private _isLoading: boolean = false;

  @Output() idChange: EventEmitter<number | null | undefined> = new EventEmitter<number | null | undefined>();
  @Output() roleChange: EventEmitter<Role_Model | null | undefined> = new EventEmitter<Role_Model | null | undefined>();
  @Output() isLoadingChange: EventEmitter<boolean> = new EventEmitter<boolean>();

  @Input() get isLoading(): boolean {
    return this._isLoading;
  }
  set isLoading(value: boolean) {
    this._isLoading = value;
    this.isLoadingChange.emit(this._isLoading);
  }
  @Input() get id(): number | null | undefined {
    return this._selectedRoleId;
  };
  set id(value: number | null | undefined) {
    this._selectedRoleId = value;
    this.idChange.emit(this._selectedRoleId);
    this.roleChange.emit(this.roles.find((r) => r.id == this._selectedRoleId));
  };

  @Input() get readonly(): boolean {
    return this._readonly;
  };
  set readonly(value: boolean) {
    this._readonly = value;
  };

  constructor(private role_WebApi: Role_WebApi) {
  }

  ngOnInit() {
    this.isLoading = true;
    this.role_WebApi.By_User_Id().subscribe((results) => {
      this.roles = results;

      // Set the selectedAccountTypeId if account_type_id is provided
      if (this.id) {
        this._selectedRoleId = this.id;
      }
      this.isLoading = false;
    });
  }


  resolve = () => {
    if (this._selectedRoleId) {
      var type = this.roles.find((r) => r.id == this._selectedRoleId);
      if (type) {
        return type.role
      }
    }
    return null;
  }

}
