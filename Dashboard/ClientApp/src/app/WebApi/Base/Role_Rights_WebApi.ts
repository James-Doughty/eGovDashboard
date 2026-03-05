/*
* @ngdoc function
* @name Role_Rights_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { Role_Rights_Access_Model } from "../../Model/Base/Role_Rights_Access_Model";
import { Action_Result_Model } from "../../Model/Base/Action_Result_Model";

@NgModule()
export class Role_Rights_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	By_Role_Id(roleId?: number)
	{
		let __url = '/api/Role_Rights/By_Role_Id'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(roleId !== null && typeof roleId !== 'undefined')
		{
			__urlparams = __urlparams.append('roleId', roleId.toString());
		}
	
		return this.__httpClient.post<Role_Rights_Access_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	Save(__data: Role_Rights_Access_Model)
	{
		let __url = '/api/Role_Rights/Save'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Action_Result_Model>(__url, __data, {headers: __headers, params: __urlparams});
	}

}
