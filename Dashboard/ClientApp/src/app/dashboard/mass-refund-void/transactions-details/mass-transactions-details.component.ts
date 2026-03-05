import { Component, Input, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { GridTransaction_Model } from '../../../Model/Base/GridTransaction_Model';
import { GridTransaction_WebApi } from '../../../WebApi/Base/GridTransaction_WebApi';
import { GridComponent, GridDataResult, GridModule } from "@progress/kendo-angular-grid";
import { FirstCharacterPipe } from '../../../Pipe/FirstCharacterPipe';
import { TooltipModule } from '@progress/kendo-angular-tooltip';
import { SortDescriptor } from '@progress/kendo-data-query';
import { FormsModule } from '@angular/forms';
import { MenuModule, MenusModule } from '@progress/kendo-angular-menu';
import { ExportTransactionsService } from '../../../service/ExportTransactions.service';
import { Router, RouterModule } from '@angular/router';
import { TransactionGridService } from '../../../service/TransactionGrid.service';
import { TooltipOasisComponent } from '../../transactions/transactions-details/tooltip-oasis/tooltip-oasis.component';
import { TooltipPaymentComponent } from '../../transactions/transactions-details/tooltip-payment/tooltip-payment.component';
import { TooltipPaymentSplitComponent } from '../../transactions/transactions-details/tooltip-payment-split/tooltip-payment-split.component';
import { TooltipStatusComponent } from '../../transactions/transactions-details/tooltip-status-history/tooltip-status-history.component';
import { TooltipCustomerComponent } from '../../transactions/transactions-details/tooltip-customer/tooltip-customer.component';
import { Iotp_Transaction_StatusList_Model } from '../../../Model/Base/Iotp_Transaction_StatusList_Model';

@Component({
    selector: 'mass-transactions-details',
    imports: [CommonModule, GridModule, FirstCharacterPipe, TooltipModule, TooltipCustomerComponent,
        TooltipPaymentComponent, TooltipPaymentSplitComponent, TooltipStatusComponent,
        TooltipOasisComponent, FormsModule, MenusModule, MenuModule, ExportTransactionsService, RouterModule],
    providers: [GridTransaction_WebApi],
    templateUrl: './mass-transactions-details.component.html',
    styleUrls: ['./mass-transactions-details.component.scss']
})
export class MassTransactionsDetailsComponent {
  @ViewChild("gridview") gridview: GridComponent | undefined;

  private _initalLoad: boolean = false; //If this is initial load of the page
  private _loading: boolean = false;
  public _selectedItems = Array<GridTransaction_Model>();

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

  constructor(
    private transactionService: TransactionGridService,
    private router: Router) {
  }

  ngAfterViewInit() {
    if (this.transactionService.activerowindex) {
      if (this.gridview) {
        // Scroll the window to the record
        this.gridview.scrollTo({ row: this.transactionService.activerowindex - 1, column: 0 });
      }
      this.transactionService.activerowindex = null;
    }
  }

  //Clean up if a request is stil running
  ngOnDestroy(): void {
    this.transactionService.cancelPreviousSearch();
  }
  //Get the credit card or ach number
  public accountNumber = (value: GridTransaction_Model | null): string => {
    //Set the account number
    let accountNumber = '';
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
    return accountNumber.replace(/X+/g, '-');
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

  //Get the refund amount for a transaction
  public refundAmount = (value: GridTransaction_Model | null): number => {
    // Use optional chaining to check if value and iotp_Trans_Refund are defined
    const refunds = value?.iotp_Trans_Refund;

    // Use reduce with default initial value of 0 to calculate the refundAmount
    const refundAmount = refunds?.reduce((total, refund) => total + (refund.split_Amount || 0), 0) || 0;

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

  includedMassVoidRefund(data: GridTransaction_Model) {
    var selectedItems = this._selectedItems.filter(i => i.id == data.id);
    return selectedItems.length > 0;
  }

  onCheckboxMassVoidRefund(data: GridTransaction_Model): void {
    if (this.includedMassVoidRefund(data)) {
      this._selectedItems = this._selectedItems.filter(i => i.id !== data.id);
    }
    else {
      this._selectedItems.push(data);
    }
  }

  isVoidRefundable(item: GridTransaction_Model): boolean {
    if (item.iotp_Transaction) {
      if (item.iotp_Transaction?.status_Id) {
        if ((item.iotp_Transaction?.status_Id == Iotp_Transaction_StatusList_Model.AUTH) ||
          (item.iotp_Transaction?.status_Id == Iotp_Transaction_StatusList_Model.SETL) ||
          (item.iotp_Transaction?.status_Id == Iotp_Transaction_StatusList_Model.PASS)) {
          if (item.iotp_Transaction?.amount)
          {
            return (item.iotp_Transaction.amount - this.refundAmount(item) > 0)
          }
        }          
      }      
    }
    return false;    
  }
}
