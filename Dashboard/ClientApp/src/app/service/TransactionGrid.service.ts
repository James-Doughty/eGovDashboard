import { ChangeDetectorRef, Injectable, ModuleWithProviders, NgModule } from '@angular/core';
import { GridDataResult } from '@progress/kendo-angular-grid';
import { SortDescriptor } from '@progress/kendo-data-query';
import { EMPTY, map, Observable, of, Subject, switchMap, take, takeUntil, tap } from 'rxjs';
import { GridTransaction_Model } from '../Model/Base/GridTransaction_Model';
import dateType from '../Model/Custom/DateType';
import { default_transactionDateFilter } from '../Model/Custom/TransactionDateFilters';
import { transactionFilter } from '../Model/Custom/TransactionFilter';
import { UserMerchant_Filter_Model } from '../Model/Custom/UserMerchant_Filter_Model';
import { GridTransaction_WebApi } from '../WebApi/Base/GridTransaction_WebApi';
import { ExportTransactionsService } from './ExportTransactions.service';
import { UserPayloadService } from './UserPayload.service';
import * as _ from 'lodash-es';
import { Preference_Column_Model } from '../Model/Base/Preference_Column_Model';
import { UserAccess_Payload_Model } from '../Model/Base/UserAccess_Payload_Model';
import { Action_Result_Model } from '../Model/Base/Action_Result_Model';

@Injectable({
  providedIn: 'root'
})
@NgModule({
  imports: [ExportTransactionsService],
  providers: [GridTransaction_WebApi]
})
export class TransactionGridService {
  // Subject to emit notifications when data is received
  public onDataReceivedSubject: Subject<GridTransaction_Model> = new Subject<GridTransaction_Model>();

  private _dateType = dateType;
  private _cancel$ = new Subject<void>(); //Cancel a previous query
  private _data_cached: Array<GridTransaction_Model> = []; // Cache the next set of data
  private _page: number = 1; // Initial page number
  private _pageSize: number = 50; // Number of items to fetch per page
  private _searchValue: string | undefined = undefined; //Value to search by
  private _load: boolean = true;
  private _activerowindex: number | undefined | null = undefined; // Initial page number
  private _sort: SortDescriptor[] = [ //The current sort field and its direction
    {
      field: '',
      dir: undefined,
    },
  ];
  private _gridView: GridDataResult = { //Grid data
    data: [],
    total: 0
  };
  private _transactionFilter: transactionFilter = {
    activeFilters: default_transactionDateFilter,
    userMerchant_Filter: [],
    location_filter: '',
    amount_Filter: undefined,
    status_Filter: []
  };

  constructor(private gridTransactions_WebApi: GridTransaction_WebApi,
    private exportTransactionsService: ExportTransactionsService,
    private userPayloadService: UserPayloadService) {
    console.trace('transactions service constructor');
    this.mapUserMerchant();
  }

  public gridColumns(url: string, gridName: string): Array<Preference_Column_Model> | null | undefined {
    var nB = _.find(this.userPayloadService.userPayloadData?.navigationBar, { url: url });
    if (nB != null) {
      
      var preferences = _.find(nB.preferences, { control: gridName });
      return preferences?.columns;
    }
    return null;
  }

  public save_Preferences(url: string, gridName: string): Observable<Action_Result_Model> | null {
    if (this.userPayloadService.userPayloadData != null) {
      var nB = _.find(this.userPayloadService.userPayloadData?.navigationBar, { url: url });
      console.log('save_Preferences', nB);
      if (nB != null) {
        return this.userPayloadService.save(nB);
      }      
    }
    return null;   
  };

