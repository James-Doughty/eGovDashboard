import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, Inject, ViewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialog, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { Invoice_Group_Detail } from '../../../../service/Invoice_Group_Detail.service';
import { Invoice_Group_Detail_Model } from '../../../../Model/Base/Invoice_Group_Detail_Model';
import { MatButtonModule } from '@angular/material/button';
import { MerchantTerminalService } from '../../../../service/MerchantTerminal.service';
import { GridMerchantTerminal_Model } from '../../../../Model/Base/GridMerchantTerminal_Model';
import { SortDescriptor } from '@progress/kendo-data-query';
import { EMPTY, Subject, map, switchMap, take, takeUntil } from 'rxjs';
import { GridComponent, GridDataResult, GridModule } from '@progress/kendo-angular-grid';
import { MatCheckboxModule } from '@angular/material/checkbox';
import * as _ from 'lodash-es';
import { Invoice_Group_Detail_Terminal_Model } from '../../../../Model/Base/Invoice_Group_Detail_Terminal_Model';
import { Terminal_Model } from '../../../../Model/Base/Terminal_Model';
import { ConfigurationService } from '../../../../service/Configuration.service';
import { NumericTextBoxModule } from '@progress/kendo-angular-inputs';
import { DropDownListModule } from '@progress/kendo-angular-dropdowns';
import { Invoice_Charge_Type_Model } from '../../../../Model/Base/Invoice_Charge_Type_Model';
import { Invoice_Charge_TypeService } from '../../../../service/Invoice_Charge_TypeService.service';
import { PopupMessageComponent } from '../../../../popup-message/popup-message.component';
import { Default_Service_Fee_Model } from '../../../../Model/Base/Default_Service_Fee_Model';

@Component({
    selector: 'invoice-group',
    imports: [CommonModule,
        FormsModule,
        Invoice_Group_Detail,
        ConfigurationService,
        MatButtonModule,
        MerchantTerminalService,
        GridModule,
        NumericTextBoxModule,
        MatCheckboxModule,
        DropDownListModule,
        PopupMessageComponent,
        Invoice_Charge_TypeService],
    providers: [Invoice_Group_Detail],
    templateUrl: './invoice-group.component.html',
    styleUrl: './invoice-group.component.scss'
})
export class InvoiceGroupComponent {
  @ViewChild("gridview") gridview: GridComponent | undefined;
  private _cancel$ = new Subject<void>(); //Cancel a previous query
  private _data_cached: Array<GridMerchantTerminal_Model> = []; // Cache the next set of data
  private _gridView: GridDataResult = { //Grid data
    data: [],
    total: 0
  };
  private _initalLoad: boolean = true; //If this is initial load of the page
  private _loading: boolean = false;
  public isEditingTerminals: boolean = false;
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
  private defaultServiceFee: Default_Service_Fee_Model | null | undefined = null;
  public invoice_Charge_Type_List: Array<Invoice_Charge_Type_Model> = [];

  public invoiceGroups: Invoice_Group_Detail_Model = {
    eMail_Address: null,
    group_Name: null,
    terminals: [],
    id: null
  };

  //Initial load
  get initalLoad(): boolean {
    return this._initalLoad;
  }

  //Initial load
  get loading(): boolean {
    return this._loading;
  }

