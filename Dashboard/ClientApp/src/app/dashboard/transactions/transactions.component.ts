import { Component, Input, ViewChild } from '@angular/core';
import { MenuComponent, MenuModule, MenusModule } from '@progress/kendo-angular-menu';
import { FormsModule } from '@angular/forms';
import { DatefilterComponent } from './datefilter/datefilter.component';
import { TransactionsDetailsComponent } from './transactions-details/transactions-details.component';
import { LocationfilterComponent } from './locationfilter/locationfilter.component';
import { UserMerchant_Filter_Model } from '../../Model/Custom/UserMerchant_Filter_Model';
import { AmountfilterComponent } from './amountfilter/amountfilter.component';
import { amountFilter } from '../../Model/Custom/AmountFilter';
import { StatusfilterComponent } from './statusfilter/statusfilter.component';
import { transactionDateFilters } from '../../Model/Custom/TransactionDateFilters';
import { TransactionGridService } from '../../service/TransactionGrid.service';
import * as _ from 'lodash-es';

@Component({
    selector: 'transactions',
    imports: [FormsModule, MenusModule, MenuModule, DatefilterComponent, TransactionsDetailsComponent,
        LocationfilterComponent, AmountfilterComponent, StatusfilterComponent],
    templateUrl: './transactions.component.html',
    styleUrls: ['./transactions.component.scss']
})
export class TransactionsComponent {
  @ViewChild('transactionDetails', { static: true }) transactionDetailsComponent!: TransactionsDetailsComponent;
  @ViewChild('dateFilter', { static: true }) datefilterComponent!: DatefilterComponent;
  @ViewChild('transactions_Menu', { static: true }) transactions_Menu!: MenuComponent;

  dataChange: boolean = false;

  constructor(private transactionService: TransactionGridService) {    
  }

  ngAfterContentInit() {
    this.loadFilters();
  }

  private loadFilters() {
    console.log('load', this.transactionService.load, this.transactionDetailsComponent);
    if (this.transactionDetailsComponent) {
      //Fetch the new data      
      if (this.transactionService.load && !this.transactionService.isCached) {
        this.transactionDetailsComponent.fetchData();
      }
      else {
        this.transactionDetailsComponent.display();
      }
    }
  }

  public get activeFilters() {
    return _.cloneDeep(this.transactionService.transactionFilter.activeFilters);
  }

  //Change the date filter
  public activeFiltersChange = (value: transactionDateFilters) => {
    var currentFilter = this.transactionService.transactionFilter.activeFilters.dateType;
    this.dataChange = !this.areFiltersEqual(this.transactionService.transactionFilter.activeFilters, value);
    if (this.dataChange) {
      this.transactionService.transactionFilter.activeFilters = value;
    }
    if (value.dateType === 'floating' && this.transactions_Menu && this.transactionDetailsComponent && currentFilter == value.dateType) {
        this.transactions_Menu.toggle(false, '0');
        this.fetchDataIfChanged();
    }
  }

  get location_filter() {
    return _.clone(this.transactionService.transactionFilter.location_filter);
  }
  set location_filter(value: string) {
    this.dataChange = !this.areFiltersEqual(this.transactionService.transactionFilter.location_filter, value);
    this.transactionService.transactionFilter.location_filter = value;
  }

  get userMerchant_Filter() {
    return this.transactionService.transactionFilter.userMerchant_Filter;
  }
  set userMerchant_Filter(value: UserMerchant_Filter_Model[] | null | undefined) {
    //See if there is a merchant filter
    if (value !== undefined) {
      //Set the value of the filter
      this.transactionService.transactionFilter.userMerchant_Filter = value;

      if (this.transactionDetailsComponent) {
        //Fetch the new data
        this.transactionDetailsComponent.fetchData();
      }
    }
  }

  get amount_Filter() {
    return this.transactionService.transactionFilter.amount_Filter;
  }
  set amount_Filter(value: amountFilter | undefined) {
    //Set the amount filter
    this.transactionService.transactionFilter.amount_Filter = value;

    if (this.transactionDetailsComponent) {
      //Fetch the new data
      this.transactionDetailsComponent.fetchData();
    }
  }

  get status_Filter() {
    return this.transactionService.transactionFilter.status_Filter;
  }
  set status_Filter(value: any | undefined) {
    console.log('value', value)
    //See if there is a status filter
    if (value !== undefined) {
      //Set the status filter
      this.transactionService.transactionFilter.status_Filter = value;

      if (this.transactionDetailsComponent) {
        //Fetch the new data
        this.transactionDetailsComponent.fetchData();
      }
    }
  }

  public closeMenu($event: any) {
    console.log('closemenu');
    this.dataChange = false;
    if ($event.item?.data && $event.item?.data === 'dateSelection' && this.transactionDetailsComponent) {
      this.transactionDetailsComponent.fetchData();
    }
  }

  private fetchDataIfChanged() {
    if (this.transactionDetailsComponent && this.dataChange) {
      this.dataChange = false;
      this.transactionDetailsComponent.fetchData();
    }
  }

  private areFiltersEqual(oldFilters: any, newFilters: any): boolean {
    // Compare each property within activeFilters for equality
    return JSON.stringify(oldFilters) === JSON.stringify(newFilters);
  }

}
