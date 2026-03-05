/*
* @ngdoc function
* @name Dashboard_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { Dashboard_Model } from "../../Model/Base/Dashboard_Model";

@NgModule()
export class Dashboard_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	User()
	{
		let __url = '/api/Dashboard/User'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Dashboard_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

}