  private mapUserMerchant() {
    console.log('mapUserMerchant', this.userPayloadService);
    if (!this.userPayloadService.fetched) {
      console.log('mapped getuser');
      this.userPayloadService.get_User().subscribe((user) => {
        console.log('mapped mapUserMerchant', user);
        user.merchant_Terminal_Access?.forEach((um) => {
          var merchantModel: UserMerchant_Filter_Model = {
            id: um.id,
            include: false,
            merchant_Name: um.merchant_Name,
            mid: um.mid,
            short_Name: um.short_Name,
            showTerminals: false,
            terminals: []
          }
          um.terminals?.forEach((ut) => {
            merchantModel.terminals?.push({
              id: ut.id,
              include: false,
              terminal_Name: ut.terminal_Name,
              tid: ut.tid
            });
          });
          console.log('mapped terminals', merchantModel);

          this._transactionFilter.userMerchant_Filter?.push(merchantModel);
        });
        console.log('this._transactionFilter.userMerchant_Filter', this._transactionFilter.userMerchant_Filter, this.userPayloadService.userPayloadData);
      });
    }
  }


  public get activerowindex(): number | undefined | null {
    return this._activerowindex;
  }
  public set activerowindex(value: number | undefined | null) {
    this._activerowindex = value;
  }

  //The grid view
  public get load(): boolean {
    return this._load;
  }
  public set load(value: boolean) {
    this._load = value;
  }

  public get isCached() {
    return localStorage.getItem('transaction') !== null;
  }

  get gridView(): GridDataResult {
    return this._gridView;
  }


  //The current sort field and its direction
  get sort(): SortDescriptor[] {
    return this._sort;
  }
  set sort(value: SortDescriptor[]) {
    this._sort = value;
  }

  //A text search
  get searchValue(): string | undefined {
    return this._searchValue;
  }
  set searchValue(value: string | undefined) {
    this._searchValue = value;
  }

  public get transactionFilter(): transactionFilter {
    return this._transactionFilter;
  }

  public get startDate() {
    //Default the dates
    var startDate: Date = new Date();
    //See if this is floating
    if (this._transactionFilter.activeFilters.dateType == this._dateType.floating) {
      startDate = this._transactionFilter.activeFilters.activeFiltersFloating.startDate;
    }
    //See if this is specific
    else if (this._transactionFilter.activeFilters.dateType == this._dateType.specific) {
      startDate = this._transactionFilter.activeFilters.activeFiltersSpecific.startDate;
    }
    return startDate;
  }

  public get endDate() {
    //Default the dates
    var endDate: Date = new Date();
    //See if this is floating
    if (this._transactionFilter.activeFilters.dateType == this._dateType.floating) {
      endDate = this._transactionFilter.activeFilters.activeFiltersFloating.endDate;
    }
    //See if this is specific
    else if (this._transactionFilter.activeFilters.dateType == this._dateType.specific) {
      endDate = this._transactionFilter.activeFilters.activeFiltersSpecific.endDate;
    }
    //Set the end date
    return endDate;
  }

  public get merchant() {
    //Array of merchant and terminal id's
    const _merchantFilter: number[] = [];
    //Go through each merchant
    if (this._transactionFilter.userMerchant_Filter) {
      for (const u of this._transactionFilter.userMerchant_Filter) {
        //See if it is included
        if (u.include && u.id !== null) {
          //See if there are terminals selected
          const hasTerminals = u.terminals?.filter((t) => t.include && t.id !== null);
          //If no terminal then all terminals for the merchant is included
          if ((!hasTerminals || hasTerminals.length === 0) && u.id) {
            _merchantFilter.push(u.id);
          }
        }
      }
    }
    //Set the filter
    return _merchantFilter.join(",");
  }

  public get terminal() {
    //Array of merchant and terminal id's
    const _terminalFilter: number[] = [];
    //Go through each merchant
    if (this._transactionFilter.userMerchant_Filter) {
      for (const u of this._transactionFilter.userMerchant_Filter) {
        //See if it is included
        if (u.include && u.id !== null) {
          //See if there are terminals selected
          const hasTerminals = u.terminals?.filter((t) => t.include && t.id !== null);
          //If no terminal then all terminals for the merchant is included
          if (!hasTerminals || hasTerminals.length === 0) {
          } else {
            //Add the terminals selected
            _terminalFilter.push(...hasTerminals.map((t) => t.id!));
          }
        }
      }
    }
    //Set the filter
    return _terminalFilter.join(",");
  }

