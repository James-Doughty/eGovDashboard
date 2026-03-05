/*
* @ngdoc function
* @name User_Account_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { User_Account_Model } from "../../Model/Base/User_Account_Model";
import { Action_Result_Model } from "../../Model/Base/Action_Result_Model";
import { Password_Reset_Model } from "../../Model/Base/Password_Reset_Model";

@NgModule()
export class User_Account_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	Current()
	{
		let __url = '/api/User_Account/Current'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<User_Account_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	Sign_Up(user_Account: User_Account_Model)
	{
		let __url = '/api/User_Account/Sign_Up'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Action_Result_Model>(__url, user_Account, {headers: __headers, params: __urlparams});
	}

	By_Id(user_Account: User_Account_Model)
	{
		let __url = '/api/User_Account/By_Id'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<User_Account_Model>(__url, user_Account, {headers: __headers, params: __urlparams});
	}

	Update_Password(password?: string)
	{
		let __url = '/api/User_Account/Update_Password'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(password !== null && typeof password !== 'undefined')
		{
			__urlparams = __urlparams.append('password', password.toString());
		}
	
		return this.__httpClient.post<Action_Result_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	Save(user_Account: User_Account_Model)
	{
		let __url = '/api/User_Account/Save'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Action_Result_Model>(__url, user_Account, {headers: __headers, params: __urlparams});
	}

	Reset_Password(user_Account: Password_Reset_Model)
	{
		let __url = '/api/User_Account/Reset_Password'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Action_Result_Model>(__url, user_Account, {headers: __headers, params: __urlparams});
	}

}
