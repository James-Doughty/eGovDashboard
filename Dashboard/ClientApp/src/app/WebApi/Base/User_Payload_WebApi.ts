/*
* @ngdoc function
* @name User_Payload_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { UserAccess_Payload_Model } from "../../Model/Base/UserAccess_Payload_Model";
import { UserNavigationBar_Model } from "../../Model/Base/UserNavigationBar_Model";
import { Action_Result_Model } from "../../Model/Base/Action_Result_Model";

@NgModule()
export class User_Payload_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	GetUser()
	{
		let __url = '/api/User_Payload/GetUser'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<UserAccess_Payload_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	Save(userNavigationBar: UserNavigationBar_Model)
	{
		let __url = '/api/User_Payload/Save'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Action_Result_Model>(__url, userNavigationBar, {headers: __headers, params: __urlparams});
	}

}
