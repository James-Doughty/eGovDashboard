/*
* @ngdoc function
* @name Twilio_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { VerificationResource_Model } from "../../Model/Base/VerificationResource_Model";
import { VerificationCheckResource_Model } from "../../Model/Base/VerificationCheckResource_Model";

@NgModule()
export class Twilio_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	SendVerificationCode(to?: string, channel?: string)
	{
		let __url = '/api/Twilio/SendVerificationCode'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(to !== null && typeof to !== 'undefined')
		{
			__urlparams = __urlparams.append('to', to.toString());
		}
		if(channel !== null && typeof channel !== 'undefined')
		{
			__urlparams = __urlparams.append('channel', channel.toString());
		}
	
		return this.__httpClient.post<VerificationResource_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	VerifyCode(to?: string, code?: string, sid?: string)
	{
		let __url = '/api/Twilio/VerifyCode'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(to !== null && typeof to !== 'undefined')
		{
			__urlparams = __urlparams.append('to', to.toString());
		}
		if(code !== null && typeof code !== 'undefined')
		{
			__urlparams = __urlparams.append('code', code.toString());
		}
		if(sid !== null && typeof sid !== 'undefined')
		{
			__urlparams = __urlparams.append('sid', sid.toString());
		}
	
		return this.__httpClient.post<VerificationCheckResource_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

}
