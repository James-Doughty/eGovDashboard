import { Injectable, NgModule } from "@angular/core";
import { catchError, Observable, of, tap } from "rxjs";
import { Notification_Terminals_Model } from "../Model/Base/Notification_Terminals_Model";
import { Notification_Terminals_WebApi } from "../WebApi/Base/Notification_Terminals_WebApi";
import { DynamicConfiguration } from "./DynamicConfiguration.service";
import { Action_Result_Model } from "../Model/Base/Action_Result_Model";

@NgModule({
  providers: [Notification_Terminals_WebApi, DynamicConfiguration]
})
export class Notification_Terminals {
  constructor(private notification_Terminals_WebApi: Notification_Terminals_WebApi) {
  }

  by_Id(id: number): Observable<Notification_Terminals_Model> {
    return this.notification_Terminals_WebApi.By_Id(id);
  }

  by_User_Id(): Observable<Array<Notification_Terminals_Model>> {
    return this.notification_Terminals_WebApi.By_User_Id();
  }

  save(data: Notification_Terminals_Model): Observable<Action_Result_Model> {
    return this.notification_Terminals_WebApi.Save(data);
  }

  delete(id: number): Observable<Action_Result_Model> {
    return this.notification_Terminals_WebApi.Delete(id);
  }

}
