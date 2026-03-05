/*
* @ngdoc function
* @name Invoice_Charge_Type_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { Invoice_Charge_Type_Model } from "../../Model/Base/Invoice_Charge_Type_Model";

@NgModule()
export class Invoice_Charge_Type_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	List()
	{
		let __url = '/api/Invoice_Charge_Type/List'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Array<Invoice_Charge_Type_Model>>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

}
