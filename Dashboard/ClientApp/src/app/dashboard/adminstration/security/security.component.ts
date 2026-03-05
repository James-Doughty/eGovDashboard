import { Component } from '@angular/core';

import { FormsModule } from '@angular/forms';
import { RoleComponent } from '../../role/role.component';
import { Control_Page_Access_WebApi } from '../../../WebApi/Base/Control_Page_Access_WebApi';
import { Control_Page_Access_Model } from '../../../Model/Base/Control_Page_Access_Model';
import { Control_Page_Access_Control_Model } from '../../../Model/Base/Control_Page_Access_Control_Model';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { Report_Page_Access_Control_Model } from '../../../Model/Base/Report_Page_Access_Control_Model';
import { SecurityPageAccessComponent } from './security-page-access/security-page-access.component';
import { Role_Control_Page_Access_Model } from '../../../Model/Base/Role_Control_Page_Access_Model';
import { Role_Model } from '../../../Model/Base/Role_Model';

@Component({
    selector: 'security',
  imports: [FormsModule, RoleComponent,
    MatCheckboxModule, Control_Page_Access_WebApi, SecurityPageAccessComponent],
    templateUrl: './security.component.html',
    styleUrls: ['./security.component.scss']
})
export class SecurityComponent {
  private _role_id: number | null | undefined;
  public processing: boolean = false;
  public isAdding: boolean = false;
  public isEditing: boolean = false;
  private _role: string | null | undefined; 
  private _external_Account: boolean | null | undefined; 

  public get role_id() {
    return this._role_id;
  }
  public set role_id(value: number | null | undefined) {
    if (this._role_id !== value) {
      this._role_id = value;      
      this.loadControlPageAccess(value);
    }
  }

  public get role() {
    return this._role;
  }
  public set role(value: string | null | undefined) {
    this._role = value;
  }

  public get external_Account() {
    return this._external_Account;
  }
  public set external_Account(value: boolean | null | undefined) {
    this._external_Account = value;
    this.role_Control_Page_Access_Model?.control_page_access
  }

  public get control_Page_Access_Model(): Array<Control_Page_Access_Model> {
    if (this.role_Control_Page_Access_Model)
    {
      if (!this.role_Control_Page_Access_Model?.control_page_access) {
        this.role_Control_Page_Access_Model.control_page_access = [];
      }
      return this.role_Control_Page_Access_Model.control_page_access;
    }
    return [];
  }
  public set control_Page_Access_Model(value: Array<Control_Page_Access_Model>) {
    if (this.role_Control_Page_Access_Model)
    {
      this.role_Control_Page_Access_Model.control_page_access = value;
    }
  }

  public role_Control_Page_Access_Model: Role_Control_Page_Access_Model | null | undefined;

//  public control_Page_Access_Model: Array<Control_Page_Access_Model> = [];
//  public report_Page_Access_Model: Array<Report_Page_Access_Control_Model> = [];

  constructor(private control_Page_Access_WebApi: Control_Page_Access_WebApi) {

  }

  ngOnInit() {
    this.loadControlPageAccess(undefined);
  }

  loadControlPageAccess(role_id: number | null | undefined) {
    if (role_id == null) {
      role_id = undefined;
    }
    this.control_Page_Access_WebApi.By_Role_Id(role_id).subscribe((result) => {
      this.role_Control_Page_Access_Model = result;
    });
  }

  public pages(): Control_Page_Access_Model[] {
    const uniquePagesMap = new Map<number, Control_Page_Access_Model>();

    this.role_Control_Page_Access_Model?.control_page_access?.forEach((item) => {
      if (item.id && item.friendly_Name && !item.parent_Id) {
        uniquePagesMap.set(item.id, item);
      }
    });

    return Array.from(uniquePagesMap.values());
  }

  public childPages(page_id: number | null | undefined ): Control_Page_Access_Model[] {
    const uniquePagesMap = new Map<number, Control_Page_Access_Model>();

    if (page_id) {
      this.role_Control_Page_Access_Model?.control_page_access?.forEach((item) => {
        if (item.id && item.friendly_Name && item.parent_Id == page_id) {
          uniquePagesMap.set(item.id, item);
        }
      });
    }
    return Array.from(uniquePagesMap.values());
  }

