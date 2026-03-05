/*
* @ngdoc function
* @name Dispute_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { DisputeRequests_Model } from "../../Model/Base/DisputeRequests_Model";
import { DisputeResponse_Model } from "../../Model/Base/DisputeResponse_Model";
import { DisputeCancelRequest_Model } from "../../Model/Base/DisputeCancelRequest_Model";

@NgModule()
export class Dispute_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	Process(request: DisputeRequests_Model)
	{
		let __url = '/api/Dispute/Process'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<DisputeResponse_Model>(__url, request, {headers: __headers, params: __urlparams});
	}

	Cancel(request: DisputeCancelRequest_Model)
	{
		let __url = '/api/Dispute/Cancel'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<DisputeResponse_Model>(__url, request, {headers: __headers, params: __urlparams});
	}

}
