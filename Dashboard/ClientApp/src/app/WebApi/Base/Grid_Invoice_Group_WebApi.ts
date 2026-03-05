/*
* @ngdoc function
* @name Grid_Invoice_Group_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { Grid_Invoice_Group_Model } from "../../Model/Base/Grid_Invoice_Group_Model";

@NgModule()
export class Grid_Invoice_Group_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	grid_Invoice_Group(name?: string, invoice_Group_Id?: number)
	{
		let __url = '/api/Grid_Invoice_Group/grid_Invoice_Group'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(name !== null && typeof name !== 'undefined')
		{
			__urlparams = __urlparams.append('name', name.toString());
		}
		if(invoice_Group_Id !== null && typeof invoice_Group_Id !== 'undefined')
		{
			__urlparams = __urlparams.append('invoice_Group_Id', invoice_Group_Id.toString());
		}
	
		return this.__httpClient.post<Array<Grid_Invoice_Group_Model>>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

}