  public reports(page_Access_Id: number | null | undefined): Report_Page_Access_Control_Model[] {
    const reports: Report_Page_Access_Control_Model[] = [];

    this.role_Control_Page_Access_Model?.control_page_access?.forEach((item) => {
      if (item.id == page_Access_Id) {
        //console.log('report', item.report);

        // Filter and sort reports with friendly_Description
        const filteredReports = (item.report || []).filter((citem) => citem.friendly_Description !== undefined && citem.friendly_Description !== null);

        // Sort the filtered reports by friendly_Description
        const sortedReports = filteredReports.sort((a, b) => {
          // Assuming friendly_Description is a string property
          const friendlyA = a.friendly_Description || '';
          const friendlyB = b.friendly_Description || '';
          return friendlyA.localeCompare(friendlyB);
        });

        reports.push(...sortedReports);
      }
    });

    return reports;
  }



  public hasReportAccess(page_Access_Id: number | null | undefined, report_Id: number | null | undefined): boolean {
    var reports = this.reports(page_Access_Id);
    const item = reports.find((item) => item.id === report_Id);
    return !!item && !!item.access && item.access;
  }

  public changeReportAccess(page_Access_Id: number | null | undefined, report_Id: number | null | undefined) {
    //console.log('changeAccess');
    var reports = this.reports(page_Access_Id);
    const item = reports.find((item) => item.id === report_Id);
    //console.log('item', item);
    if (item) {
      item.access = !item.access;
    }
  }

  public controls(page_Access_Id: number | null | undefined): Control_Page_Access_Control_Model[] {
    const controls: Control_Page_Access_Control_Model[] = [];

    this.role_Control_Page_Access_Model?.control_page_access?.forEach((item) => {
      if (item.id == page_Access_Id) {
        item.control?.forEach((citem) => {
          if (citem.friendly_Description) {
            controls.push(citem);
          }
        })
      }
    });

    return controls;
  }

  public hasControlAccess(page_Access_Id: number | null | undefined, control_Id: number | null | undefined): boolean {
    var controls = this.controls(page_Access_Id);
    const item = controls.find((item) => item.id === control_Id);
    return !!item && !!item.access && item.access;
  }

  public changeControlAccess(page_Access_Id: number | null | undefined, control_Id: number | null | undefined) {
    console.log('changeAccess');
    var controls = this.controls(page_Access_Id);
    const item = controls.find((item) => item.id === control_Id);
    console.log('item', item);
    if (item) {
      item.access = !item.access;
    }
  }

  public hasPageAccess(page_Access_Id: number | null | undefined): boolean {
    const item = this.role_Control_Page_Access_Model?.control_page_access?.find((item) => item.id === page_Access_Id);
    return !!item && !!item.access && item.access;
  }

  public changePageAccess(page_Access_Id: number | null | undefined) {
    console.log('changeAccess');
    this.role_Control_Page_Access_Model?.control_page_access?.forEach((item) => {
      console.log('item', item);
      if (item.id == page_Access_Id) {
        item.access = !item.access;
      }
    }
    );
  }

  public onSaveClick() {
    if (this.role_Control_Page_Access_Model) {
      this.control_Page_Access_WebApi.Save(this.role_Control_Page_Access_Model).subscribe((result) => {
        if (result.valid) {
          this.role_Control_Page_Access_Model = result.object;
        }
      });
    }
  }

  public showAddRole() {
    this.role = '';
    this.external_Account = false;
    this.isAdding = true;
    this.isEditing = false;
    this.loadControlPageAccess(undefined);
  }

  public roleChange(role: Role_Model | undefined | null) {
    if (role?.id) {
      this.isEditing = true;
      this.isAdding = false;
      this.role = role?.role;
      this.external_Account = role?.external_Account;
    }
  }

  public onCancelClick() {
    this.role = '';
    this.external_Account = false;
    this.isAdding = false;
    this.isEditing = false;
    this.role_id = null;
  }
}
