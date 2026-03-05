/*
* @ngdoc function
* @name Profile_Details_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { Profile_Details_Model } from "../../Model/Base/Profile_Details_Model";

@NgModule()
export class Profile_Details_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	By_Profile_Id(profile_Id?: string)
	{
		let __url = '/api/Profile_Details/By_Profile_Id'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(profile_Id !== null && typeof profile_Id !== 'undefined')
		{
			__urlparams = __urlparams.append('profile_Id', profile_Id.toString());
		}
	
		return this.__httpClient.post<Array<Profile_Details_Model>>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

}
