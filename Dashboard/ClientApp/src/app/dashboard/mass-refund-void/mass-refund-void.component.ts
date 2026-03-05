import { Component, Input, ViewChild } from '@angular/core';

import { FormsModule } from '@angular/forms';
import { MenuModule, MenusModule } from '@progress/kendo-angular-menu';
import { DatefilterComponent } from '../transactions/datefilter/datefilter.component';
import { MassTransactionsDetailsComponent } from './transactions-details/mass-transactions-details.component';
import { LocationfilterComponent } from '../transactions/locationfilter/locationfilter.component';
import { AmountfilterComponent } from '../transactions/amountfilter/amountfilter.component';
import { TransactionGridService } from '../../service/TransactionGrid.service';
import { TransactionsDetailsComponent } from '../transactions/transactions-details/transactions-details.component';
import { transactionDateFilters } from '../../Model/Custom/TransactionDateFilters';
import { UserMerchant_Filter_Model } from '../../Model/Custom/UserMerchant_Filter_Model';
import { amountFilter } from '../../Model/Custom/AmountFilter';
import { UserAccess_Payload_Model } from '../../Model/Base/UserAccess_Payload_Model';

@Component({
    selector: 'mass-refund-void',
    imports: [FormsModule, MenusModule, MenuModule, DatefilterComponent, MassTransactionsDetailsComponent, LocationfilterComponent, AmountfilterComponent],
    templateUrl: './mass-refund-void.component.html',
    styleUrls: ['./mass-refund-void.component.scss']
})
export class MassRefundVoidComponent {
  @ViewChild('transactionDetails', { static: true }) transactionDetailsComponent: TransactionsDetailsComponent | undefined;
  @ViewChild('dateFilter', { static: true }) datefilterComponent: DatefilterComponent | undefined;

  // Properties
  @Input() user_payload: UserAccess_Payload_Model | undefined;

  constructor(private transactionService: TransactionGridService) {    
  }

  ngOnInit() {
    console.log('hello from init');
    this.loadFilters();
  }

  private loadFilters() {
    if (this.transactionDetailsComponent) {
      //Fetch the new data
      console.log('this.transactionService.load', this.transactionService.load);
      if (this.transactionService.load) {
        this.transactionDetailsComponent.fetchData();
      }
      else {
        this.transactionDetailsComponent.display();
      }
    }
  }

  public get activeFilters() {
    return this.transactionService.transactionFilter.activeFilters;
  }

  //Change the date filter
  public activeFiltersChange = (activeFilters: transactionDateFilters) => {
    this.transactionService.transactionFilter.activeFilters = activeFilters;
    if (this.transactionDetailsComponent) {
      this.transactionDetailsComponent.fetchData();
    }
  }

  get location_filter() {
    return this.transactionService.transactionFilter.location_filter;
  }
  set location_filter(value: string) {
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
}
