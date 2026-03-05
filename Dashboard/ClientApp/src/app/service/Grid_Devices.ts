import { Injectable, NgModule } from "@angular/core";
import { catchError, Observable, of, tap } from "rxjs";
import { Grid_Devices_Model } from "../Model/Base/Grid_Devices_Model";
import { Grid_Devices_WebApi } from "../WebApi/Base/Grid_Devices_WebApi";
import { Processor_Model } from "../Model/Base/Processor_Model";

@Injectable({
  providedIn: 'root',
})
@NgModule({
  providers: [Grid_Devices_WebApi]
})
export class Grid_DevicesService {

  constructor(private gridDevicesWebApi: Grid_Devices_WebApi) {
  }

  devices = (hsn?: string | undefined, referenceName?: string | undefined, accountTypeId?: number | undefined): Observable<Array<Grid_Devices_Model>> => {
      // Data is not loaded, fetch it from the web API
      return this.gridDevicesWebApi.grid_Devices(hsn, referenceName, accountTypeId);
  }
}
