/*
* @ngdoc function
* @name Grid_Profile_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { Grid_Profile_Model } from "../../Model/Base/Grid_Profile_Model";

@NgModule()
export class Grid_Profile_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	Search(first_Name?: string, last_Name?: string, profileId?: string, user_Id?: number)
	{
		let __url = '/api/Grid_Profile/Search'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(first_Name !== null && typeof first_Name !== 'undefined')
		{
			__urlparams = __urlparams.append('first_Name', first_Name.toString());
		}
		if(last_Name !== null && typeof last_Name !== 'undefined')
		{
			__urlparams = __urlparams.append('last_Name', last_Name.toString());
		}
		if(profileId !== null && typeof profileId !== 'undefined')
		{
			__urlparams = __urlparams.append('profileId', profileId.toString());
		}
		if(user_Id !== null && typeof user_Id !== 'undefined')
		{
			__urlparams = __urlparams.append('user_Id', user_Id.toString());
		}
	
		return this.__httpClient.post<Array<Grid_Profile_Model>>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

}
