import { Component, Input } from '@angular/core';
import { Control_Page_Access_Model } from '../../../../Model/Base/Control_Page_Access_Model';
import { Control_Page_Access_Control_Model } from '../../../../Model/Base/Control_Page_Access_Control_Model';

import { FormsModule } from '@angular/forms';
import { Report_Page_Access_Control_Model } from '../../../../Model/Base/Report_Page_Access_Control_Model';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { CommonModule } from '@angular/common';

@Component({
    selector: 'security-page-access',
    imports: [CommonModule, FormsModule, MatCheckboxModule],
    templateUrl: './security-page-access.component.html',
    styleUrls: ['./security-page-access.component.scss']
})
export class SecurityPageAccessComponent {
  @Input() role_id: number | null | undefined;
  @Input() page: Control_Page_Access_Model[] = [];
  @Input() page_id: number | null | undefined;

  constructor() { }

  public pages(): Control_Page_Access_Model[] {
    const uniquePagesMap = new Map<number, Control_Page_Access_Model>();

    if (this.page_id == null) {
      this.page.forEach((item) => {
        if (item.id && item.friendly_Name && !item.parent_Id) {
          uniquePagesMap.set(item.id, item);
        }
      });
    }
    else {
      this.page.forEach((item) => {
        if (item.id && item.friendly_Name && item.parent_Id == this.page_id) {
          uniquePagesMap.set(item.id, item);
        }
      });
      //console.log('child pages', this.page, this.page_id, uniquePagesMap);
    }

    return Array.from(uniquePagesMap.values());
  }

  public hasPageAccess(page_Access_Id: number | null | undefined): boolean {
    const item = this.page.find((item) => item.id === page_Access_Id);
    return !!item && !!item.access && item.access;
  }

  public changePageAccess(page_Access_Id: number | null | undefined) {
    console.log('changeAccess');
    this.page.forEach((item) => {
      console.log('item', item);
      if (item.id == page_Access_Id) {
        item.access = !item.access;
      }
    }
    );
  }

  public controls(page_Access_Id: number | null | undefined): Control_Page_Access_Control_Model[] {
    const controls: Control_Page_Access_Control_Model[] = [];
    
    this.page.forEach((item) => {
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

  public childPages(): Control_Page_Access_Model[] {
    const uniquePagesMap = new Map<number, Control_Page_Access_Model>();

    if (this.page_id) {
      this.page.forEach((item) => {
        if (item.id && item.friendly_Name && item.parent_Id == this.page_id) {
          uniquePagesMap.set(item.id, item);
        }
      });
    }
    //console.log('child pages', this.page_id, uniquePagesMap.values());
    return Array.from(uniquePagesMap.values());
  }

  public reports(page_Access_Id: number | null | undefined): Report_Page_Access_Control_Model[] {
    const reports: Report_Page_Access_Control_Model[] = [];

    this.page.forEach((item) => {
      if (item.id == page_Access_Id) {
        console.log('report', item.report);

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
    console.log('changeAccess');
    var reports = this.reports(page_Access_Id);
    const item = reports.find((item) => item.id === report_Id);
    console.log('item', item);
    if (item) {
      item.access = !item.access;
    }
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
}
