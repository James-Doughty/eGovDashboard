/*
* @ngdoc function
* @name Invoice_Group_Detail_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { Invoice_Group_Detail_Model } from "../../Model/Base/Invoice_Group_Detail_Model";
import { Action_Result_Model } from "../../Model/Base/Action_Result_Model";

@NgModule()
export class Invoice_Group_Detail_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	By_Group_Id(invoice_Group_Id?: number)
	{
		let __url = '/api/Invoice_Group_Detail/By_Group_Id'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(invoice_Group_Id !== null && typeof invoice_Group_Id !== 'undefined')
		{
			__urlparams = __urlparams.append('invoice_Group_Id', invoice_Group_Id.toString());
		}
	
		return this.__httpClient.post<Invoice_Group_Detail_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	Save(__data: Invoice_Group_Detail_Model)
	{
		let __url = '/api/Invoice_Group_Detail/Save'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Action_Result_Model>(__url, __data, {headers: __headers, params: __urlparams});
	}

}
