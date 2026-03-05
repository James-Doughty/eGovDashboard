/*
* @ngdoc function
* @name Iotp_Transaction_Detail_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { Iotp_Transaction_Detail_Model } from "../../Model/Base/Iotp_Transaction_Detail_Model";

@NgModule()
export class Iotp_Transaction_Detail_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	By_Id(user_id?: number, iotp_Transaction_Id?: number)
	{
		let __url = '/api/Iotp_Transaction_Detail/By_Id'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(user_id !== null && typeof user_id !== 'undefined')
		{
			__urlparams = __urlparams.append('user_id', user_id.toString());
		}
		if(iotp_Transaction_Id !== null && typeof iotp_Transaction_Id !== 'undefined')
		{
			__urlparams = __urlparams.append('iotp_Transaction_Id', iotp_Transaction_Id.toString());
		}
	
		return this.__httpClient.post<Iotp_Transaction_Detail_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

}
