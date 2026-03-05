import { Injectable, NgModule } from "@angular/core";
import { catchError, Observable, of, tap } from "rxjs";
import { Configuration_WebApi } from "../WebApi/Base/Configuration_WebApi";
import { Configuration_Model } from "../Model/Base/Configuration_Model";
import { Default_Service_Fee_Model } from "../Model/Base/Default_Service_Fee_Model";
import { Inactivity_Timeout_Model } from "../Model/Base/Inactivity_Timeout_Model";

@Injectable({
  providedIn: 'root',
})
@NgModule({
  providers: [Configuration_WebApi]
})
export class ConfigurationService {
  constructor(private api: Configuration_WebApi) { }

  getReportViewer(): Observable<Configuration_Model> {
    return this.api.Report_Viewer().pipe(
      tap(data => console.log(data)),
      catchError(this.handleError<any>('getReportViewer'))
    );
  }

  getReportRender(): Observable<Configuration_Model> {
    return this.api.Report_Render().pipe(
      tap(data => console.log(data)),
      catchError(this.handleError<any>('getReportRender'))
    );
  }

  getDefaultServiceFee(): Observable<Default_Service_Fee_Model> {
    return this.api.Default_Service_Fee().pipe(
      tap(data => console.log(data)),
      catchError(this.handleError<any>('getDefaultServiceFee'))
    );
  }

  getInactivityTimeout(): Observable<Inactivity_Timeout_Model> {
    return this.api.Inactivity_Timeout().pipe(
      tap(data => console.log(data)),
      catchError(this.handleError<any>('getInactivityTimeout'))
    );
  }

  private handleError<T>(operation = 'operation', result?: T) {
    return (error: any): Observable<T> => {
      console.error(error);
      return of(result as T);
    };
  }
}
