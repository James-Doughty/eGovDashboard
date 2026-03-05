/*
* @ngdoc function
* @name GridTerminal_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { GridTerminal_Model } from "../../Model/Base/GridTerminal_Model";
import { GridTerminal_Search_Model } from "../../Model/Base/GridTerminal_Search_Model";

@NgModule()
export class GridTerminal_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	Search(gridTerminal_Search: GridTerminal_Search_Model)
	{
		let __url = '/api/GridTerminal/Search'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Array<GridTerminal_Model>>(__url, gridTerminal_Search, {headers: __headers, params: __urlparams});
	}

}
