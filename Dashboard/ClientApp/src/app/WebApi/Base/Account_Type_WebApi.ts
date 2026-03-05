/*
* @ngdoc function
* @name Account_Type_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { Account_Type_Model } from "../../Model/Base/Account_Type_Model";
import { Action_Result_Model } from "../../Model/Base/Action_Result_Model";

@NgModule()
export class Account_Type_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	By_Id(id?: number)
	{
		let __url = '/api/Account_Type/By_Id'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(id !== null && typeof id !== 'undefined')
		{
			__urlparams = __urlparams.append('id', id.toString());
		}
	
		return this.__httpClient.post<Account_Type_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	List(onlyActive?: boolean)
	{
		let __url = '/api/Account_Type/List'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(onlyActive !== null && typeof onlyActive !== 'undefined')
		{
			__urlparams = __urlparams.append('onlyActive', onlyActive.toString());
		}
	
		return this.__httpClient.post<Array<Account_Type_Model>>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	Save(data: Account_Type_Model)
	{
		let __url = '/api/Account_Type/Save'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Action_Result_Model>(__url, data, {headers: __headers, params: __urlparams});
	}

}
