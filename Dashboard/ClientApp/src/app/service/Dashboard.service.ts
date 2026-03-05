import { Injectable, NgModule } from "@angular/core";
import { catchError, Observable, of, tap } from "rxjs";
import { Dashboard_Model } from "../Model/Base/Dashboard_Model";
import { Dashboard_WebApi } from "../WebApi/Base/Dashboard_WebApi";

@Injectable({
  providedIn: 'root',
})
@NgModule({
  providers: [Dashboard_WebApi]
})
export class DashboardService {

  constructor(private dashboardWebApi: Dashboard_WebApi) {
  }

  // Method to fetch dashboard data
  dashboard = (): Observable<Dashboard_Model> => {
    // Data is not loaded, fetch it from the web API
    return this.dashboardWebApi.User().pipe(
      catchError(this.handleError<Dashboard_Model>('fetching dashboard data'))
    );
  }

  // Error handling method
  private handleError<T>(operation = 'operation', result?: T) {
    return (error: any): Observable<T> => {
      console.error(`${operation} failed:`, error);
      // Return an observable with a default result or re-throw the error
      return of(result as T);
    };
  }
}
