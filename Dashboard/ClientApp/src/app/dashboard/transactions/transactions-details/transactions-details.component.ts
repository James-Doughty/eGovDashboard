/*
TESTED 7/25/2024
*/
import { ChangeDetectorRef, Component, Input, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { GridTransaction_Model } from '../../../Model/Base/GridTransaction_Model';
import { ColumnComponent, GridComponent, GridDataResult, GridModule } from "@progress/kendo-angular-grid";
import { FirstCharacterPipe } from '../../../Pipe/FirstCharacterPipe';
import { TooltipModule } from '@progress/kendo-angular-tooltip';
import { TooltipCustomerComponent } from './tooltip-customer/tooltip-customer.component';
import { TooltipPaymentComponent } from './tooltip-payment/tooltip-payment.component';
import { TooltipPaymentSplitComponent } from './tooltip-payment-split/tooltip-payment-split.component';
import { TooltipStatusComponent } from './tooltip-status-history/tooltip-status-history.component';
import { SortDescriptor } from '@progress/kendo-data-query';
import { TooltipOasisComponent } from './tooltip-oasis/tooltip-oasis.component';
import { FormsModule } from '@angular/forms';
import { MenuModule, MenusModule } from '@progress/kendo-angular-menu';
import { ExportTransactionsService } from '../../../service/ExportTransactions.service';
import { Router, RouterModule } from '@angular/router';
import { TransactionGridService } from '../../../service/TransactionGrid.service';
import { Transaction_Queue_SignalrService } from '../../../service/Transaction_Queue_Signalr.service';
import * as _ from 'lodash-es';
import { PopupModule } from '@progress/kendo-angular-popup';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { KENDO_SORTABLE } from '@progress/kendo-angular-sortable';
import { Preference_Column_Model } from '../../../Model/Base/Preference_Column_Model';

import {
  DragEndEvent,
} from "@progress/kendo-angular-sortable";

@Component({
  selector: 'transactions-details',
  imports: [CommonModule, GridModule, FirstCharacterPipe, TooltipModule, TooltipCustomerComponent,
    TooltipPaymentComponent, TooltipPaymentSplitComponent, TooltipStatusComponent, KENDO_SORTABLE,
    TooltipOasisComponent, FormsModule, MenusModule, ExportTransactionsService, MatCheckboxModule,
    PopupModule, MenuModule, RouterModule, TransactionGridService, Transaction_Queue_SignalrService],
  providers: [],
  templateUrl: './transactions-details.component.html',
  styleUrls: ['./transactions-details.component.scss']
})
export class TransactionsDetailsComponent {
  @ViewChild("gridview") gridview: GridComponent | undefined;

  private _initalLoad: boolean = false; //If this is initial load of the page
  private _loading: boolean = false;
  public _showCustomization: boolean = false;
  public sortedColumns: Preference_Column_Model[] = [];

  //The grid view
  get gridView(): GridDataResult {
    return this.transactionService.gridView;
  }

  //Initial load
  get initalLoad(): boolean {
    return this._initalLoad;
  }

  //Initial load
  get loading(): boolean {
    return this._loading;
  }

  //A text search
  get searchValue(): string | undefined {
    return this.transactionService.searchValue;
  }
  set searchValue(value: string | undefined) {
    this.transactionService.searchValue = value;
  }

  //The current sort field and its direction
  get sort(): SortDescriptor[] {
    return this.transactionService.sort;
  }
  set sort(value: SortDescriptor[]) {
    this.transactionService.sort = value;
  }

  //Get the record count
  get totalCount(): number {
    return this.transactionService.totalCount;
  };

  //Get the total amount of records
  get totalAmount(): number {
    return this.transactionService.totalAmount;
  };

  get gridColumns() {
    if (this.gridview) {
      if (this.sortedColumns.length == 0) {
        console.log('gridColumns');
        var columns = this.transactionService.gridColumns(this.router.url, this.gridview.wrapper.nativeElement.id);
        this.sortedColumns = _.sortBy(columns, (o: Preference_Column_Model) => (o.order));
      }
      return this.sortedColumns;
    }
    else {
      return [];
    }
  }

  constructor(
    private transactionService: TransactionGridService,
    private router: Router,
    private cdRef: ChangeDetectorRef,
    private transaction_Queue_SignalrService: Transaction_Queue_SignalrService) {
  }

  ngOnInit() {
    this.transactionService.cacheServiceLoad();
  }

  ngAfterViewInit() {
    this.startMonitor();
    if (this.transactionService.activerowindex) {
      if (this.gridview) {
        // Scroll the window to the record
        this.gridview.scrollTo({ row: this.transactionService.activerowindex - 1, column: 0 });
      }
      this.transactionService.activerowindex = null;
    }
    this.changeGridViewColumnVisibilityOrder();
  }

  changeGridViewColumnVisibilityOrder() {
    if (this.gridview) {
      const preferences = _.sortBy(this.gridColumns, (c: Preference_Column_Model) => c.order);

      preferences.forEach((pref, idx) => {        
        const gridCol = this.gridview?.columns.find((item) => (<ColumnComponent>item).field === pref.field);
        if (gridCol) {
          // Set visibility
          gridCol.hidden = pref.display === false;

          // Reorder column
          if (pref.order != null) {
            this.gridview?.reorderColumn(gridCol, idx);
          }
        } else {
          console.log('reorderColumn failed', pref);
        }
      });

      this.sortColumns();
      this.cdRef.detectChanges();
    }
  }
  //changeGridViewColumnVisibilityOrder() {
  //  if (this.gridview) {
  //    var preferences = this.gridColumns;
  //    this.gridview?.columns.forEach((item) => {
  //      var column = _.find(preferences, { field: (<ColumnComponent>item).field })
  //      if (column) {
  //        if (column.display != null && column.display != undefined) {
  //          item.hidden = !column.display;
  //        }
  //        if (column.order != null) {
  //          console.log('reorderColumn', item, column.order);
  //          this.gridview?.reorderColumn(item, column.order);
  //        }
  //      }
  //      else {
  //        console.log('reorderColumn failed', item);
  //      }
  //    });
  //    this.sortColumns();
  //    this.cdRef.detectChanges();
  //  }
  //}

  changeColumnVisibility(gridColumn: Preference_Column_Model) {
    console.log('changeColumnVisibility', gridColumn);
    gridColumn.display = !gridColumn.display;
    this.changeGridViewColumnVisibilityOrder();
  }

  //Clean up if a request is stil running
  ngOnDestroy(): void {
    this.stopMonitor();
    this.transactionService.cancelPreviousSearch();
  }

  //Get the credit card or ach number
  public accountNumber = (value: GridTransaction_Model | null): string => {
    //Set the account number
    let accountNumber = '';
    value?.iotp_Customer?.zip
    //See if there is a value and either iotp_Transaction_Detail_Card or iotp_Transaction_Detail_Ach is available
    if (value && (value.iotp_Transaction_Detail_Card || value.iotp_Transaction_Detail_Ach)) {
      //Get the card number if available, else get the ach account number or participant ID
      accountNumber = value.iotp_Transaction_Detail_Card
        ? value.iotp_Transaction_Detail_Card[0]?.number || ''
        : value.iotp_Transaction_Detail_Ach
          ? value.iotp_Transaction_Detail_Ach[0]?.account || value.iotp_Transaction_Detail_Ach[0]?.participant_Id || ''
          : '';
    }
    //replace the X's with and -
    if (accountNumber.startsWith('X', 0)) {
      return accountNumber.replace(/X+/g, '').trim();
    }
    else {
      return accountNumber.replace(/X+/g, '-').trim();
    }
  };

  //Export the data to a csv
  public exportCSV = (): void => {
    this.transactionService.exportCSV().subscribe(() => { });
  };

  //Export the data to a excel
  public exportExcel = (): void => {
    this.transactionService.exportExcel().subscribe(() => { });
  };

  //Refresh the data based on a external change
  public fetchData = (): void => {
    this._loading = true;

    this.transactionService.fetchData().subscribe(() => {
      this._loading = false;
      console.log('fetchData');
      // No longer initial load
      this._initalLoad = false;
      // Scroll the window to the top
      this.gridview?.scrollTo({ row: 0, column: 0 });
    });
  };

  public display() {
    this._loading = false;
    // No longer initial load
    this._initalLoad = false;
  }


  //Display the next results
  public loadNextResults = (): void => {
    this._loading = true;
    this.transactionService.loadNextResults().subscribe(() => {
      console.log('loaded loadNextResults');
      this._loading = false;
    });
  };

  //Get the Oasis deposit
  public oasis_deposit = (value: GridTransaction_Model | null) => {
    return value?.oasis?.find((item) => item.iotptrans_Id === value.iotp_Transaction?.iotptrans_Id) || null;
  };

  //Get the refund amount for a transaction
  public refundAmount = (value: GridTransaction_Model | null): number => {
    // Use optional chaining to check if value and iotp_Trans_Refund are defined
    const refunds = value?.iotp_Trans_Refund;

    // Use reduce with default initial value of 0 to calculate the refundAmount
    const refundAmount = refunds?.reduce((total, refund) => total + (refund.split_Amount || 0), 0) || 0;

    return refundAmount;
  };


  //Get the refund amount for a transaction
  public voidAmount = (value: GridTransaction_Model | null): number => {
    // Use optional chaining to check if value and iotp_Trans_Refund are defined
    const voids = value?.iotp_Trans_Void;

    // Use reduce with default initial value of 0 to calculate the refundAmount
    const refundAmount = voids?.reduce((total, refund) => total + (refund.split_Amount || 0), 0) || 0;

    return refundAmount;
  };

  //Change the sort field/direction
  public sortChange(sort: SortDescriptor[]): void {
    this.transactionService.sort = sort;
    this.fetchData();
  }

  //Get the transaction based on the transaction id
  public transaction = (transactionId: string): GridTransaction_Model | null => {
    return this.transactionService.gridView.data.find((d: GridTransaction_Model) => {
      return d.iotp_Transaction?.id?.toString() === transactionId;
    }) || null;
  };

  public navigateToTransaction(id: number) {
    this.transactionService.activerowindex = this.gridview?.activeRow.index;
    this.transactionService.cacheServiceSave();
    // Use the Router service to navigate to the "transaction" page
    this.router.navigate(['/transaction', btoa(id.toString())]);
  }

  public stopMonitor() {
    this.transaction_Queue_SignalrService.stopConnection();
  }

  public startMonitor() {
    this.transaction_Queue_SignalrService.startConnection().then(() => {
      console.log('transactionNotification start server');
      this.transaction_Queue_SignalrService.startSignalR().subscribe((results) => {
        if (results && results.valid) {
          console.log('transactionNotification started');
          this.transaction_Queue_SignalrService.transactionNotification().subscribe((result) => {
            this.syncNotification(result);
          });
        }
      });
    });
  }

  public syncNotification(record: GridTransaction_Model) {
    var current = _.find(this.transactionService.gridView.data, (records: GridTransaction_Model) => records.iotp_Transaction?.iotptrans_Id === record.iotp_Transaction?.iotptrans_Id);
    if (current) {
      console.log('handleNotification current record exists');
      current = record;
    }
    else {
      var endDate = _.clone(this.transactionService.endDate);
      var capture_Date = _.clone(record.iotp_Transaction?.capture_Date);

      endDate.setHours(0, 0, 0, 0);
      if (capture_Date) {
        capture_Date.setHours(0, 0, 0, 0);
      }
      console.log('syncNotification', endDate.toDateString(), capture_Date?.toDateString());

      if (endDate.toDateString() === capture_Date?.toDateString()
        && !this.transactionService.hasFilter) {
        this.transactionService.gridView.data.unshift(record);
        _.forEach(this.transactionService.gridView.data, (records: GridTransaction_Model) => {
          console.log('handleNotification', records, record);
          if (records.id !== record.id) {
            if (records.totalCount && record.totalCount) {
              records.totalCount = records.totalCount + record.totalCount;
            }
            if (records.totalAmount && record.totalAmount) {
              records.totalAmount = records.totalAmount + record.totalAmount;
            }
          }
        });
      }
    }
    this.cdRef.detectChanges();
  }

  public onDragEnd(e: DragEndEvent): void {
    if (e.oldIndex === e.index) return;

    // Find the column being moved
    const movingCol = this.gridColumns[e.oldIndex];

    const oldOrder = movingCol.order;
    const newOrder = this.gridColumns[e.index].order;

    console.log('onDragEnd', e);

    if (oldOrder != null && newOrder != null) {
      if (newOrder > oldOrder) {
        // Moving down: shift everything between oldOrder+1 .. newOrder down by 1
        this.gridColumns.forEach(c => {
          if (c.order != null) {
            if (c.order > oldOrder && c.order <= newOrder) {
              c.order -= 1;
            }
          }
        });
      } else {
        // Moving up: shift everything between newOrder .. oldOrder-1 up by 1
        this.gridColumns.forEach(c => {
          if (c.order != null) {
            if (c.order >= newOrder && c.order < oldOrder) {
              c.order += 1;
            }
          }
        });
      }
    }
    // Finally set the moved column's order
    movingCol.order = newOrder;
    this.changeGridViewColumnVisibilityOrder();
  }

  saveCustomization() {
    if (this.gridview) {
      this.transactionService.save_Preferences(this.router.url, this.gridview.wrapper.nativeElement.id)?.subscribe(() => {
        this.changeGridViewColumnVisibilityOrder();
      });
    }
  }

  sortColumns() {
    if (this.gridview) {
        var columns = this.transactionService.gridColumns(this.router.url, this.gridview.wrapper.nativeElement.id);
      this.sortedColumns = _.sortBy(columns, (o: Preference_Column_Model) => (o.order));
      console.log('sortColumns', this.sortedColumns);
    }
  }
}
