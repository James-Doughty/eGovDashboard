/*
* @ngdoc function
* @name Login_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { Forms_Login_Model } from "../../Model/Base/Forms_Login_Model";
import { UserToken_Model } from "../../Model/Base/UserToken_Model";
import { Google_Login_Model } from "../../Model/Base/Google_Login_Model";

@NgModule()
export class Login_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	ValidateForms(login: Forms_Login_Model)
	{
		let __url = '/api/Login/ValidateForms'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<UserToken_Model>(__url, login, {headers: __headers, params: __urlparams});
	}

	ValidateAzure()
	{
		let __url = '/api/Login/ValidateAzure'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<UserToken_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	ValidateGoogle(login: Google_Login_Model)
	{
		let __url = '/api/Login/ValidateGoogle'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<UserToken_Model>(__url, login, {headers: __headers, params: __urlparams});
	}

}
