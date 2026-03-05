/*
* @ngdoc function
* @name Terminal_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { Terminal_Model } from "../../Model/Base/Terminal_Model";
import { Action_Result_Model } from "../../Model/Base/Action_Result_Model";

@NgModule()
export class Terminal_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	By_Id(id?: number)
	{
		let __url = '/api/Terminal/By_Id'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(id !== null && typeof id !== 'undefined')
		{
			__urlparams = __urlparams.append('id', id.toString());
		}
	
		return this.__httpClient.post<Terminal_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	By_Merchant_Id(merchant_Id?: number)
	{
		let __url = '/api/Terminal/By_Merchant_Id'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(merchant_Id !== null && typeof merchant_Id !== 'undefined')
		{
			__urlparams = __urlparams.append('merchant_Id', merchant_Id.toString());
		}
	
		return this.__httpClient.post<Array<Terminal_Model>>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	By_TID(tid?: string)
	{
		let __url = '/api/Terminal/By_TID'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(tid !== null && typeof tid !== 'undefined')
		{
			__urlparams = __urlparams.append('tid', tid.toString());
		}
	
		return this.__httpClient.post<Terminal_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	List()
	{
		let __url = '/api/Terminal/List'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Array<Terminal_Model>>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	Save(__data: Terminal_Model)
	{
		let __url = '/api/Terminal/Save'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Action_Result_Model>(__url, __data, {headers: __headers, params: __urlparams});
	}

}
