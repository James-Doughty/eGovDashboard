import { Injectable, NgModule } from "@angular/core";
import { catchError, Observable, of, tap } from "rxjs";
import { Invoice_Group_Detail_WebApi } from "../WebApi/Base/Invoice_Group_Detail_WebApi";
import { Invoice_Group_Detail_Model } from "../Model/Base/Invoice_Group_Detail_Model";
import { Action_Result_Model } from "../Model/Base/Action_Result_Model";

@Injectable({
  providedIn: 'root',
})
@NgModule({
  providers: [Invoice_Group_Detail_WebApi]
})
export class Invoice_Group_Detail {
  constructor(private api: Invoice_Group_Detail_WebApi) { }

  getInvoiceGroups(invoice_Group_Id?: number): Observable<Invoice_Group_Detail_Model> {
    return this.api.By_Group_Id(invoice_Group_Id).pipe(
      tap(data => console.log(data)),
      catchError(this.handleError<any>('getInvoiceGroups'))
    );
  }

  save(data: Invoice_Group_Detail_Model): Observable<Action_Result_Model> {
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
