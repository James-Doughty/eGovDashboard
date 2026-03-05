import { ChangeDetectorRef, Component, Input, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SortDescriptor } from '@progress/kendo-data-query';
import { EMPTY, map, Subject, switchMap, take, takeUntil, tap } from 'rxjs';
import { GridComponent, GridDataResult, GridModule } from '@progress/kendo-angular-grid';
import { GridMerchantTerminal_Model } from '../../../Model/Base/GridMerchantTerminal_Model';
import { FormsModule } from '@angular/forms';
import { MerchantComponent } from './merchant/merchant.component';
import { MatDialog } from '@angular/material/dialog';
import { TooltipTerminalComponent } from './tooltip-terminal/tooltip-terminal.component';
import { TooltipModule } from '@progress/kendo-angular-tooltip';
import { TerminalsComponent } from './terminals/terminals.component';
import { MerchantTerminalService } from '../../../service/MerchantTerminal.service';

@Component({
    selector: 'merchant-terminal',
    imports: [CommonModule, GridModule, FormsModule, MerchantComponent, TooltipModule,
        TooltipTerminalComponent, TerminalsComponent, MerchantTerminalService],
    templateUrl: './merchant-terminal.component.html',
    styleUrls: ['./merchant-terminal.component.scss']
})
export class MerchantTerminalComponent {
  @ViewChild("gridview") gridview: GridComponent | undefined;
  private _cancel$ = new Subject<void>(); //Cancel a previous query
  private _data_cached: Array<GridMerchantTerminal_Model> = []; // Cache the next set of data
  private _gridView: GridDataResult = { //Grid data
    data: [],
    total: 0
  };
  private _initalLoad: boolean = true; //If this is initial load of the page
  private _loading: boolean = false;
  private _page: number = 1; // Initial page number
  private _pageSize: number = 50; // Number of items to fetch per page
  private _merchant_Name: string | undefined = undefined; //Value to search by
  private _mid: string | undefined = undefined; //Value to search by
  private _shortName: string | undefined = undefined; //Value to search by
  private _state_Orginization: string | undefined = undefined; //Value to search by
  private _sort: SortDescriptor[] = [ //The current sort field and its direction
    {
      field: '',
      dir: undefined,
    },
  ];
  public isRefreshing: boolean = false;

  //The grid view
  get gridView(): GridDataResult {
    return this._gridView;
  }

  //Initial load
  get initalLoad(): boolean {
    return this._initalLoad;
  }

  //Initial load
  get loading(): boolean {
    return this._loading;
  }

  get merchant_Name(): string | undefined {
    return this._merchant_Name;
  }
  set merchant_Name(value: string | undefined) {
    this._merchant_Name = value;
    this.fetchData(null, true);
  }

  get mid(): string | undefined {
    return this._mid;
  }
  set mid(value: string | undefined) {
    this._mid = value;
    this.fetchData(null, true);
  }

  get shortName(): string | undefined {
    return this._shortName;
  }
  set shortName(value: string | undefined) {
    this._shortName = value;
    this.fetchData(null, true);
  }

  get state_Orginization(): string | undefined {
    return this._state_Orginization;
  }
  set state_Orginization(value: string | undefined) {
    this._state_Orginization = value;
    this.fetchData(null, true);
  }

  //The current sort field and its direction
  get sort(): SortDescriptor[] {
    return this._sort;
  }
  set sort(value: SortDescriptor[]) {
    this._sort = value;
  }

  //Get the record count
  get totalCount(): number {
    return this._gridView.data?.[0]?.totalCount ?? 0;
  };

  constructor(private dialog: MatDialog,
    private merchantTerminalService: MerchantTerminalService,
    private cdref: ChangeDetectorRef) {
  }

  ngOnInit() {
    this.fetchData(null, true);
  }

  //Clean up if a request is stil running
  ngOnDestroy(): void {
    this._cancel$.next();
    this._cancel$.complete();
  }

  //Cancel a web api request
  private cancelPreviousSearch(): void {
    this._cancel$.next();
  }

  //Fetch the results from the database
  private fetchResults = (id: number | null | undefined) => {
    this._loading = true;

    // Extract field and dir from _sort array
    const { field, dir } = this._sort.length > 0 ? this._sort[0] : { field: '', dir: undefined };

    // Call the web api
    return this.merchantTerminalService.search(
      {
        sort: field || null,
        page: this._page,
        page_Size: this._pageSize,
        merchant_Name: this._merchant_Name,
        mid: this._mid,
        short_Name: this._shortName,
        sort_Order: dir || null,
        state_Orginization: this._state_Orginization,
        id: id
      }
    ).pipe(
      takeUntil(this._cancel$), // Cancel the request when the `cancel$` subject emits
      map((response) => {
        this._loading = false;
        console.log('response', response);
        return {
          data: response,
          total: response.length > 0 ? response[0].totalCount : 0,
        } as GridDataResult;
      })
    );
  }

