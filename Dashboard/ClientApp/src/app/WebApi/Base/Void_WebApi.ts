/*
* @ngdoc function
* @name Void_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { VoidRequest_Model } from "../../Model/Base/VoidRequest_Model";
import { VoidResponse_Model } from "../../Model/Base/VoidResponse_Model";
import { VoidCancelRequest_Model } from "../../Model/Base/VoidCancelRequest_Model";

@NgModule()
export class Void_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	Process(request: VoidRequest_Model)
	{
		let __url = '/api/Void/Process'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<VoidResponse_Model>(__url, request, {headers: __headers, params: __urlparams});
	}

	Cancel(request: VoidCancelRequest_Model)
	{
		let __url = '/api/Void/Cancel'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<VoidResponse_Model>(__url, request, {headers: __headers, params: __urlparams});
	}

}
