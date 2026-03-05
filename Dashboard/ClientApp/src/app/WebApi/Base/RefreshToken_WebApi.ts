/*
* @ngdoc function
* @name RefreshToken_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { UserToken_Model } from "../../Model/Base/UserToken_Model";

@NgModule()
export class RefreshToken_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	Generate()
	{
		let __url = '/api/RefreshToken/Generate'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<UserToken_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

}
