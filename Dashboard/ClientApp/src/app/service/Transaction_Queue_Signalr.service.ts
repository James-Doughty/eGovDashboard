import { Injectable, ModuleWithProviders, NgModule, Optional, SkipSelf } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { Observable, throwError } from 'rxjs';
import { GridTransaction_Model } from '../Model/Base/GridTransaction_Model';
import { HubConnectionState } from '@microsoft/signalr';
import { Transaction_Watcher_WebApi } from '../WebApi/Extended/Transaction_Watcher_WebApi';


@Injectable({
  providedIn: 'root',
})
  @NgModule({
    providers: [Transaction_Watcher_WebApi]
})

export class Transaction_Queue_SignalrService {
  private hubConnection: signalR.HubConnection | null | undefined = undefined;
  private isStarted: boolean = false;

  //constructor(private transaction_Watcher_WebApi: Transaction_Watcher_WebApi) {
  //}

  constructor(private transaction_Watcher_WebApi: Transaction_Watcher_WebApi,
    @Optional() @SkipSelf() parentModule?: Transaction_Queue_SignalrService) {
    console.log('create new instance of transactionNotification', parentModule);
    if (!parentModule) {
      console.log('create new instance of transactionNotification');
    }
  }

  static forRoot(): ModuleWithProviders<Transaction_Queue_SignalrService> {
    return {
      ngModule: Transaction_Queue_SignalrService,
      providers: []
    };
  }

  public get connectionId() {
    if (this.hubConnection) {
      return this.hubConnection.connectionId;
    }
    return null;
  }

  ngOnDestroy() {
    console.log('transactionNotification off');
    this.stopConnection();
    this.hubConnection = undefined;
  }

  async startConnection(): Promise<void> {
    console.log('transactionNotification is started', this.isStarted);

    if (!this.hubConnection || this.hubConnection.state === HubConnectionState.Disconnected) {
      try {
        this.hubConnection = new signalR.HubConnectionBuilder()
          .withUrl('/api/transactionhub', signalR.HttpTransportType.ServerSentEvents) // SignalR hub URL
          .configureLogging(signalR.LogLevel.Debug)
          .withAutomaticReconnect()
          .build();

        console.log('transactionNotification startConnection', this.hubConnection.state);

        await this.hubConnection.start();
      } catch (error) {
        console.error('Error starting hub connection:', error);
        throw error; // Throw the error to be caught by the caller
      }
    }

    // Return a completed Promise
    return Promise.resolve();
  }

  stopConnection = () => {
    console.log('stopConnection', this.hubConnection);
    if (this.hubConnection) {
      this.transaction_Watcher_WebApi.StopMonitoring().subscribe(() => {

      });
      this.hubConnection.off("transactionNotification");
      this.hubConnection.stop();
      this.hubConnection = undefined;
    }
  }

  // Modify your method to return the Observable and store the subscription
  transactionNotification(): Observable<GridTransaction_Model> {
    if (this.hubConnection) {
      return new Observable<GridTransaction_Model>((observer) => {
        if (this.hubConnection) {
          console.log('transactionNotification on');
          this.hubConnection.on('transactionNotification', (message: string) => {
            console.log('transactionNotification', message, this.deserializeDates(JSON.parse(message)));
            observer.next(this.deserializeDates(JSON.parse(message)));
          });
        };
      });
    } else {
      // If hub connection is not defined, return an observable that immediately completes with an error
      return new Observable<GridTransaction_Model>((observer) => {
        observer.error('Hub connection is not initialized');
      });
    }
  }

  public startSignalR() {
    if (this.connectionId) {
      return this.transaction_Watcher_WebApi.StartMonitoring(this.connectionId);
    } else {
      // Return an observable that emits an error
      return throwError('No connectionId available to start SignalR.');
    }
  }

  private deserializeDates(body: any): any {
    // Recursively traverse the body object to find and deserialize ISO strings to Date objects
    if (body && typeof body === 'object') {
      for (const key in body) {
        if (body.hasOwnProperty(key)) {
          if (typeof body[key] === 'string' && this.isISOString(body[key])) {
            body[key] = new Date(body[key]); // Parse ISO string to Date
          } else if (typeof body[key] === 'object') {
            body[key] = this.deserializeDates(body[key]); // Recursive call for nested objects
          }
        }
      }
    }
    return body;
  }

  private isISOString(value: string): boolean {
    // Check if the value is an ISO string
    return /\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(?:\.\d{3})?Z?/.test(value);
  }
}
