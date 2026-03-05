/*
* @ngdoc function
* @name NewAccount_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { UserToken_Model } from "../../Model/Base/UserToken_Model";
import { New_User_Account_Model } from "../../Model/Base/New_User_Account_Model";
import { Action_Result_Model } from "../../Model/Base/Action_Result_Model";

@NgModule()
export class NewAccount_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	ValidateToken(token?: string)
	{
		let __url = '/api/NewAccount/ValidateToken'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(token !== null && typeof token !== 'undefined')
		{
			__urlparams = __urlparams.append('token', token.toString());
		}
	
		return this.__httpClient.post<UserToken_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	Get_User()
	{
		let __url = '/api/NewAccount/Get_User'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<New_User_Account_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	Save(newUserAccount: New_User_Account_Model)
	{
		let __url = '/api/NewAccount/Save'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Action_Result_Model>(__url, newUserAccount, {headers: __headers, params: __urlparams});
	}

}
