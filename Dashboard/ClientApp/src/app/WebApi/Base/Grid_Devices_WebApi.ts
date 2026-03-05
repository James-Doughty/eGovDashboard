/*
* @ngdoc function
* @name Grid_Devices_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { Grid_Devices_Model } from "../../Model/Base/Grid_Devices_Model";

@NgModule()
export class Grid_Devices_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	grid_Devices(hsn?: string, referenceName?: string, accountTypeId?: number)
	{
		let __url = '/api/Grid_Devices/grid_Devices'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(hsn !== null && typeof hsn !== 'undefined')
		{
			__urlparams = __urlparams.append('hsn', hsn.toString());
		}
		if(referenceName !== null && typeof referenceName !== 'undefined')
		{
			__urlparams = __urlparams.append('referenceName', referenceName.toString());
		}
		if(accountTypeId !== null && typeof accountTypeId !== 'undefined')
		{
			__urlparams = __urlparams.append('accountTypeId', accountTypeId.toString());
		}
	
		return this.__httpClient.post<Array<Grid_Devices_Model>>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

}
