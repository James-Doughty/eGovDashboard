/*
* @ngdoc function
* @name User_Status_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { User_Status_Model } from "../../Model/Base/User_Status_Model";

@NgModule()
export class User_Status_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	By_Id(id?: number)
	{
		let __url = '/api/User_Status/By_Id'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(id !== null && typeof id !== 'undefined')
		{
			__urlparams = __urlparams.append('id', id.toString());
		}
	
		return this.__httpClient.post<User_Status_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	List()
	{
		let __url = '/api/User_Status/List'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Array<User_Status_Model>>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

}
