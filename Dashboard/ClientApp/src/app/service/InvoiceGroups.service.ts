import { Injectable, NgModule } from "@angular/core";
import { catchError, Observable, of, tap } from "rxjs";
import { Grid_Invoice_Group_WebApi } from "../WebApi/Base/Grid_Invoice_Group_WebApi";
import { Grid_Invoice_Group_Model } from "../Model/Base/Grid_Invoice_Group_Model";

@Injectable({
  providedIn: 'root',
})
@NgModule({
  providers: [Grid_Invoice_Group_WebApi]
})
export class InvoiceGroups {
  constructor(private api: Grid_Invoice_Group_WebApi) { }

  getInvoiceGroups(name?: string, invoice_Group_Id?: number): Observable<Grid_Invoice_Group_Model[]> {
    return this.api.grid_Invoice_Group(name, invoice_Group_Id).pipe(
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
