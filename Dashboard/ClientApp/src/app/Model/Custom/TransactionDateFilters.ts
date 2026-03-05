import dateType from "./DateType";
import { transactionDateFiltersFloating } from "./TransactionDateFiltersFloating";
import { transactionDateFiltersSpecific } from "./TransactionDateFiltersSpecific";

export interface transactionDateFilters {
  dateType: dateType,
  activeFiltersFloating: transactionDateFiltersFloating,
  activeFiltersSpecific: transactionDateFiltersSpecific
};

export const default_transactionDateFilter = {
  dateType: dateType.floating,
  activeFiltersFloating: {
    dateRange: 0,
    startDate: getStartOfDay(new Date()), // Set to the start of the current day
    endDate: getStartOfDay(new Date()) // Set to the start of the current day
  },
  activeFiltersSpecific: {
    startDate: getStartOfDay(new Date()), // Set to the start of the current day
    endDate: getStartOfDay(new Date()) // Set to the start of the current day
  }
};

function getStartOfDay(date: Date): Date {
  const startOfDay = new Date(date);
  startOfDay.setHours(0, 0, 0, 0); // Set hours, minutes, seconds, and milliseconds to zero
  return startOfDay;
}
