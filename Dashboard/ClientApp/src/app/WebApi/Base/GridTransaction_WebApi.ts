/*
* @ngdoc function
* @name GridTransaction_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { GridTransaction_Model } from "../../Model/Base/GridTransaction_Model";
import { GridTransaction_Search_Model } from "../../Model/Base/GridTransaction_Search_Model";

@NgModule()
export class GridTransaction_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	Search(gridTransactionResults_Search: GridTransaction_Search_Model)
	{
		let __url = '/api/GridTransaction/Search'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Array<GridTransaction_Model>>(__url, gridTransactionResults_Search, {headers: __headers, params: __urlparams});
	}

}