  public get amount() {
    //Set the amount filter
    return this._transactionFilter.amount_Filter;
  }

  public get status() {
    //Get the statuses that are included
    const filteredStatus = this._transactionFilter.status_Filter.filter(u => u.include && u.id !== null);
    //Get the id's of the filter statused
    const statusFilter = filteredStatus.map(u => u.id);
    //Set thew filter
    return statusFilter.join(",");
  }

  //Cancel a web api request
  public cancelPreviousSearch(): void {
    this._cancel$.next();
    this._cancel$.complete();
  }

  //Get the record count
  get totalCount(): number {
    var maxRecord = _.maxBy(this._gridView.data, (i) => i.totalCount);
    return maxRecord ? maxRecord.totalCount : 0;
  };

  //Get the total amount of records
  get totalAmount(): number {
    var maxAmount = _.maxBy(this._gridView.data, (i) => i.totalAmount);
    return maxAmount ? maxAmount.totalAmount : 0;
  };

  get hasFilter() {
    // Extract field and dir from _sort array
    const { field, dir } = this._sort.length > 0 ? this._sort[0] : { field: '', dir: undefined };

    // Create the sort string
    const sort = field.length > 0 && dir !== undefined ? `${field}-${dir}` : undefined;
    return sort || this.merchant || this.terminal || this.searchValue
      || this.amount?.min || this.amount?.max || this.status;
  }

  public cacheServiceClear() {
    localStorage.removeItem('transaction');
  }

  public cacheServiceSave() {
    localStorage.setItem('transaction', JSON.stringify({
      data_cached: this._data_cached,
      page: this._page,
      pageSize: this._pageSize,
      searchValue: this._searchValue,
      activerowindex: this._activerowindex,
      sort: this._sort,
      gridView: this._gridView,
      transactionFilter: this._transactionFilter,
    }));
    console.log('caching', this._transactionFilter);
    this.cacheServiceLoad();
  }

  public cacheServiceLoad() {
    var data = localStorage.getItem('transaction');
    if (data != null) {
      var obj = JSON.parse(data);
      if (obj != null) {
        this._data_cached = obj.data_cached;
        this._page = obj.page;
        this._pageSize = obj.pageSize;
        this._searchValue = obj.searchValue;
        this._activerowindex = obj.activerowindex;
        this._sort = obj.sort;
        this._gridView = obj.gridView;
        this._transactionFilter = obj.transactionFilter;
        console.log('cached', this._gridView);
        this.load = false;

        this._transactionFilter.activeFilters.activeFiltersFloating.startDate = new Date(Date.parse(this._transactionFilter.activeFilters.activeFiltersFloating.startDate.toString()));
        this._transactionFilter.activeFilters.activeFiltersFloating.endDate = new Date(Date.parse(this._transactionFilter.activeFilters.activeFiltersFloating.endDate.toString()));

        this._transactionFilter.activeFilters.activeFiltersSpecific.startDate = new Date(Date.parse(this._transactionFilter.activeFilters.activeFiltersSpecific.startDate.toString()));
        this._transactionFilter.activeFilters.activeFiltersSpecific.endDate = new Date(Date.parse(this._transactionFilter.activeFilters.activeFiltersSpecific.endDate.toString()));
      }
    }
  }


  //Fetch the results from the database
  private fetchResults = () => {
    // Extract field and dir from _sort array
    const { field, dir } = this._sort.length > 0 ? this._sort[0] : { field: '', dir: undefined };

    // Create the sort string
    const sort = field.length > 0 && dir !== undefined ? `${field}-${dir}` : undefined;

    // Call the web api
    return this.gridTransactions_WebApi.Search(
      {
        capture_Date_Start: this.startDate || null,
        capture_Date_End: this.endDate || null,
        sort: sort || null,
        page: this._page,
        page_Size: this._pageSize,
        merchant_Filter: this.merchant || null,
        terminal_Filter: this.terminal || null,
        data_Filter: this.searchValue || null,
        from_Amount: this.amount?.min || null,
        to_Amount: this.amount?.max || null,
        iotp_Transaction_Status_Id: this.status || null,
        id: null
      }
    ).pipe(
      takeUntil(this._cancel$), // Cancel the request when the `cancel$` subject emits
      map((response) => {
        return {
          data: response,
          total: response.length > 0 ? response[0].totalCount : 0,
        } as GridDataResult;
      })
    );
  }


