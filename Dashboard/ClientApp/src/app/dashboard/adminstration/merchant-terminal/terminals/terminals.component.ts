import { Component, EventEmitter, Input, Output } from '@angular/core';
import { SortDescriptor } from '@progress/kendo-data-query';
import { EMPTY, map, Subject, switchMap, takeUntil } from 'rxjs';
import { GridDataResult, GridModule } from '@progress/kendo-angular-grid';
import { FormsModule } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';
import { TerminalService } from '../../../../service/Terminal.service';
import { TerminalComponent } from './terminal/terminal.component';
import * as _ from 'lodash-es'; // Import lodash library

@Component({
    selector: 'terminals',
    imports: [TerminalService, GridModule, FormsModule, TerminalComponent],
    templateUrl: './terminals.component.html',
    styleUrls: ['./terminals.component.scss']
})
export class TerminalsComponent {
  private _initalLoad: boolean = true; // Indicates if this is the initial load of the page
  private _loading: boolean = false;
  private _cancel$ = new Subject<void>(); // Subject to cancel a previous query
  private _tid: string | undefined = undefined; // Value to search by
  private _accounting_Template: string | undefined = undefined;
  private _terminal_Name: string | undefined = undefined;
  private _gridView: GridDataResult = { // Grid data
    data: [],
    total: 0
  };

  @Output() onChange: EventEmitter<number | null> = new EventEmitter<number | null>();

  @Input() merchant_Id: number | null = null;

  private _sort: SortDescriptor[] = [ // The current sort field and its direction
    {
      field: '',
      dir: undefined,
    },
  ];

  // Getter and setter for sort
  get sort(): SortDescriptor[] {
    return this._sort;
  }
  set sort(value: SortDescriptor[]) {
    this._sort = value;
  }

  // Getter for initial load
  get initalLoad(): boolean {
    return this._initalLoad;
  }

  // Getter for loading status
  get loading(): boolean {
    return this._loading;
  }

  // Getter for grid view
  get gridView(): GridDataResult {
    return this._gridView;
  }

  constructor(private dialog: MatDialog, private terminalService: TerminalService) { }

  ngOnInit() {
    if (this.merchant_Id) {
      this.loadTerminals(this.merchant_Id);
    }
  }

  // Load terminals based on merchant ID
  public loadTerminals(merchant_Id: number) {
    this.merchant_Id = merchant_Id;
    if (this.merchant_Id) {
      this.fetchData();
    }
  }

  // Getter and setter for tid
  get tid(): string | undefined {
    return this._tid;
  }
  set tid(value: string | undefined) {
    this._tid = value;
    this.fetchData();
  }

  // Getter and setter for accounting template
  get accounting_Template(): string | undefined {
    return this._accounting_Template;
  }
  set accounting_Template(value: string | undefined) {
    this._accounting_Template = value;
    this.fetchData();
  }

  // Getter and setter for terminal name
  get terminal_Name(): string | undefined {
    return this._terminal_Name;
  }
  set terminal_Name(value: string | undefined) {
    this._terminal_Name = value;
    this.fetchData();
  }

  // Clean up if a request is still running
  ngOnDestroy(): void {
    this._cancel$.next();
    this._cancel$.complete();
  }

  // Cancel a web API request
  private cancelPreviousSearch(): void {
    this._cancel$.next();
  }

  // Fetch the data based on external changes
  public fetchData = (): void => {
    // Cancel the previous search
    this.cancelPreviousSearch();

    // Fetch the data and perform subsequent operations
    this.fetchResults()
      .pipe(
        switchMap((results) => {
          // Set the grid view
          this._gridView = results;
          console.log(this._gridView);
          // Update initial load status
          this._initalLoad = false;
          // Return an empty observable
          return EMPTY;
        })
      )
      .subscribe();
  };

  // Change the sort field/direction
  public sortChange(sort: SortDescriptor[]): void {
    this._sort = sort;
    this.fetchData();
  }

  // Fetch results from the database
  private fetchResults = () => {
    this._loading = true;

    console.log('fetchData', this.merchant_Id);

    // Extract field and dir from _sort array
    const { field, dir } = this._sort.length > 0 ? this._sort[0] : { field: '', dir: undefined };

    // Call the web API
    return this.terminalService.find_terminals({
      sort: field || null,
      sort_Order: dir || null,
      tid: this.tid || null,
      accounting_Template: this.accounting_Template,
      merchant_Id: this.merchant_Id,
      terminal_Name: this.terminal_Name,
    }).pipe(
      takeUntil(this._cancel$), // Cancel the request when the `cancel$` subject emits
      map((response) => {
        this._loading = false;
        return {
          data: response,
          total: response.length
        } as GridDataResult;
      })
    );
  }

  // Show edit terminal
  showEditTerminal = (id: number) => {
    // Open the terminal dialog
    const dialogRef = this.dialog.open(TerminalComponent);

    // Load data for editing
    dialogRef.componentInstance.loadData(id);

    // Handle the close event of the popup
    dialogRef.afterClosed().subscribe((result: any) => {
      // Refresh page
      this.fetchData();
      this.onChange.emit(this.merchant_Id);
    });
  }

  // Show add terminal
  showAddTerminal = ($event: any) => {
    $event.stopPropagation();
    // Open the terminal dialog
    const dialogRef = this.dialog.open(TerminalComponent, {
      data: this.merchant_Id
    });
    // Handle the close event of the popup
    dialogRef.afterClosed().subscribe((result: any) => {
      // Refresh page
      this.fetchData();
      this.onChange.emit(this.merchant_Id);
    });
  }
}

