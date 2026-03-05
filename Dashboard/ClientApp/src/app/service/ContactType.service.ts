import { Injectable, NgModule } from "@angular/core";
import { Contact_Type_WebApi } from "../WebApi/Base/Contact_Type_WebApi";
import { Observable, of, shareReplay, switchMap, tap } from "rxjs";
import { Contact_Type_Model } from "../Model/Base/Contact_Type_Model";
import { AuthService } from "./Auth.service";
import { GoogleRecaptchaService } from "./GoogleRecaptcha";

@Injectable({
  providedIn: 'root',
})
@NgModule({
  providers: [Contact_Type_WebApi]
})
export class ContactTypeService {
  private cache: Contact_Type_Model[] | null = null;

  constructor(private contactTypeWebApi: Contact_Type_WebApi) { }

  list(): Observable<Array<Contact_Type_Model>> {
    console.log('is cached', this.cache);
    if (this.cache) {
      return of(this.cache);
    } else {
          return this.contactTypeWebApi.List().pipe(
            tap((data) => (this.cache = data))
          );
    }
  }
}
