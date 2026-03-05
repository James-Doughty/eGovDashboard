/*
* @ngdoc function
* @name Configuration_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { Configuration_Model } from "../../Model/Base/Configuration_Model";
import { Default_Service_Fee_Model } from "../../Model/Base/Default_Service_Fee_Model";
import { Inactivity_Timeout_Model } from "../../Model/Base/Inactivity_Timeout_Model";

@NgModule()
export class Configuration_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	Report_Render()
	{
		let __url = '/api/Configuration/Report_Render'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Configuration_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	Report_Viewer()
	{
		let __url = '/api/Configuration/Report_Viewer'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Configuration_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	Default_Service_Fee()
	{
		let __url = '/api/Configuration/Default_Service_Fee'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Default_Service_Fee_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	Inactivity_Timeout()
	{
		let __url = '/api/Configuration/Inactivity_Timeout'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Inactivity_Timeout_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

}
