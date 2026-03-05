/*
* @ngdoc function
* @name Iotp_Transaction_Detail_Result_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { Iotp_Transaction_Detail_Result_Search_Model } from "../../Model/Base/Iotp_Transaction_Detail_Result_Search_Model";
import { Iotp_Transaction_Detail_Result_Model } from "../../Model/Base/Iotp_Transaction_Detail_Result_Model";

@NgModule()
export class Iotp_Transaction_Detail_Result_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	By_Id(iotp_Transaction_Detail_Result_Search: Iotp_Transaction_Detail_Result_Search_Model)
	{
		let __url = '/api/Iotp_Transaction_Detail_Result/By_Id'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Iotp_Transaction_Detail_Result_Model>(__url, iotp_Transaction_Detail_Result_Search, {headers: __headers, params: __urlparams});
	}

}
