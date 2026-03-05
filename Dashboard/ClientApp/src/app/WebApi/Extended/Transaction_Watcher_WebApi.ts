/*
* @ngdoc function
* @name Account_Type_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { Action_Result_Model } from "../../Model/Base/Action_Result_Model";

@NgModule()
export class Transaction_Watcher_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

  StartMonitoring(connection_Id: string)
	{
    let __url = '/api/transaction_watcher/startMonitoring'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
    if (connection_Id !== null && typeof connection_Id !== 'undefined') {
      __urlparams = __urlparams.append('connection_Id', connection_Id.toString());
    }

    return this.__httpClient.post<Action_Result_Model>(__url, __formdata, { headers: __headers, params: __urlparams });
	}

  StopMonitoring() {
    let __url = '/api/transaction_watcher/stopMonitoring'
    let __headers = new HttpHeaders();
    let __formdata = new FormData();
    let __urlparams = new HttpParams();

    return this.__httpClient.post<Action_Result_Model>(__url, __formdata, { headers: __headers, params: __urlparams });
  }
}
