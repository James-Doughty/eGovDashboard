/*
TEST 7/24/2024
*/
import { Component, EventEmitter, Input, Output, ViewChild } from '@angular/core';
import { DateInputsModule } from '@progress/kendo-angular-dateinputs';
import { FormsModule } from '@angular/forms';
import { CalendarComponent } from '@progress/kendo-angular-dateinputs';
import dateType from '../../../Model/Custom/DateType';
import { transactionDateFilters, default_transactionDateFilter } from '../../../Model/Custom/TransactionDateFilters';

@Component({
    selector: 'transactions-datefilter',
    imports: [FormsModule, DateInputsModule],
    templateUrl: './datefilter.component.html',
    styleUrls: ['./datefilter.component.scss']
})
export class DatefilterComponent {
  @ViewChild('calendarStart', { static: false }) calendarStart!: CalendarComponent;
  @ViewChild('calendarEnd', { static: false }) calendarEnd!: CalendarComponent;

  private _activeFilters: transactionDateFilters = default_transactionDateFilter;
  public dateType = dateType;
  public startDate: Date | null = null;
  public endDate: Date | null = null;

  @Input() get activeFilters() {
    return this._activeFilters;
  }
  set activeFilters(value: transactionDateFilters) {
    if (value) {
      this._activeFilters = value;
      if (this.startDate == null) {
        this.startDate = this._activeFilters.activeFiltersSpecific.startDate;
      }
      if (this.endDate == null) {
        this.endDate = this._activeFilters.activeFiltersSpecific.endDate;
      }
      console.log('startDate', this.startDate);
      console.log('endDate', this.endDate);
    }
  }

  @Output() activeFiltersEvent: EventEmitter<transactionDateFilters> = new EventEmitter<transactionDateFilters>();

  constructor() {
  }

  //Set the date range in days based on the current date
  public setDateRange = (range: number): void => {
    //Set the active date range
    this.activeFilters.activeFiltersFloating.dateRange = range;
    //Add the number of day from the current date
    // Get the current date
    const currentDate = new Date();
    currentDate.setHours(0, 0, 0, 0)

    // Calculate the start date based on the range
    const startDate = new Date(currentDate);
    startDate.setDate(currentDate.getDate() + range);
    startDate.setHours(0, 0, 0, 0)

    this.activeFilters.activeFiltersFloating.startDate = startDate;
    //If the range is just the previous date
    if (range == -1) {
      //Set the end date to the previous date
      this.activeFilters.activeFiltersFloating.endDate = this.activeFilters.activeFiltersFloating.startDate;
    }
    else {
      //Set the start date to the current date
      this.activeFilters.activeFiltersFloating.endDate = currentDate;
    }
    //Emit the change
    //this.activeFiltersEvent.emit(this.activeFilters);
    this.emitChange();
  }

  //Set the start date for the filter
  public setStartDateInput = (date: Date): void => {
    if (date != null) {
      this.startDate = date;
      if (date.getFullYear().toString().length === 4) {
        this.checkStartDate(date);
      }
    }
  }

  public startDateChange() {
    if (this.startDate) {
      if (this.startDate.getFullYear() < 2000) {
        this.startDate = new Date(this.startDate.getFullYear() + 2000, this.startDate.getMonth(), this.startDate.getDate());
      }
      this.activeFilters.activeFiltersSpecific.startDate = this.startDate;
      this.emitChange();
    }
  }


  //Set the start date for the filter
  public setEndDateInput = (date: Date): void => {
    if (date != null) {
      this.endDate = date;
    }
  }

  public endDateChange() {
    if (this.endDate) {
      if (this.endDate.getFullYear() < 2000) {
        this.endDate = new Date(this.endDate.getFullYear() + 2000, this.endDate.getMonth(), this.endDate.getDate());
      }
      this.activeFilters.activeFiltersSpecific.endDate = this.endDate;
      this.emitChange();
    }
  }

  //Set the start date for the filter
  public setStartDate = (date: Date): void => {
    this.checkStartDate(date);
    this.emitChange();
  }

  public setEndDate = (date: Date) => {
    //Set the end date for the filter
    this.activeFilters.activeFiltersSpecific.endDate = date;
    this.emitChange();
  }

  
  private checkStartDate(date: Date) {
    //Set the start date for the filter
    this.activeFilters.activeFiltersSpecific.startDate = date;
    //If the start date is less than the end date, set the end date and start date to the same
    if (this.activeFilters.activeFiltersSpecific.endDate < this.activeFilters.activeFiltersSpecific.startDate) {
      //Set the end date and start date to the same
      this.activeFilters.activeFiltersSpecific.endDate = this.activeFilters.activeFiltersSpecific.startDate;
    }
    //Refresh the disabled dates
    this.calendarEnd.disabledDates = this.disabledDatesEnd;
  }

  public disabledDatesStart = (date: Date): boolean => {
    //Disable any dates in the future
    var now = new Date();
    now.setHours(0, 0, 0, 0)
    return date > now;
  };

  public disabledDatesEnd = (date: Date): boolean => {
    var now = new Date();
    now.setHours(0, 0, 0, 0)
    //Disable any dates less than the start date
    return date < this.getPreviousDate(this.activeFilters.activeFiltersSpecific.startDate) || date > now;
  };

  //Get the day before a date
  getPreviousDate(selectedDate: Date): Date {
    const previousDate = new Date(selectedDate.getTime() - 24 * 60 * 60 * 1000);
    previousDate.setHours(0, 0, 0, 0)
    return previousDate;
  }

  public emitChange() {
    //Emit the change
    this.activeFiltersEvent.emit(this.activeFilters);
  }

  public chageDateType(dateType: dateType) {
    this.activeFilters.dateType = dateType;
    this.emitChange();
  }
}
