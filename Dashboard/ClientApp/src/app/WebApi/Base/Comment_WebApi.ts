/*
* @ngdoc function
* @name Comment_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { CommentRequest_Model } from "../../Model/Base/CommentRequest_Model";
import { Action_Result_Model } from "../../Model/Base/Action_Result_Model";

@NgModule()
export class Comment_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	Save(request: CommentRequest_Model)
	{
		let __url = '/api/Comment/Save'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Action_Result_Model>(__url, request, {headers: __headers, params: __urlparams});
	}

	Delete(request: CommentRequest_Model)
	{
		let __url = '/api/Comment/Delete'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Action_Result_Model>(__url, request, {headers: __headers, params: __urlparams});
	}

}
