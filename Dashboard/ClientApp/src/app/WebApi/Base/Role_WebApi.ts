/*
* @ngdoc function
* @name Role_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { Role_Model } from "../../Model/Base/Role_Model";

@NgModule()
export class Role_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	By_User_Id()
	{
		let __url = '/api/Role/By_User_Id'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Array<Role_Model>>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

}
