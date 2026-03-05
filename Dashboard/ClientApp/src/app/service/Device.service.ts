import { Injectable, NgModule } from "@angular/core";
import { Observable, catchError, of } from "rxjs";
import { Device_Model } from "../Model/Base/Device_Model";
import { Device_WebApi } from "../WebApi/Base/Device_WebApi";
import { Action_Result_Model } from "../Model/Base/Action_Result_Model";
import { Device_Session_Model } from "../Model/Base/Device_Session_Model";
import { Device_Ping_Model } from "../Model/Base/Device_Ping_Model";
import { Device_Read_Card_Model } from "../Model/Base/Device_Read_Card_Model";
import { Device_Terminal_Detail_Model } from "../Model/Base/Device_Terminal_Detail_Model";
import { Device_Card_Read_Model } from "../Model/Base/Device_Card_Read_Model";
import { Device_Confirmation_Read_Model } from "../Model/Base/Device_Confirmation_Read_Model";
import { Device_Input_Read_Model } from "../Model/Base/Device_Input_Read_Model";
import { Device_Manual_Read_Model } from "../Model/Base/Device_Manual_Read_Model";
import { Device_Read_Manual_Model } from "../Model/Base/Device_Read_Manual_Model";
import { Device_Disconnect_Model } from "../Model/Base/Device_Disconnect_Model";
import { Device_Display_Model } from "../Model/Base/Device_Display_Model";
import { Device_Clear_Display_Model } from "../Model/Base/Device_Clear_Display_Model";
import { Device_Read_Confirmation_Model } from "../Model/Base/Device_Read_Confirmation_Model";
import { Device_Read_Input_Model } from "../Model/Base/Device_Read_Input_Model";
import { Device_Cancel_Model } from "../Model/Base/Device_Cancel_Model";
import { Device_Pinged_Model } from "../Model/Base/Device_Pinged_Model";

@Injectable({
  providedIn: 'root',
})
@NgModule({
  providers: [Device_WebApi]
})
export class DeviceService {

  constructor(private deviceWebApi: Device_WebApi) {
  }

  // Method to fetch a device by its ID
  by_Id = (id: number): Observable<Device_Model> => {
    // Call the device web API to fetch device by ID
    return this.deviceWebApi.By_Id(id).pipe(
      catchError(this.handleError<Device_Model>('fetching device by ID'))
    );
  }


  // Method to save a device
  save = (__data: Device_Model): Observable<Action_Result_Model> => {
    // Call the device web API to save the device
    return this.deviceWebApi.Save(__data).pipe(
      catchError(this.handleError<any>('saving device'))
    );
  }

  // Method to delete a device
  delete = (id: number): Observable<Action_Result_Model> => {
    // Call the device web API to delete the device
    return this.deviceWebApi.Delete(id).pipe(
      catchError(this.handleError<any>('deleting device'))
    );
  }

  // Method to find the devices
  findDevices = (id: number): Observable<Array<Device_Model>> => {
    // Call the device web API to find the devices
    return this.deviceWebApi.Find_Devices(id).pipe(
      catchError(this.handleError<any>('finding devices'))
    );
  }

  // Method to connect to a device
  connect = (hsn: string): Observable<Device_Session_Model> => {
    // Call the device web API to delete the device
    return this.deviceWebApi.Connect(hsn).pipe(
      catchError(this.handleError<any>('connecting to a device'))
    );
  }

  // Method to connect to a device
  disconnect = (device_Disconnect: Device_Disconnect_Model): Observable<boolean> => {
    // Call the device web API to delete the device
    return this.deviceWebApi.Disconnect(device_Disconnect).pipe(
      catchError(this.handleError<any>('connecting to a device'))
    );
  }

  // Method to connect to a device
  ping = (device_ping: Device_Ping_Model): Observable<Device_Pinged_Model> => {
    // Call the device web API to delete the device
    return this.deviceWebApi.Ping(device_ping).pipe(
      catchError(this.handleError<any>('connecting to a device'))
    );
  }

  // Method to connect to a device
  terminalDetails = (hsn?: string): Observable<Device_Terminal_Detail_Model> => {
    // Call the device web API to delete the device
    return this.deviceWebApi.TerminalDetails(hsn).pipe(
      catchError(this.handleError<any>('connecting to a device'))
    );
  }

  // Method to connect to a device
  display = (device_Display: Device_Display_Model): Observable<boolean> => {
    // Call the device web API to delete the device
    return this.deviceWebApi.Display(device_Display).pipe(
      catchError(this.handleError<any>('connecting to a device'))
    );
  }

  // Method to connect to a device
  clearDisplay = (device_Clear_Display: Device_Clear_Display_Model): Observable<boolean> => {
    // Call the device web API to delete the device
    return this.deviceWebApi.Clear_Display(device_Clear_Display).pipe(
      catchError(this.handleError<any>('connecting to a device'))
    );
  }

  // Method to connect to a device
  readCard = (device_Read_Card: Device_Read_Card_Model): Observable<Device_Card_Read_Model> => {
    // Call the device web API to delete the device
    return this.deviceWebApi.Read_Card(device_Read_Card).pipe(
      catchError(this.handleError<any>('connecting to a device'))
    );
  }

  // Method to connect to a device
  readConfirmation = (device_Read_Confirmation: Device_Read_Confirmation_Model): Observable<Device_Confirmation_Read_Model> => {
    // Call the device web API to delete the device
    return this.deviceWebApi.Read_Confirmation(device_Read_Confirmation).pipe(
      catchError(this.handleError<any>('connecting to a device'))
    );
  }

  // Method to connect to a device
  readInput = (device_Read_Input: Device_Read_Input_Model): Observable<Device_Input_Read_Model> => {
    // Call the device web API to delete the device
    return this.deviceWebApi.Read_Input(device_Read_Input).pipe(
      catchError(this.handleError<any>('connecting to a device'))
    );
  }

  // Method to connect to a device
  readManual = (device_Read_Manual: Device_Read_Manual_Model): Observable<Device_Manual_Read_Model> => {
    // Call the device web API to delete the device
    return this.deviceWebApi.Read_Manual(device_Read_Manual).pipe(
      catchError(this.handleError<any>('connecting to a device'))
    );
  }

  // Method to connect to a device
  cancel = (device_Cancel: Device_Cancel_Model): Observable<boolean> => {
    // Call the device web API to delete the device
    return this.deviceWebApi.Cancel(device_Cancel).pipe(
      catchError(this.handleError<any>('connecting to a device'))
    );
  }

  // Error handling method
  private handleError<T>(operation = 'operation', result?: T) {
    return (error: any): Observable<T> => {
      console.error(`${operation} failed:`, error);
      // Return an observable with a default result or re-throw the error
      return of(result as T);
    };
  }
}