  get mid(): string | undefined {
    return this._mid;
  }
  set mid(value: string | undefined) {
    this._mid = value;
    this.fetchData(null, true);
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


  public get group_Name() {
    return this.invoiceGroups?.group_Name;
  }
  public set group_Name(value: string | null | undefined) {
    this.invoiceGroups.group_Name = value;
  }

  public get eMail_Address(): string | null | undefined {
    return this.invoiceGroups?.eMail_Address?.replaceAll(",", "\n");
  }
  public set eMail_Address(value: string | null | undefined) {
    if (this.invoiceGroups?.eMail_Address != value?.replace(/\n/g, "_")) {
      this.invoiceGroups.eMail_Address = value?.trim().replace(/\n/g, ",");
    }
  }

  public get action() {
    return this.invoiceGroups?.id ? 'Edit' : 'Add'
  }

  public get terminals() {
    //return this.invoiceGroups?.terminals;
    return _.orderBy(this.invoiceGroups?.terminals, [
      term => term.service_Fee === false ? 0 : 1, // Sort by service_Fee (false first)
      term => term.terminal_Name ?? '' // Sort by terminal_Name, handling potential null values
    ]);
  }


  //Get the record count
  get totalCount(): number {
    return this._gridView.data?.[0]?.totalCount ?? 0;
  };

  constructor(
    public dialogRef: MatDialogRef<InvoiceGroupComponent>,
    private dialog: MatDialog,
    @Inject(MAT_DIALOG_DATA) public data: any,
    public invoice_Group_Detail: Invoice_Group_Detail,
    private merchantTerminalService: MerchantTerminalService,
    private configurationService: ConfigurationService,
    private invoice_Charge_TypeService: Invoice_Charge_TypeService,
    private cdref: ChangeDetectorRef
  ) {

  }

  ngOnInit() {
    this.load_Invoice_Group();
    this.fetchData(null, true);
    this.loadDefaultServicFee();
    this.loadinvoiceChargeTypeService_List();
  }

  load_Invoice_Group() {
    if (this.data?.id == null) {
      this._initalLoad = false;
    }
    else {
      this.invoice_Group_Detail?.getInvoiceGroups(this.data.id).subscribe((results) => {
        this._initalLoad = false;
        this.invoiceGroups = results;
        this.populate_expandedDetailKeys();
      });
    }
  }

  populate_expandedDetailKeys()
  {
    _.forEach(this.invoiceGroups.terminals, (t) => {
      if (t.merchant_Id && !_.includes(this.expandedDetailKeys,t.merchant_Id)) {
        this.expandedDetailKeys.push(t.merchant_Id);
      }
    });
  }


  loadDefaultServicFee()
  {
    this.configurationService.getDefaultServiceFee().subscribe((e) => {
      this.defaultServiceFee = e;
    });
  }

  loadinvoiceChargeTypeService_List() {
    this.invoice_Charge_TypeService.getList().subscribe((result) => {
      this.invoice_Charge_Type_List = result;
    });
  }


  //defaultServiceFee

  public save() {
    this.invoice_Group_Detail.save(this.invoiceGroups).subscribe((result) => {
      if (result.valid) {
        this.dialogRef.close(result);
      }
      else {
        const dialogRef = this.dialog.open(PopupMessageComponent, {
          data: {
            title: 'Invoice Group',
            message: 'Save failed' + result.exception
          }
        });
      }
    });
  }

  public close() {
    this.dialogRef.close();
  }

  public showEditTerminals() {
    this.isEditingTerminals = true;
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
        merchant_Name: this._merchant_Name || null,
        mid: this._mid || null,
        short_Name: this._shortName || null,
        sort_Order: dir || null,
        state_Orginization: this._state_Orginization || null,
        id: id || null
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
      this._data_cached = [];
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

  //Clean up if a request is stil running
  ngOnDestroy(): void {
    this._cancel$.next();
    this._cancel$.complete();
  }

  //Cancel a web api request
  private cancelPreviousSearch(): void {
    this._cancel$.next();
  }

  get merchant_Name(): string | undefined {
    return this._merchant_Name;
  }
  set merchant_Name(value: string | undefined) {
    this._merchant_Name = value;
    this.fetchData(null, true);
  }

  public isTerminalSelected(value: number) {
    return _.find(this.invoiceGroups.terminals, (t: Invoice_Group_Detail_Terminal_Model) => t.terminal_Id == value);
  }

  public changeTerminalAccess(terminal: Terminal_Model) {
    const existingTerminalIndex = _.findIndex(this.invoiceGroups.terminals, (t: Invoice_Group_Detail_Terminal_Model) => t.terminal_Id === terminal.id);

    if (existingTerminalIndex !== -1 && this.invoiceGroups.terminals) {
      // Remove the existing terminal
      this.invoiceGroups.terminals.splice(existingTerminalIndex, 1);
    }
    else {
      var defaultChargeType = this.getTerminalChargeType(terminal);
      console.log('defaultChargeType', defaultChargeType);

      var _invoice_Group_Detail_Terminal_Model: Invoice_Group_Detail_Terminal_Model = {
        terminal_Id: terminal.id,
        tid: terminal.tid,
        terminal_Name: terminal.terminal_Name,
	      mid: null,
	      merchant_Name: null,
	      merchant_Id: null,
        charge: this.getTerminalServiceFeeAmount(terminal),
        invoice_Charge_Type_Id: defaultChargeType?.id,
        invoice_Charge_Type_Description: defaultChargeType?.description,
	      service_Fee: terminal.service_Fee        
      };

      this.invoiceGroups.terminals?.push(_invoice_Group_Detail_Terminal_Model);
    }
  }

  public getTerminalServiceFeeAmount(terminal: Terminal_Model) {
    var _terminal = _.find(this.invoiceGroups.terminals, (t: Invoice_Group_Detail_Terminal_Model) => t.terminal_Id == terminal.id);

    if (_terminal && _terminal.charge) {
      return _terminal.charge;
    }
    else {
      if (this.defaultServiceFee?.charge) {
        return this.defaultServiceFee.charge;
      }
      else
      {
        return 0;
      }
    }
  }

  public setTerminalServiceFeeAmount(terminal: Terminal_Model, event: any) {
    var _terminal = _.find(this.invoiceGroups.terminals, (t: Invoice_Group_Detail_Terminal_Model) => t.terminal_Id == terminal.id);

    if (_terminal) {
      _terminal.charge = Number(event.target.value);
    }
  }

  public closeMerchantTerminal() {
    this.isEditingTerminals = false;
  }

  public getTerminalChargeType(terminal: Terminal_Model): Invoice_Charge_Type_Model | undefined {
    const terminalChargeType = _.find(this.invoiceGroups.terminals, (t: Invoice_Group_Detail_Terminal_Model) => t.terminal_Id === terminal.id);

    if (terminalChargeType && terminalChargeType.invoice_Charge_Type_Id) {
      const chargeTypeId = terminalChargeType.invoice_Charge_Type_Id;
      return _.find(this.invoice_Charge_Type_List, (e: Invoice_Charge_Type_Model) => e.id === chargeTypeId);
    }

    return _.find(this.invoice_Charge_Type_List, (e: Invoice_Charge_Type_Model) => e.id === this.defaultServiceFee?.invoice_Charge_Type_Id);
  }

  //Refresh the page
  public refresh() {
    this.fetchData(null, false);
  }

  public changeCheckStatus(data: GridMerchantTerminal_Model ,checked: boolean, $event: any) {
    $event.preventDefault();
    if (checked) {
      _.forEach(data.terminals, (t) => {
        if (t.id) {
          if (!this.isTerminalSelected(t.id)) {
            this.changeTerminalAccess(t);
          }
        }
      });
    }
    else {
      _.forEach(data.terminals, (t) => {
        if (t.id) {
          if (this.isTerminalSelected(t.id)) {
            this.changeTerminalAccess(t);
          }
        }
      });
    }
  }

  public expandedDetailKeys: number[] = [];

  public expandDetailsBy = (dataItem: GridMerchantTerminal_Model) => {
      return dataItem.id;
  };

}
