import { Injectable, NgModule } from '@angular/core';
import { BehaviorSubject, catchError, finalize, Observable, throwError } from 'rxjs';
import { Iotp_Transaction_Status_Model } from '../Model/Base/Iotp_Transaction_Status_Model';
import { Iotp_Transaction_Status_WebApi } from '../WebApi/Base/Iotp_Transaction_Status_WebApi';


@NgModule({
  imports: [Iotp_Transaction_Status_WebApi]
})

export class Iotp_Transaction_Status_Service {
  private transactionStatusData: Iotp_Transaction_Status_Model[] = [];
  private fetchedDataSubject = new BehaviorSubject<Iotp_Transaction_Status_Model[]>([]);
  private fetchingData = false;

  constructor(private iotp_Transaction_Status_WebApi: Iotp_Transaction_Status_WebApi) {
    this.fetchData(); // Initialize data fetching on service instantiation
  }

  // Fetch transaction status data from the server if not already fetched
  private fetchData() {
    if (!this.fetchingData && this.transactionStatusData.length === 0) {
      this.fetchingData = true; // Set fetching flag

      this.iotp_Transaction_Status_WebApi.List().pipe(
        catchError((error: any) => {
          console.error('Error fetching data:', error);
          return throwError(() => error);
        }),
        finalize(() => {
          this.fetchingData = false; // Mark fetching as done, whether successful or not
        })
      ).subscribe((iotp_Transaction_Status: Iotp_Transaction_Status_Model[]) => {
        // Store fetched data and update the subject
        this.transactionStatusData = iotp_Transaction_Status;
        this.fetchedDataSubject.next(iotp_Transaction_Status);
      });
    }
  }

  // Get a list of transaction status data as an observable
  public List(): Observable<Iotp_Transaction_Status_Model[]> {
    this.fetchData(); // Ensure data is fetched before returning the observable
    return this.fetchedDataSubject.asObservable();
  }
}
