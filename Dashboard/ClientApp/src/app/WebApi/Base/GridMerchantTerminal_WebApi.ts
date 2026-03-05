/*
* @ngdoc function
* @name GridMerchantTerminal_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { GridMerchantTerminal_Model } from "../../Model/Base/GridMerchantTerminal_Model";
import { GridMerchantTerminal_Search_Model } from "../../Model/Base/GridMerchantTerminal_Search_Model";

@NgModule()
export class GridMerchantTerminal_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	Search(gridTransactionResults_Search: GridMerchantTerminal_Search_Model)
	{
		let __url = '/api/GridMerchantTerminal/Search'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Array<GridMerchantTerminal_Model>>(__url, gridTransactionResults_Search, {headers: __headers, params: __urlparams});
	}

}