  //Fetch the results from the database
  private refresh_Record = (id: number | undefined) => {
    // Call the web api
    return this.gridTransactions_WebApi.Search(
      {
        capture_Date_Start: null,
        capture_Date_End: null,
        sort: null,
        page: null,
        page_Size: null,
        merchant_Filter: null,
        terminal_Filter: null,
        data_Filter: null,
        from_Amount: null,
        to_Amount: null,
        iotp_Transaction_Status_Id: null,
        id: id
      }
    ).pipe(
      takeUntil(this._cancel$), // Cancel the request when the `cancel$` subject emits
      map((response) => {
        return {
          data: response,
          total: response.length > 0 ? response[0].totalCount : 0,
        } as GridDataResult;
      })
    );
  }


  //Cache the results of the next request
  private cacheResults = (): void => {
    //See how many items are left
    const remainingItems = this.totalCount - this._gridView.data.length;

    if (remainingItems > 0) {
      //Change the page number
      this._page++;
      //Cache the next page set of data
      this.fetchResults()
        .pipe(
          take(1),
          map((results) => results.data)
        )
        .subscribe((cachedData) => {
          //Set the cached data
          this._data_cached = cachedData;
        });
    }
  };

  //Export the data to a csv
  public exportCSV = () => {
    //Cancel any previous search
    this.cancelPreviousSearch();

    //Extract field and dir from _sort array
    const { field, dir } = this._sort.length > 0 ? this._sort[0] : { field: '', dir: undefined };

    //Create the sort string
    const sort = field.length > 0 && dir !== undefined ? `${field}-${dir}` : undefined;

    //Search the database with no page number or page size
    return this.gridTransactions_WebApi
      .Search(
        {
          capture_Date_Start: this.startDate || null,
          capture_Date_End: this.endDate || null,
          sort: sort || null,
          page: null,
          page_Size: null,
          merchant_Filter: this.merchant || null,
          terminal_Filter: this.terminal || null,
          data_Filter: this.searchValue || null,
          from_Amount: this.amount?.min || null,
          to_Amount: this.amount?.max || null,
          iotp_Transaction_Status_Id: this.status || null,
          id: null
        }
      )
      .pipe(
        takeUntil(this._cancel$), // Cancel the request when the `cancel$` subject emits
        tap((response) => {
          console.log('response', response);
          //Generate the export
          this.exportTransactionsService.exportToCSV(response);
        })
      );
  };

  //Export the data to a excel
  public exportExcel = () => {
    //Cancel any previous search
    this.cancelPreviousSearch();

    //Extract field and dir from _sort array
    const { field, dir } = this._sort.length > 0 ? this._sort[0] : { field: '', dir: undefined };

    //Create the sort string
    const sort = field.length > 0 && dir !== undefined ? `${field}-${dir}` : undefined;

    //Search the database with no page number or page size
    return this.gridTransactions_WebApi
      .Search(
        {
          capture_Date_Start: this.startDate || null,
          capture_Date_End: this.endDate || null,
          sort: sort || null,
          page: null,
          page_Size: null,
          merchant_Filter: this.merchant || null,
          terminal_Filter: this.terminal || null,
          data_Filter: this.searchValue || null,
          from_Amount: this.amount?.min || null,
          to_Amount: this.amount?.max || null,
          iotp_Transaction_Status_Id: this.status || null,
          id: null
        }
      )
      .pipe(
        takeUntil(this._cancel$), // Cancel the request when the `cancel$` subject emits
        tap((response) => {
          console.log('response', response);
          //Generate the export
          this.exportTransactionsService.exportToExcel(response);
        })
      );
  };

