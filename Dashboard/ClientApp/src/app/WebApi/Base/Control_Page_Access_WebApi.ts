/*
* @ngdoc function
* @name Control_Page_Access_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { Role_Control_Page_Access_Model } from "../../Model/Base/Role_Control_Page_Access_Model";
import { Action_Result_Model } from "../../Model/Base/Action_Result_Model";

@NgModule()
export class Control_Page_Access_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	By_Role_Id(role_Id?: number)
	{
		let __url = '/api/Control_Page_Access/By_Role_Id'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(role_Id !== null && typeof role_Id !== 'undefined')
		{
			__urlparams = __urlparams.append('role_Id', role_Id.toString());
		}
	
		return this.__httpClient.post<Role_Control_Page_Access_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	Save(data: Role_Control_Page_Access_Model)
	{
		let __url = '/api/Control_Page_Access/Save'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Action_Result_Model>(__url, data, {headers: __headers, params: __urlparams});
	}

}
