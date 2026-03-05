import { Injectable, NgModule } from "@angular/core";
import { catchError, Observable, of, tap } from "rxjs";
import { Invoices_Email_WebApi } from "../WebApi/Base/Invoices_Email_WebApi";
import { Invoices_Email_Model } from "../Model/Base/Invoices_Email_Model";

@Injectable({
  providedIn: 'root',
})
@NgModule({
  providers: [Invoices_Email_WebApi]
})
export class InvoicesEmailService {
  constructor(private api: Invoices_Email_WebApi) { }

  getInvoices(billing_Year: number, billing_Month: number): Observable<Invoices_Email_Model[]> {
    return this.api.By_Year_Month(billing_Year, billing_Month).pipe(
      tap(data => console.log(data)),
      catchError(this.handleError<any>('getInvoices'))
    );
  }

  save(data: Invoices_Email_Model[]): Observable<Invoices_Email_Model[]> {
    return this.api.Save(data).pipe(
      tap(data => console.log(data)),
      catchError(this.handleError<any>('save'))
    );
  }

  private handleError<T>(operation = 'operation', result?: T) {
    return (error: any): Observable<T> => {
      console.error(error);
      return of(result as T);
    };
  }
}
