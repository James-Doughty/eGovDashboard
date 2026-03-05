/*
* @ngdoc function
* @name Merchant_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { Merchant_Model } from "../../Model/Base/Merchant_Model";
import { Action_Result_Model } from "../../Model/Base/Action_Result_Model";

@NgModule()
export class Merchant_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	By_Id(id?: number)
	{
		let __url = '/api/Merchant/By_Id'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(id !== null && typeof id !== 'undefined')
		{
			__urlparams = __urlparams.append('id', id.toString());
		}
	
		return this.__httpClient.post<Merchant_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	By_MID(mid?: string)
	{
		let __url = '/api/Merchant/By_MID'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(mid !== null && typeof mid !== 'undefined')
		{
			__urlparams = __urlparams.append('mid', mid.toString());
		}
	
		return this.__httpClient.post<Merchant_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	List()
	{
		let __url = '/api/Merchant/List'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Array<Merchant_Model>>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	Save(__data: Merchant_Model)
	{
		let __url = '/api/Merchant/Save'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Action_Result_Model>(__url, __data, {headers: __headers, params: __urlparams});
	}

	By_User_Id()
	{
		let __url = '/api/Merchant/By_User_Id'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Array<Merchant_Model>>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

}
