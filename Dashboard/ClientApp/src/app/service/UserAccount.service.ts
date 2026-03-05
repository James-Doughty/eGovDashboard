import { Injectable, NgModule } from "@angular/core";
import { GridUser_Search_Model } from "../Model/Base/GridUser_Search_Model";
import { User_Account_Model } from "../Model/Base/User_Account_Model";
import { GridUser_WebApi } from "../WebApi/Base/GridUser_WebApi";
import { User_Account_WebApi } from "../WebApi/Base/User_Account_WebApi";
import { AuthService } from "./Auth.service";
import { GoogleRecaptchaService } from "./GoogleRecaptcha";
import { Observable, of, switchMap, tap } from "rxjs";
import { Contact_Type_Model } from "../Model/Base/Contact_Type_Model";
import { Contact_Type_WebApi } from "../WebApi/Base/Contact_Type_WebApi";

@NgModule({
  providers: [GridUser_WebApi, User_Account_WebApi, Contact_Type_WebApi]
})
export class UserAccountService {
  constructor(
    private user_account_WebApi: User_Account_WebApi,
    private contact_type_WebApi: Contact_Type_WebApi,
    private gridUser_WebApi: GridUser_WebApi,
    private authService: AuthService,
    private googleRecaptchaService: GoogleRecaptchaService  ) {
  }

  current() {
    return this.user_account_WebApi.Current();
  }

  update_Password(password: string) {
    return this.user_account_WebApi.Update_Password(password);
  }

  by_Id(user_Account: User_Account_Model) {
    return this.user_account_WebApi.By_Id(user_Account);
  }

  save(user_Account: User_Account_Model) {
    return this.user_account_WebApi.Save(user_Account);
  }

  sign_Up(user_Account: User_Account_Model) {
    // Reset access token and reCAPTCHA token
    this.authService.access_token = null;
    this.authService.googleReCaptchaToken = null;
    // Execute reCAPTCHA and proceed with login validation
    return this.googleRecaptchaService.execute('sign_up').pipe(
      switchMap((value: string) => {
        // Store reCAPTCHA token
        this.authService.googleReCaptchaToken = value;
        return this.user_account_WebApi.Sign_Up(user_Account);
      })
    );    
  }

  resetAccount(id: number) {
    return this.user_account_WebApi.Reset_Password({
      id: id,
      message: null
    });
  }

  search(gridUser_Search: GridUser_Search_Model) {
    return this.gridUser_WebApi.Search(gridUser_Search);
  }

  private cache: Contact_Type_Model[] | null = null;

  contact_Types(): Observable<Contact_Type_Model[]> {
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
          return this.contact_type_WebApi.List().pipe(
            tap((data) => (this.cache = data))
          );
        })
      );
    }
  }
}
