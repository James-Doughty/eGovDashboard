import { Injectable, NgModule } from "@angular/core";
import { catchError, Observable, of, tap } from "rxjs";
import { Profile_WebApi } from "../WebApi/Base/Profile_WebApi";
import { Profile_Details_WebApi } from "../WebApi/Base/Profile_Details_WebApi";
import { Grid_Profile_WebApi } from "../WebApi/Base/Grid_Profile_WebApi";
import { ePay_WebApi } from "../WebApi/Base/ePay_WebApi";
import { Profile_Request_Model } from "../Model/Base/Profile_Request_Model";
import { Profile_Payment_Merchant_Terminal_Model } from "../Model/Base/Profile_Payment_Merchant_Terminal_Model";
import { Profile_Payment_Request_Model } from "../Model/Base/Profile_Payment_Request_Model";

@NgModule({
  imports: [Profile_WebApi, Grid_Profile_WebApi, Profile_Details_WebApi, ePay_WebApi],
  providers: [Profile_WebApi, Grid_Profile_WebApi, Profile_Details_WebApi, ePay_WebApi]
})
export class ProfileService {

  constructor(private profile_WebApi: Profile_WebApi, private grid_Profile_WebApi: Grid_Profile_WebApi,
    private profile_Details_WebApi: Profile_Details_WebApi, private ePay_WebApi: ePay_WebApi) {

  }

  public UnStore = (profileId?: string, accountId?: number) => {
    return this.profile_WebApi.UnStore(profileId, accountId);
  }

  public Store = (profile_Request: Profile_Request_Model) => {
    return this.profile_WebApi.Store(profile_Request);
  }

  public Search = (first_Name?: string, last_Name?: string, profileId?: string, user_Id?: number) => {
    return this.grid_Profile_WebApi.Search(first_Name, last_Name, profileId, user_Id);
  }

  public By_Profile_Id(profileId?: string) {
    return this.profile_Details_WebApi.By_Profile_Id(profileId);
  }

  public Generate_ePay_Link(returnPage?: string, page?: string, profileId?: string, merchants_terminals?: Array<Profile_Payment_Merchant_Terminal_Model>) {
    return this.ePay_WebApi.Generate_ePay_Link({
      merchants_Terminals: merchants_terminals,
      page: page,
      profile_Id: profileId,
      return_Page: returnPage
    });
  }

  public Process_Profile(id?: string) {
    return this.ePay_WebApi.Process_Profile(id);
  }

  public Make_Payment(profile_Request: Profile_Payment_Request_Model) {
    return this.profile_WebApi.Make_Payment(profile_Request);
  }

}
