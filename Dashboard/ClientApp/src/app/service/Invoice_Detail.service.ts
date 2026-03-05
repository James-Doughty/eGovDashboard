import { Injectable, NgModule } from "@angular/core";
import { catchError, Observable, of, tap } from "rxjs";
import { Invoice_Detail_WebApi } from "../WebApi/Base/Invoice_Detail_WebApi";
import { Invoice_Detail_Model } from "../Model/Base/Invoice_Detail_Model";

@Injectable({
  providedIn: 'root',
})
@NgModule({
  providers: [Invoice_Detail_WebApi]
})
export class Invoice_DetailService {
  constructor(private api: Invoice_Detail_WebApi) { }

  getInvoice_Details(invoice_Id: number): Observable<Invoice_Detail_Model[]>{
    return this.api.By_Invoice_Id(invoice_Id).pipe(
      tap(data => console.log(data)),
      catchError(this.handleError<any>('getInvoicesDetails'))
    );
  }

  getInvoice_Details_Additional_Charges(invoice_Id: number | undefined): Observable<Invoice_Detail_Model[]> {
    return this.api.Additional_Charges_By_Invoice_Id(invoice_Id).pipe(
      tap(data => console.log(data)),
      catchError(this.handleError<any>('getInvoicesDetails'))
    );
  }

  private handleError<T>(operation = 'operation', result?: T) {
    return (error: any): Observable<T> => {
      console.error(error);
      return of(result as T);
    };
  }

  save(invoice_Detail_Model: Invoice_Detail_Model) {
    return this.api.Save(invoice_Detail_Model).pipe(
      tap(data => console.log(data)),
      catchError(this.handleError<any>('save'))
    );
  }

  delete(invoice_Detail_Model: Invoice_Detail_Model) {
    return this.api.Delete(invoice_Detail_Model).pipe(
      tap(data => console.log(data)),
      catchError(this.handleError<any>('save'))
    );
  }
}