  //Cache the results of the next request
  private cacheResults = (): void => {
    console.log('load cache results')
    //See how many items are left
    const remainingItems = this.totalCount - this._gridView.data.length;

    if (remainingItems > 0) {
      //Change the page number
      this._page++;
      //Cache the next page set of data
      this.fetchResults(null)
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

  //Refresh the data based on a external change
  public fetchData = (id: number | null | undefined, reset: boolean): void => {
    // Cancel the previous search
    this.cancelPreviousSearch();

    // Reset the page number
    if (reset) {
      this._page = 1;
    }

    // Fetch the data and perform subsequent operations
    this.fetchResults(id)
      .pipe(
        switchMap((results) => {
          // Set the values
          if (id) {
            //Find the record based on the id
            var record = this._gridView.data.find((r) => r.id == id);
            //Update the record
            if (record) {
              record.id = results.data[0].id;
              record.mid = results.data[0].mid;
              record.merchant_Name = results.data[0].merchant_Name;
              record.short_Name = results.data[0].short_Name;
              record.state_Orginization = results.data[0].state_Orginization;
              record.rowNum = results.data[0].rowNum;
              record.totalCount = results.data[0].totalCount;
              record.other_Number = results.data[0].other_Number;
              record.terminals = results.data[0].terminals ? [...results.data[0].terminals] : [];
              console.log(this._gridView);
              this.cdref.detectChanges();
            }
          }
          else {
            this._gridView = results;
          }

          // Scroll the window to the top
          if (reset) {
            this.gridview?.scrollTo({ row: 0, column: 0 });
          }
          if (!id) {
            // Cache the next results
            this.cacheResults();
          }
          // No longer initial load
          this._initalLoad = false;

          // Return an empty observable to satisfy the type (void)
          return EMPTY;
        })
      )
      .subscribe();
  };

  //Display the next results
  public loadNextResults = (): void => {
    // See how many items are left
    const remainingItems = this.totalCount - this._gridView.data.length;
    console.log('load next results', this._data_cached.length, remainingItems);

    // Check if there are items cached
    if (this._data_cached.length > 0) {
      // Load the data from cache
      console.log('load from cache', this._page);
      // Add to the grid
      this._gridView.data = this._gridView.data.concat(this._data_cached);
      // Reset the cache
      this._data_cached = [];
      // Cache the next results
      this.cacheResults();
    } else if (remainingItems > 0) {
      // Load the data directly from the server
      console.log('load from server', this._page);
      // Get the next page
      this._page++;

      // Fetch the results and perform subsequent operations
      this.fetchResults(null)
        .pipe(
          switchMap((results) => {
            // Add to the grid
            this._gridView.data = this._gridView.data.concat(results.data);
            // Cache the next results
            this.cacheResults();

            // Return an empty observable to satisfy the type (void)
            return EMPTY;
          })
        )
        .subscribe();
    }
  };

  //Change the sort field/direction
  public sortChange(sort: SortDescriptor[]): void {
    this._sort = sort;
    this.fetchData(null, true);
  }

  public showAddMerchant() {
    // After receiving the response message, open the popup
    const dialogRef = this.dialog.open(MerchantComponent);

    dialogRef.componentInstance.processingEvent.subscribe((isProcessing) => {
      if (isProcessing) {
        this.isRefreshing = isProcessing;
      }
    });

    // Handle the close event of the popup
    dialogRef.afterClosed().subscribe((result: any) => {
      //Refresh page
      this.fetchData(null, true);
    });
  }

  public showEditMerchant(id: number) {
    // After receiving the response message, open the popup
    const dialogRef = this.dialog.open(MerchantComponent);

    dialogRef.componentInstance.loadData(id);

    dialogRef.componentInstance.processingEvent.subscribe((isProcessing) => {
      if (isProcessing) {
        this.isRefreshing = isProcessing;
        this.fetchData(id, false);
      }
    });
  }

  //Get the transaction based on the transaction id
  public merchant = (merchantId: string): GridMerchantTerminal_Model | null => {
    return this._gridView.data.find((d: GridMerchantTerminal_Model) => {
      return d.id?.toString() === merchantId;
    }) || null;
  };

  //Refresh the page
  public refresh() {
    this.fetchData(null, false);
  }

  //Refresh the record
  public refreshRecord(merchant_Id: number | null) {
    this.fetchData(merchant_Id, false);
  }
}
