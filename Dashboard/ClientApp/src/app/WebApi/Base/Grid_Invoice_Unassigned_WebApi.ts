/*
* @ngdoc function
* @name Grid_Invoice_Unassigned_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { Grid_Invoice_Unassigned_Model } from "../../Model/Base/Grid_Invoice_Unassigned_Model";

@NgModule()
export class Grid_Invoice_Unassigned_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	grid_Invoice_Unassigned()
	{
		let __url = '/api/Grid_Invoice_Unassigned/grid_Invoice_Unassigned'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Array<Grid_Invoice_Unassigned_Model>>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

}
