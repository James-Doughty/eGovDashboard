import { Injectable, NgModule } from "@angular/core";
import { GridTransaction_Model } from "../Model/Base/GridTransaction_Model";
import { Observable, Subject } from "rxjs";
import { Transaction_Queue_SignalrService } from "./Transaction_Queue_Signalr.service";
import { Transaction_Watcher_WebApi } from "../WebApi/Extended/Transaction_Watcher_WebApi";


@Injectable({
  providedIn: 'root',
})
@NgModule({
  imports: [],
  providers: [Transaction_Watcher_WebApi, Transaction_Queue_SignalrService]
})
export class Transaction_WatcherService {

  constructor(
    private transaction_Watcher_WebApi: Transaction_Watcher_WebApi,
    private transaction_Queue_SignalrService: Transaction_Queue_SignalrService) {
    console.log('new instance Transaction_WatcherService');
  }
  /*
  public stopSignalR = () => {
    console.log('stop signal r');
    this.transaction_Queue_SignalrService.stopConnection();
  }

  ngOnDestroy() {
    console.log('connection destroy');
    this.stopSignalR();
  }

  connection: any;

  public startSignalR(): Observable<GridTransaction_Model> {
    console.log('connection', this.connection);

    return new Observable<GridTransaction_Model>((observer) => {
      this.transaction_Queue_SignalrService.startConnection().subscribe(() => {
        console.log('results', this.transaction_Queue_SignalrService.connectionId);

        if (this.transaction_Queue_SignalrService.connectionId) {
          this.transaction_Watcher_WebApi.StartMonitoring(this.transaction_Queue_SignalrService.connectionId).subscribe((results) => {
            if (results && results.valid) {
              this.transaction_Queue_SignalrService.transactionNotification().subscribe((result) => {
                observer.next(result);
              });
              observer.complete();
            } else {
              observer.error(new Error('Invalid results'));
            }
          }, (error) => {
            observer.error(error);
          });
        } else {
          observer.error(new Error('No connection ID'));
        }
      }, (error) => {
        observer.error(error);
      });
    });
  }
  */
}
