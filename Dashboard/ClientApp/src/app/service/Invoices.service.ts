import { Injectable, NgModule } from "@angular/core";
import { catchError, Observable, of, tap } from "rxjs";
import { Invoices_WebApi } from "../WebApi/Base/Invoices_WebApi";
import { Invoices_Model } from "../Model/Base/Invoices_Model";

@Injectable({
  providedIn: 'root',
})
@NgModule({
  providers: [Invoices_WebApi]
})
export class InvoicesService {
  constructor(private api: Invoices_WebApi) { }

  getInvoices(billing_Year: number, billing_Month: number): Observable<Invoices_Model[]> {
    return this.api.By_Year_Month(billing_Year, billing_Month).pipe(
      tap(data => console.log(data)),
      catchError(this.handleError<any>('getInvoices'))
    );
  }

  private handleError<T>(operation = 'operation', result?: T) {
    return (error: any): Observable<T> => {
      console.error(error);
      return of(result as T);
    };
  }
}
