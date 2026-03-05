/*
* @ngdoc function
* @name PasswordReset_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { UserToken_Model } from "../../Model/Base/UserToken_Model";

@NgModule()
export class PasswordReset_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	InvalidateToken(token?: string)
	{
		let __url = '/api/PasswordReset/InvalidateToken'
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

	ValidateToken(token?: string)
	{
		let __url = '/api/PasswordReset/ValidateToken'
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

	Password_Used_Before(password?: string)
	{
		let __url = '/api/PasswordReset/Password_Used_Before'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(password !== null && typeof password !== 'undefined')
		{
			__urlparams = __urlparams.append('password', password.toString());
		}
	
		return this.__httpClient.post<boolean>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	Reset(account?: string)
	{
		let __url = '/api/PasswordReset/Reset'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(account !== null && typeof account !== 'undefined')
		{
			__urlparams = __urlparams.append('account', account.toString());
		}
	
		return this.__httpClient.post<UserToken_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	Update_Password(new_password?: string)
	{
		let __url = '/api/PasswordReset/Update_Password'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(new_password !== null && typeof new_password !== 'undefined')
		{
			__urlparams = __urlparams.append('new_password', new_password.toString());
		}
	
		return this.__httpClient.post<UserToken_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

}
