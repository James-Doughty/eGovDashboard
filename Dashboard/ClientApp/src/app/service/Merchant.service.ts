import { Injectable, NgModule } from "@angular/core";
import { Merchant_Model } from "../Model/Base/Merchant_Model";
import { Merchant_WebApi } from "../WebApi/Base/Merchant_WebApi";
import { Observable, of, switchMap, tap } from "rxjs";
import { AuthService } from "./Auth.service";
import { GoogleRecaptchaService } from "./GoogleRecaptcha";

@NgModule({
  imports: [Merchant_WebApi]
})
export class MerchantService {
  private cache: Merchant_Model[] | null = null;

  constructor(private merchant_WebApi: Merchant_WebApi,
    private authService: AuthService,
    private googleRecaptchaService: GoogleRecaptchaService) { }

  by_Id(id: number): Observable<Merchant_Model> {
    return this.merchant_WebApi.By_Id(id);
  }

  by_User_Id() {
    return this.merchant_WebApi.By_User_Id();
  }

  save(__data: Merchant_Model) {
    return this.merchant_WebApi.Save(__data);
  }

  by_Mid(mid: string) {
    return this.merchant_WebApi.By_MID(mid);
  }

  list(): Observable<Merchant_Model[]> {
    console.log('is cached', this.cache);
    if (this.cache) {
      return of(this.cache);
    } else {
      // Reset access token and reCAPTCHA token
      this.authService.access_token = null;
      this.authService.googleReCaptchaToken = null;
      // Execute reCAPTCHA and proceed with login validation
      return this.googleRecaptchaService.execute('sign_up').pipe(
        switchMap((value: string) => {
          // Store reCAPTCHA token
          this.authService.googleReCaptchaToken = value;
          return this.merchant_WebApi.List().pipe(
            tap((data) => (this.cache = data))
          );
        })
      );
    }
  }

  // Optional: Invalidate cache if necessary
  invalidateCache(): void {
    this.cache = null;
  }
}
