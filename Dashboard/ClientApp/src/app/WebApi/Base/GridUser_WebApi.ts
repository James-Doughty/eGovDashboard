/*
* @ngdoc function
* @name GridUser_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { GridUser_Model } from "../../Model/Base/GridUser_Model";
import { GridUser_Search_Model } from "../../Model/Base/GridUser_Search_Model";

@NgModule()
export class GridUser_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	Search(gridUser_Search: GridUser_Search_Model)
	{
		let __url = '/api/GridUser/Search'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Array<GridUser_Model>>(__url, gridUser_Search, {headers: __headers, params: __urlparams});
	}

}
