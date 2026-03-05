/*
* @ngdoc function
* @name Processor_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { Processor_Model } from "../../Model/Base/Processor_Model";

@NgModule()
export class Processor_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	By_Id(id?: number)
	{
		let __url = '/api/Processor/By_Id'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(id !== null && typeof id !== 'undefined')
		{
			__urlparams = __urlparams.append('id', id.toString());
		}
	
		return this.__httpClient.post<Processor_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	List()
	{
		let __url = '/api/Processor/List'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Array<Processor_Model>>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

}