  public refreshRecord(id: number | undefined) {
    // Cancel the previous search
    this.cancelPreviousSearch();

    // Fetch the data and perform subsequent operations
    return this.refresh_Record(id).pipe(
      tap((results) => {
        console.log('results', results, id, this._gridView.data);

        var gridItem: GridTransaction_Model = this._gridView.data.find((d: GridTransaction_Model) => {
          return d.id == id;
        });
        console.log('results1', results, id, this._gridView.data);

        var returnitem: GridTransaction_Model = results.data.find((d: GridTransaction_Model) => {
          return d.id == id;
        });
        console.log('results2', results, id, this._gridView.data);

        if (gridItem && returnitem) {
          gridItem.comment = returnitem.comment;
          gridItem.iotp_Customer = returnitem.iotp_Customer;
          gridItem.iotp_Transaction = returnitem.iotp_Transaction;
          gridItem.iotp_Transaction_Detail_Ach = returnitem.iotp_Transaction_Detail_Ach;
          gridItem.iotp_Transaction_Detail_Card = returnitem.iotp_Transaction_Detail_Card;
          gridItem.iotp_Trans_History = returnitem.iotp_Trans_History;
          gridItem.iotp_Trans_Refund = returnitem.iotp_Trans_Refund;
          gridItem.iotp_Trans_Void = returnitem.iotp_Trans_Void;
          gridItem.merchant_Terminal_Split = returnitem.merchant_Terminal_Split;
          gridItem.oasis = returnitem.oasis;
        }

        console.log('results', gridItem, returnitem, this._gridView.data);
        this.cacheServiceSave();
      }),
      map(() => {
        // Emit a signal (void) to indicate completion
      })
    );
  }

  //Refresh the data based on a external change
  public fetchData = (): Observable<void> => {
    // Cancel the previous search
    this.cancelPreviousSearch();

    // Reset the page number
    this._page = 1;

    // Fetch the data and perform subsequent operations
    return this.fetchResults().pipe(
      tap((results) => {
        console.log('results', results);
        // Set the values
        this._gridView = results;
        // Cache the next results
        this.cacheResults();
      }),
      map(() => {
        // Emit a signal (void) to indicate completion
      })
    );
  };

  public remainingItems() {
    // See how many items are left
    return this.totalCount - this._gridView.data.length;
  }

  // Display the next results
  public loadNextResults = (): Observable<void> => {
    console.log('remaining', this.remainingItems());
    // Check if there are items cached
    if (this._data_cached.length > 0) {
      // Load the data from cache
      console.log('load from cache', this._page);
      // Add to the grid
      this._gridView.data = this._gridView.data.concat(this._data_cached);
      console.log('concat cached');
      // Reset the cache
      this._data_cached = [];
      // Cache the next results
      this.cacheResults();

      // Return an observable that emits a signal (void) to indicate completion
      return of(undefined);
    } else if (this.remainingItems() > 0) {
      // Load the data directly from the server
      console.log('load from server', this._page);
      // Get the next page
      this._page++;

      // Fetch the data and perform subsequent operations
      return this.fetchResults().pipe(
        tap((results) => {
          console.log('results', results);
          // Set the values
          this._gridView.data = this._gridView.data.concat(results.data);
          // Cache the next results
          this.cacheResults();
        }),
        map(() => {
          // Emit a signal (void) to indicate completion
        })
      );
    }

    // If there's nothing to load, return an empty observable
    return of(undefined);
  };

  public reset = () => {
    this._data_cached = [];
    this._page = 1; // Initial page number
    this._searchValue = undefined; //Value to search by
    this._sort = [ //The current sort field and its direction
      {
        field: '',
        dir: undefined,
      },
    ];
    this._gridView = { //Grid data
      data: [],
      total: 0
    };
    this._transactionFilter = {
      activeFilters: default_transactionDateFilter,
      userMerchant_Filter: [],
      location_filter: '',
      amount_Filter: undefined,
      status_Filter: []
    };
  }

}
