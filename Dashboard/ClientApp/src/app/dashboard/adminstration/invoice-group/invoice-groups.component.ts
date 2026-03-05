import { ChangeDetectorRef, Component } from '@angular/core';
import { InvoiceGroups } from '../../../service/InvoiceGroups.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatInputModule } from '@angular/material/input';
import { Grid_Invoice_Group_Model } from '../../../Model/Base/Grid_Invoice_Group_Model';
import { GridModule } from '@progress/kendo-angular-grid';
import { MatDialog } from '@angular/material/dialog';
import { InvoiceGroupComponent } from './invoice-group/invoice-group.component';
import { Action_Result_Model } from '../../../Model/Base/Action_Result_Model';
import { Invoice_Group_Detail_Model } from '../../../Model/Base/Invoice_Group_Detail_Model';
import * as _ from 'lodash-es';


@Component({
    selector: 'invoice-groups',
    imports: [CommonModule, FormsModule, MatFormFieldModule, MatSelectModule, MatInputModule, InvoiceGroups,
        GridModule, InvoiceGroupComponent],
    templateUrl: './invoice-groups.component.html',
    styleUrl: './invoice-groups.component.scss'
})
export class InvoiceGroupsComponent {
  private _groupName: string | undefined = '';

  public get groupName() {
    return this._groupName;
  }
  public set groupName(value: string | undefined) {
    this._groupName = value;
    this.getGroups();
  }

  public loading: boolean = false;
  public invoice_groups: Grid_Invoice_Group_Model[] = [];

  constructor(private dialog: MatDialog,
    private invoiceGroups: InvoiceGroups) {
    
  }

  ngOnInit() {
    this.loading = true;
    this.getGroups();
  }

  private getGroups(invoice_Group_Id?: number) {
    this.invoiceGroups.getInvoiceGroups(this._groupName, invoice_Group_Id).subscribe((results) => {
      if (invoice_Group_Id) {
        var item = _.findIndex(this.invoice_groups, (e) => e.id == invoice_Group_Id);
        if (item > -1 && results.length > 0) {
          this.invoice_groups[item] = results[0];
        }
      }
      else {
        this.invoice_groups = results;
      }
      this.loading = false;
    });
  }

  public showEditInvoiceGroup(id: number) {
    // After receiving the response message, open the popup
    const dialogRef = this.dialog.open(InvoiceGroupComponent, { data: { id: id } });

    dialogRef.afterClosed().subscribe((results: Action_Result_Model) => {
      console.log('closed', results);
      if (results) {
        if (results.valid) {
          var _data = <Invoice_Group_Detail_Model>results.object;
          console.log('closed', _data);
          if (_data) {
            if (_data.id) {
              this.getGroups(_data.id);
            }
          }
        }
      }
    });
  }

  public showAddInvoiceGroup() {
    // After receiving the response message, open the popup
    const dialogRef = this.dialog.open(InvoiceGroupComponent);

    dialogRef.afterClosed().subscribe((results: Action_Result_Model) => {
      console.log('closed', results);
      if (results.valid) {
            this.getGroups();
      }
    });
  }
}
