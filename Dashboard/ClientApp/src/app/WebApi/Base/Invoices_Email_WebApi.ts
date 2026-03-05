/*
* @ngdoc function
* @name Invoices_Email_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { Invoices_Email_Model } from "../../Model/Base/Invoices_Email_Model";

@NgModule()
export class Invoices_Email_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	By_Year_Month(billing_Year?: number, billing_Month?: number)
	{
		let __url = '/api/Invoices_Email/By_Year_Month'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(billing_Year !== null && typeof billing_Year !== 'undefined')
		{
			__urlparams = __urlparams.append('billing_Year', billing_Year.toString());
		}
		if(billing_Month !== null && typeof billing_Month !== 'undefined')
		{
			__urlparams = __urlparams.append('billing_Month', billing_Month.toString());
		}
	
		return this.__httpClient.post<Array<Invoices_Email_Model>>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	Save(invoices_Emails?: Array<Invoices_Email_Model>)
	{
		let __url = '/api/Invoices_Email/Save'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Array<Invoices_Email_Model>>(__url, invoices_Emails, {headers: __headers, params: __urlparams});
	}

}
