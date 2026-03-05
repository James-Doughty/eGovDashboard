import { Injectable, NgModule } from "@angular/core";
import { catchError, Observable, of, switchMap, tap, throwError } from "rxjs";
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { ConfigurationService } from "./Configuration.service";
import { ReportDataRender_Model } from "../Model/Base/ReportDataRender_Model";
import { Action_Result_Model } from "../Model/Base/Action_Result_Model";

@Injectable({
  providedIn: 'root',
})
@NgModule({
  providers: []
})
export class ReceiptService {
  constructor(private __httpClient: HttpClient, private configuration: ConfigurationService) {
  }

  public generateReceipt(reportDataRender_Model: ReportDataRender_Model): Observable<Action_Result_Model> {

    return new Observable<Action_Result_Model>((observer) => {
      let __headers = new HttpHeaders().set('Content-Type', 'application/json');
      let __urlparams = new HttpParams();
      let __url = "";
      this.configuration.getReportRender().subscribe((config) => {
        if (config?.value) {
          __url = config.value;
          this.__httpClient.post<Action_Result_Model>(__url, reportDataRender_Model, { headers: __headers, params: __urlparams }).subscribe(results => {
            observer.next(results);
            observer.complete();
          });
        }
      });
      
    });
  }
}
