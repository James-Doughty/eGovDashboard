/*
* @ngdoc function
* @name ePay_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { Action_Result_Model } from "../../Model/Base/Action_Result_Model";
import { Profile_Payment_Model } from "../../Model/Base/Profile_Payment_Model";

@NgModule()
export class ePay_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	Process_Profile(id?: string)
	{
		let __url = '/api/ePay/Process_Profile'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(id !== null && typeof id !== 'undefined')
		{
			__urlparams = __urlparams.append('id', id.toString());
		}
	
		return this.__httpClient.post<Action_Result_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	Generate_ePay_Link(profilePayment: Profile_Payment_Model)
	{
		let __url = '/api/ePay/Generate_ePay_Link'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Action_Result_Model>(__url, profilePayment, {headers: __headers, params: __urlparams});
	}

}
