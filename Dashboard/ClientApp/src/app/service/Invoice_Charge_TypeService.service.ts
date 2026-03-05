import { Injectable, NgModule } from "@angular/core";
import { catchError, Observable, of, tap } from "rxjs";
import { Invoice_Charge_Type_WebApi } from "../WebApi/Base/Invoice_Charge_Type_WebApi";
import { Invoice_Charge_Type_Model } from "../Model/Base/Invoice_Charge_Type_Model";

@Injectable({
  providedIn: 'root',
})
@NgModule({
  providers: [Invoice_Charge_Type_WebApi]
})
export class Invoice_Charge_TypeService {
  private invoiceChargeTypes: Array<Invoice_Charge_Type_Model> = [];
  private isDataFetched: boolean = false;

  constructor(private api: Invoice_Charge_Type_WebApi) { }

  getList(): Observable<Array<Invoice_Charge_Type_Model>> {
    if (this.isDataFetched) {
      return of(this.invoiceChargeTypes);
    } else {
      return this.api.List().pipe(
        tap(data => {
          console.log(data);
          this.invoiceChargeTypes = data;
          this.isDataFetched = true;
        }),
        catchError(this.handleError<any>('getList'))
      );
    }
  }

  private handleError<T>(operation = 'operation', result?: T) {
    return (error: any): Observable<T> => {
      console.error(error);
      return of(result as T);
    };
  }
}
