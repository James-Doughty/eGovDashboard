import { Injectable, NgModule } from "@angular/core";
import { catchError, Observable, of, tap } from "rxjs";
import { Iotp_Country_WebApi } from "../WebApi/Base/Iotp_Country_WebApi";
import { Iotp_Country_Model } from "../Model/Base/Iotp_Country_Model";

@Injectable({
  providedIn: 'root',
})
@NgModule({
  providers: [Iotp_Country_WebApi]
})
export class Iotp_CountryService {
  private countries: Array<Iotp_Country_Model> = [];
  private isDataFetched: boolean = false;

  constructor(private api: Iotp_Country_WebApi) { }

  getList(): Observable<Array<Iotp_Country_Model>> {
    if (this.isDataFetched) {
      return of(this.countries);
    } else {
      return this.api.List().pipe(
        tap(data => {
          console.log(data);
          this.countries = data;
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
