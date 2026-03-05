/*
* @ngdoc function
* @name Refund_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { RefundRequests_Model } from "../../Model/Base/RefundRequests_Model";
import { RefundResponses_Model } from "../../Model/Base/RefundResponses_Model";
import { RefundCancelRequest_Model } from "../../Model/Base/RefundCancelRequest_Model";
import { RefundResponse_Model } from "../../Model/Base/RefundResponse_Model";

@NgModule()
export class Refund_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	Process(request: RefundRequests_Model)
	{
		let __url = '/api/Refund/Process'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<RefundResponses_Model>(__url, request, {headers: __headers, params: __urlparams});
	}

	Cancel(request: RefundCancelRequest_Model)
	{
		let __url = '/api/Refund/Cancel'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<RefundResponse_Model>(__url, request, {headers: __headers, params: __urlparams});
	}

}
