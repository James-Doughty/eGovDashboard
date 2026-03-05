/*
* @ngdoc function
* @name Iotp_Transaction_Status_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { Iotp_Transaction_Status_Model } from "../../Model/Base/Iotp_Transaction_Status_Model";

@NgModule()
export class Iotp_Transaction_Status_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	By_Id(id?: number)
	{
		let __url = '/api/Iotp_Transaction_Status/By_Id'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(id !== null && typeof id !== 'undefined')
		{
			__urlparams = __urlparams.append('id', id.toString());
		}
	
		return this.__httpClient.post<Iotp_Transaction_Status_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	List()
	{
		let __url = '/api/Iotp_Transaction_Status/List'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Array<Iotp_Transaction_Status_Model>>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

}