/*
import { Component, EventEmitter, Input, Output } from '@angular/core';

import { SortDescriptor } from '@progress/kendo-data-query';
import { EMPTY, map, Subject, switchMap, takeUntil } from 'rxjs';
import { GridDataResult, GridModule } from '@progress/kendo-angular-grid';
import { FormsModule } from '@angular/forms';
import { TerminalComponent } from './terminal/terminal.component';
import { MatDialog } from '@angular/material/dialog';
import { TerminalService } from '../../../../service/Terminal.service';

@Component({
  selector: 'terminals',
  standalone: true,
  imports: [TerminalService, GridModule, FormsModule, TerminalComponent],
  templateUrl: './terminals.component.html',
  styleUrls: ['./terminals.component.scss']
})
export class TerminalsComponent {
  public showPopup: boolean = false;
  private _initalLoad: boolean = true; //If this is initial load of the page
  private _loading: boolean = false;
  private _cancel$ = new Subject<void>(); //Cancel a previous query
  private _tid: string | undefined = undefined; //Value to search by
  private _accounting_Template: string | undefined = undefined;
  private _terminal_Name: string | undefined = undefined;
  private _gridView: GridDataResult = { //Grid data
    data: [],
    total: 0
  };

  @Output() onChange: EventEmitter<number | null> = new EventEmitter<number | null>();

  @Input() merchant_Id: number | null = null;

  private _sort: SortDescriptor[] = [ //The current sort field and its direction
    {
      field: '',
      dir: undefined,
    },
  ];

  //The current sort field and its direction
  get sort(): SortDescriptor[] {
    return this._sort;
  }
  set sort(value: SortDescriptor[]) {
    this._sort = value;
  }

  //Initial load
  get initalLoad(): boolean {
    return this._initalLoad;
  }

  //Initial load
  get loading(): boolean {
    return this._loading;
  }

  //The grid view
  get gridView(): GridDataResult {
    return this._gridView;
  }

  constructor(private dialog: MatDialog,
    private terminalService: TerminalService) {
  }

  ngOnInit() {
    if (this.merchant_Id) {
      this.loadTerminals(this.merchant_Id);
    }
  }

  openPopup() {
    this.showPopup = true;
  }

  closePopup() {
    this.showPopup = false;
  }

  public loadTerminals(merchant_Id: number) {
    this.merchant_Id = merchant_Id;
    if (this.merchant_Id) {
      this.fetchData();
    }
  }

  get tid(): string | undefined {
    return this._tid;
  }
  set tid(value: string | undefined) {
    this._tid = value;
    this.fetchData();
  }

  get accounting_Template(): string | undefined {
    return this._accounting_Template;
  }
  set accounting_Template(value: string | undefined) {
    this._accounting_Template = value;
    this.fetchData();
  }

  get terminal_Name(): string | undefined {
    return this._terminal_Name;
  }
  set terminal_Name(value: string | undefined) {
    this._terminal_Name = value;
    this.fetchData();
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

  //Refresh the data based on a external change
  public fetchData = (): void => {
    // Cancel the previous search
    this.cancelPreviousSearch();

    // Fetch the data and perform subsequent operations
    this.fetchResults()
      .pipe(
        switchMap((results) => {
          // Set the values
          this._gridView = results;
          console.log(this._gridView);
          // No longer initial load
          this._initalLoad = false;
          // Return an empty observable to satisfy the type (void)
          return EMPTY;
        })
      )
      .subscribe();
  };

  //Change the sort field/direction
  public sortChange(sort: SortDescriptor[]): void {
    this._sort = sort;
    this.fetchData();
  }

  //Fetch the results from the database
  private fetchResults = () => {
    this._loading = true;

    console.log('fetchData', this.merchant_Id);

    // Extract field and dir from _sort array
    const { field, dir } = this._sort.length > 0 ? this._sort[0] : { field: '', dir: undefined };

    // Call the web api
    return this.terminalService.find_terminals(
      {
        sort: field || null,
        sort_Order: dir || null,
        tid: this.tid || null,
        accounting_Template: this.accounting_Template,
        merchant_Id: this.merchant_Id,
        terminal_Name: this.terminal_Name,
      }
    ).pipe(
      takeUntil(this._cancel$), // Cancel the request when the `cancel$` subject emits
      map((response) => {
        this._loading = false;
        return {
          data: response,
          total: response.length
        } as GridDataResult;
      })
    );
  }

  showEditTerminal = (id: number) => {
    // After receiving the response message, open the popup
    const dialogRef = this.dialog.open(TerminalComponent);

    dialogRef.componentInstance.loadData(id);
    // Handle the close event of the popup
    dialogRef.afterClosed().subscribe((result: any) => {
      //Refresh page
      this.fetchData();
      this.onChange.emit(this.merchant_Id);
    });
  }

  showAddTerminal = ($event: any) => {
    $event.stopPropagation();
    // After receiving the response message, open the popup
    const dialogRef = this.dialog.open(TerminalComponent, {
      data: this.merchant_Id
    });
    dialogRef.componentInstance.openPopup();
    // Handle the close event of the popup
    dialogRef.afterClosed().subscribe((result: any) => {
      //Refresh page
      this.fetchData();
      this.onChange.emit(this.merchant_Id);
    });
  }
}
*/
