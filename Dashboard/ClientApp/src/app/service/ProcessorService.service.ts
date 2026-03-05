import { Injectable, NgModule } from "@angular/core";
import { catchError, Observable, of, tap } from "rxjs";
import { Processor_Model } from "../Model/Base/Processor_Model";
import { Processor_WebApi } from "../WebApi/Base/Processor_WebApi";

@Injectable({
  providedIn: 'root',
})
@NgModule({
  providers: [Processor_WebApi]
})
export class ProcessorService {

  private _processors: Array<Processor_Model> = [];
  private isDataLoaded = false; // Add a flag to check if data is already loaded

  constructor(private processorWebApi: Processor_WebApi) {
  }

  processors = (): Observable<Array<Processor_Model>> => {
    if (this.isDataLoaded) {
      // Data is already loaded, return it as an Observable
      return of(this._processors);
    } else {
      // Data is not loaded, fetch it from the web API
      return this.processorWebApi.List().pipe(
        tap((results) => {
          this._processors = results;
          this.isDataLoaded = true;
        }),
        catchError((error) => {
          console.error("Error fetching account types:", error);
          // Handle the error, e.g., return a default value or re-throw the error
          return of([]); // Return an empty array for simplicity; adapt to your use case
        })
      );
    }
  }

  by_Id = (id: number): Observable<Processor_Model> => {
    return this.processorWebApi.By_Id(id);
  }

}
