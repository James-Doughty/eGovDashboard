/*
* @ngdoc function
* @name Profile_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { Profile_Request_Model } from "../../Model/Base/Profile_Request_Model";
import { Action_Result_Model } from "../../Model/Base/Action_Result_Model";
import { Profile_Payment_Request_Model } from "../../Model/Base/Profile_Payment_Request_Model";

@NgModule()
export class Profile_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	Store(profile_Request: Profile_Request_Model)
	{
		let __url = '/api/Profile/Store'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Action_Result_Model>(__url, profile_Request, {headers: __headers, params: __urlparams});
	}

	UnStore(profileId?: string, accountId?: number)
	{
		let __url = '/api/Profile/UnStore'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(profileId !== null && typeof profileId !== 'undefined')
		{
			__urlparams = __urlparams.append('profileId', profileId.toString());
		}
		if(accountId !== null && typeof accountId !== 'undefined')
		{
			__urlparams = __urlparams.append('accountId', accountId.toString());
		}
	
		return this.__httpClient.post<Action_Result_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	Make_Payment(profile_Request: Profile_Payment_Request_Model)
	{
		let __url = '/api/Profile/Make_Payment'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Action_Result_Model>(__url, profile_Request, {headers: __headers, params: __urlparams});
	}

}
