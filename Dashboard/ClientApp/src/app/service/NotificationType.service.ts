import { Injectable, NgModule } from "@angular/core";
import { catchError, Observable, of, tap } from "rxjs";
import { Notification_Type_Model } from "../Model/Base/Notification_Type_Model";
import { Notification_Type_WebApi } from "../WebApi/Base/Notification_Type_WebApi";
import { DynamicConfiguration } from "./DynamicConfiguration.service";
import { Notification_Terminals_Model } from "../Model/Base/Notification_Terminals_Model";

@NgModule({
  providers: [Notification_Type_WebApi, DynamicConfiguration]
})
export class NotificationTypeService {
  private _notificationTypes: Array<Notification_Type_Model> = [];
  private isDataLoaded = false; // Add a flag to check if data is already loaded

  constructor(private notificationTypeWebApi: Notification_Type_WebApi,
    private dynamicConfiguration: DynamicConfiguration) {
  }

  notificationTypes = (reload: boolean | null | undefined = null): Observable<Array<Notification_Type_Model>> => {
    if (reload) {
      this.isDataLoaded = false;
    }
    if (this.isDataLoaded) {
      // Data is already loaded, return it as an Observable
      return of(this._notificationTypes);
    } else {
      // Data is not loaded, fetch it from the web API
      return this.notificationTypeWebApi.List().pipe(
        tap((results) => {
          this._notificationTypes = results;
          this.isDataLoaded = true;
        }),
        catchError((error) => {
          console.error("Error fetching notification types:", error);
          // Handle the error, e.g., return a default value or re-throw the error
          return of([]); // Return an empty array for simplicity; adapt to your use case
        })
      );
    }
  }

  convertNotificationToNotificationType(notification: Notification_Terminals_Model, notification_type: Notification_Type_Model): Notification_Type_Model | null | undefined {
    if (notification_type.configuration) {
      const configuration = this.dynamicConfiguration.mergeDefaults(JSON.parse(notification_type.configuration),
        notification.configuration ? JSON.parse(notification.configuration) : {});

      console.log('configuration', configuration);
      return configuration;
    }
    return null;
  }

  convertNotificationTypeToNotification(notification_type: any): Notification_Type_Model | null | undefined {
    if (notification_type) {
      return this.dynamicConfiguration.mergeLayouts(notification_type);
    }
    return null;
    //if (notification_type.configuration) {
    //  var obj = this.dynamicConfiguration.mergeLayouts(notification_type.configuration);

    //  const configuration = JSON.stringify(obj);
    //  console.log('convertNotificationTypeToNotification', configuration);
    //  return {
    //    configuration: configuration,
    //    id: notification_type.id,
    //    type: notification_type.type
    //  };
    //}
    //return null;
  }
}
