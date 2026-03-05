/*
* @ngdoc function
* @name Notification_Terminals_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { Notification_Terminals_Model } from "../../Model/Base/Notification_Terminals_Model";
import { Action_Result_Model } from "../../Model/Base/Action_Result_Model";

@NgModule()
export class Notification_Terminals_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	By_Id(id?: number)
	{
		let __url = '/api/Notification_Terminals/By_Id'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(id !== null && typeof id !== 'undefined')
		{
			__urlparams = __urlparams.append('id', id.toString());
		}
	
		return this.__httpClient.post<Notification_Terminals_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	By_User_Id()
	{
		let __url = '/api/Notification_Terminals/By_User_Id'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Array<Notification_Terminals_Model>>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	Save(__data: Notification_Terminals_Model)
	{
		let __url = '/api/Notification_Terminals/Save'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Action_Result_Model>(__url, __data, {headers: __headers, params: __urlparams});
	}

	Delete(id?: number)
	{
		let __url = '/api/Notification_Terminals/Delete'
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

}
