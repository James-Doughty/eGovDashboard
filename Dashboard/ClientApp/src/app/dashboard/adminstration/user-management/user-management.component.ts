import { ChangeDetectorRef, Component, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { GridUser_WebApi } from '../../../WebApi/Base/GridUser_WebApi';
import { GridComponent, GridDataResult, GridModule, PageChangeEvent } from '@progress/kendo-angular-grid';
import { GridUser_Model } from '../../../Model/Base/GridUser_Model';
import { FormsModule } from '@angular/forms';
import { EMPTY, map, Subject, switchMap, take, takeUntil } from 'rxjs';
import { SortDescriptor } from '@progress/kendo-data-query';
import { MatDialog } from '@angular/material/dialog';
import { RoleListFilterComponent } from '../../role-list-filter/role-list-filter.component';
import { UserStatusListFilterComponent } from '../../user-status-list-filter/user-status-list-filter.component';
import { UserComponent } from '../user/user.component';
import { UserAccountService } from '../../../service/UserAccount.service';
import { PopupMessageComponent } from '../../../popup-message/popup-message.component';
import { MerchantsComponent } from '../../merchants/merchants.component';

@Component({
    selector: 'user-management',
    imports: [CommonModule, GridModule, FormsModule, RoleListFilterComponent, PopupMessageComponent,
      UserStatusListFilterComponent, UserComponent, UserAccountService, MerchantsComponent],
    providers: [GridUser_WebApi],
    templateUrl: 'user-management.component.html',
    styleUrls: ['user-management.component.scss']
})
export class UserManagementComponent {
  @ViewChild("gridview") gridview: GridComponent | undefined;

  private _initalLoad: boolean = true; //If this is initial load of the page
  private _cancel$ = new Subject<void>(); //Cancel a previous query
  private _data_cached: Array<GridUser_Model> = []; // Cache the next set of data
  private _gridView: GridDataResult = { data: [], total: 0 };
  private _page: number = 1; // Initial page number
  private _pageSize: number = 50; // Number of items to fetch per page
  private _first: string | undefined | null = undefined;
  private _last: string | undefined | null = undefined;
  private _email: string | undefined | null = undefined;
  private _roleId: number | undefined | null = undefined;
  private _statusId: number | undefined | null = undefined;
  private _merchantId: number | undefined | null = undefined;
  private _loading: boolean = false;
  private _sort: SortDescriptor[] = [ //The current sort field and its direction
    {
      field: '',
      dir: undefined,
    },
  ];
  public isRefreshing: boolean = false;
  public isMerchantLoaded: boolean = false;

  //Initial load
  get loading(): boolean {
    return this._loading;
  }

  //Initial load
  get initalLoad(): boolean {
    return this._initalLoad;
  }

  //The grid view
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

  get first(): string | undefined | null {
    return this._first;
  }
  set first(value: string | undefined | null) {
    this._first = value;
    this.fetchData(null, true);
  }

  get last(): string | undefined | null {
    return this._last;
  }
  set last(value: string | undefined | null) {
    this._last = value;
    this.fetchData(null, true);
  }

  get email(): string | undefined | null {
    return this._email;
  }
  set email(value: string | undefined | null) {
    this._email = value;
    this.fetchData(null, true);
  }

  get roleId(): number | undefined | null {
    return this._roleId;
  }
  set roleId(value: number | undefined | null) {
    this._roleId = value;
    this.fetchData(null, true);
  }
  get statusId(): number | undefined | null {
    return this._statusId;
  }
  set statusId(value: number | undefined | null) {    
    this._statusId = value;
    this.fetchData(null, true);
  }
  get merchantId(): number | undefined | null {
    return this._merchantId;
  }
  set merchantId(value: number | undefined | null) {
    this._merchantId = value;
    this.fetchData(null, true);
  }

  constructor(private dialog: MatDialog,
    private userService: GridUser_WebApi,
    private cdref: ChangeDetectorRef,
    private userAccountService: UserAccountService) {

  }

  ngOnInit() {
    this._initalLoad = true;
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

  //Get the record count
  get totalCount(): number {
    return this._gridView.data?.[0]?.totalRecords ?? 0;
  };

  //Change the sort field/direction
  public sortChange(sort: SortDescriptor[]): void {
    this._sort = sort;
    this.fetchData(null, true);
  }

  //Fetch the results from the database
  private fetchResults = (id: number | null | undefined) => {
    this._loading = true;

    // Extract field and dir from _sort array
    const { field, dir } = this._sort.length > 0 ? this._sort[0] : { field: '', dir: undefined };

    // Call the web api
    return this.userService.Search({
      pageNumber: this._page,
      pageSize: this._pageSize,
      sortColumn: field,
      sortDirection: dir,
      filterFirst: this._first,
      filterLast: this._last,
      filterEmail: this._email,
      filterRole: this._roleId,
      filterStatus: this._statusId,
      filterMerchant: this._merchantId,
      userId: id
    }

    ).pipe(
      takeUntil(this._cancel$), // Cancel the request when the `cancel$` subject emits
      map((response) => {
        this._loading = false;
        console.log('response', response);
        return {
          data: response,
          total: response.length > 0 ? response[0].totalRecords : 0,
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

    //Reset the cached data if not fetching a specific record
    if (id == null || typeof id === 'undefined') {
      this._data_cached = [];
    }

    // Fetch the data and perform subsequent operations
    this.fetchResults(id)
      .pipe(
        switchMap((results) => {
          // Set the values
          if (id) {
            var record = this._gridView.data.find((r) => r.id == id);
            if (record) {
              record.id = results.data[0].id;
              record.first = results.data[0].first;
              record.last = results.data[0].last;
              record.email = results.data[0].email;
              record.status = results.data[0].status;
              record.role = results.data[0].role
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

  public showAddUser() {
    // After receiving the response message, open the popup
    const dialogRef = this.dialog.open(UserComponent, { data: { id: null } });
    dialogRef.componentInstance.processingEvent.subscribe((isProcessing) => {
      if (isProcessing) {
        this.isRefreshing = isProcessing;
      }
    });

    dialogRef.componentInstance.init(null);

    // Handle the close event of the popup
    dialogRef.afterClosed().subscribe((result: any) => {
      //Refresh page
      if (result) {
        this.fetchData(result, true);
      }
    });
  }

  public showEditUser(id: number) {
    // After receiving the response message, open the popup
    const dialogRef = this.dialog.open(UserComponent, { data: { id: id } });

    // Handle the close event of the popup
    dialogRef.afterClosed().subscribe((result: any) => {
      //Refresh page
      if (result) {
        this.fetchData(result, true);
      }
    });
  }

  public refresh() {
  }

  public resetPassword(id: number) {
    this.userAccountService.resetAccount(id).subscribe((results) => {
      if (results.valid) {
        this.showMessage('Password Reset', 'The user has been sent a reset password email.');
      }
      else {
        this.showMessage('Password Reset Failed', 'Unable to reset password for user.');
      }
    });
  }

  // Method to show an error message in a popup
  private showMessage(title: string, message: string) {
    this.dialog.open(PopupMessageComponent, {
      data: {
        title: title,
        message: message
      }
    });
  }

}
