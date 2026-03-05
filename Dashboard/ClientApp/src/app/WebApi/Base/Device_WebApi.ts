/*
* @ngdoc function
* @name Device_WebApi
* @description
* Web Api Service
*/
import { HttpClient, HttpHeaders, HttpParams } from "@angular/common/http";
import { NgModule } from "@angular/core";
import { Device_Model } from "../../Model/Base/Device_Model";
import { Action_Result_Model } from "../../Model/Base/Action_Result_Model";
import { Session_Model } from "../../Model/Base/Session_Model";
import { Disconnect_Model } from "../../Model/Base/Disconnect_Model";
import { Ping_Model } from "../../Model/Base/Ping_Model";
import { Pinged_Model } from "../../Model/Base/Pinged_Model";
import { Terminal_Detail_Model } from "../../Model/Base/Terminal_Detail_Model";
import { Display_Model } from "../../Model/Base/Display_Model";
import { Clear_Display_Model } from "../../Model/Base/Clear_Display_Model";
import { Read_Card_Model } from "../../Model/Base/Read_Card_Model";
import { Card_Read_Model } from "../../Model/Base/Card_Read_Model";
import { Read_Confirmation_Model } from "../../Model/Base/Read_Confirmation_Model";
import { Confirmation_Read_Model } from "../../Model/Base/Confirmation_Read_Model";
import { Read_Input_Model } from "../../Model/Base/Read_Input_Model";
import { Input_Read_Model } from "../../Model/Base/Input_Read_Model";
import { Read_Manual_Model } from "../../Model/Base/Read_Manual_Model";
import { Manual_Read_Model } from "../../Model/Base/Manual_Read_Model";
import { Cancel_Model } from "../../Model/Base/Cancel_Model";

@NgModule()
export class Device_WebApi
{
	constructor(private __httpClient: HttpClient) {
	}

	By_Account_Type_Id(account_Type_Id?: number)
	{
		let __url = '/api/Device/By_Account_Type_Id'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(account_Type_Id !== null && typeof account_Type_Id !== 'undefined')
		{
			__urlparams = __urlparams.append('account_Type_Id', account_Type_Id.toString());
		}
	
		return this.__httpClient.post<Array<Device_Model>>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	By_HSN(hsn?: string)
	{
		let __url = '/api/Device/By_HSN'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(hsn !== null && typeof hsn !== 'undefined')
		{
			__urlparams = __urlparams.append('hsn', hsn.toString());
		}
	
		return this.__httpClient.post<Device_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	By_Id(id?: number)
	{
		let __url = '/api/Device/By_Id'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(id !== null && typeof id !== 'undefined')
		{
			__urlparams = __urlparams.append('id', id.toString());
		}
	
		return this.__httpClient.post<Device_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	By_Reference_Name(reference_Name?: string)
	{
		let __url = '/api/Device/By_Reference_Name'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(reference_Name !== null && typeof reference_Name !== 'undefined')
		{
			__urlparams = __urlparams.append('reference_Name', reference_Name.toString());
		}
	
		return this.__httpClient.post<Array<Device_Model>>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	Save(__data: Device_Model)
	{
		let __url = '/api/Device/Save'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Action_Result_Model>(__url, __data, {headers: __headers, params: __urlparams});
	}

	Delete(id?: number)
	{
		let __url = '/api/Device/Delete'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(id !== null && typeof id !== 'undefined')
		{
			__urlparams = __urlparams.append('id', id.toString());
		}
	
		return this.__httpClient.post<Action_Result_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	Find_Devices(accountTypeId?: number)
	{
		let __url = '/api/Device/Find_Devices'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(accountTypeId !== null && typeof accountTypeId !== 'undefined')
		{
			__urlparams = __urlparams.append('accountTypeId', accountTypeId.toString());
		}
	
		return this.__httpClient.post<Array<Device_Model>>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	Connect(hsn?: string)
	{
		let __url = '/api/Device/Connect'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(hsn !== null && typeof hsn !== 'undefined')
		{
			__urlparams = __urlparams.append('hsn', hsn.toString());
		}
	
		return this.__httpClient.post<Session_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	Disconnect(device_Disconnect: Disconnect_Model)
	{
		let __url = '/api/Device/Disconnect'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<boolean>(__url, device_Disconnect, {headers: __headers, params: __urlparams});
	}

	Ping(device_ping: Ping_Model)
	{
		let __url = '/api/Device/Ping'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Pinged_Model>(__url, device_ping, {headers: __headers, params: __urlparams});
	}

	TerminalDetails(hsn?: string)
	{
		let __url = '/api/Device/TerminalDetails'
		let __headers = new HttpHeaders();
		let __formdata = new FormData();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
		if(hsn !== null && typeof hsn !== 'undefined')
		{
			__urlparams = __urlparams.append('hsn', hsn.toString());
		}
	
		return this.__httpClient.post<Terminal_Detail_Model>(__url, __formdata, {headers: __headers, params: __urlparams});
	}

	Display(device_Display: Display_Model)
	{
		let __url = '/api/Device/Display'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<boolean>(__url, device_Display, {headers: __headers, params: __urlparams});
	}

	Clear_Display(device_Clear_Display: Clear_Display_Model)
	{
		let __url = '/api/Device/Clear_Display'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<boolean>(__url, device_Clear_Display, {headers: __headers, params: __urlparams});
	}

	Read_Card(device_Read_Card: Read_Card_Model)
	{
		let __url = '/api/Device/Read_Card'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Card_Read_Model>(__url, device_Read_Card, {headers: __headers, params: __urlparams});
	}

	Read_Confirmation(device_Read_Confirmation: Read_Confirmation_Model)
	{
		let __url = '/api/Device/Read_Confirmation'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Confirmation_Read_Model>(__url, device_Read_Confirmation, {headers: __headers, params: __urlparams});
	}

	Read_Input(device_Read_Input: Read_Input_Model)
	{
		let __url = '/api/Device/Read_Input'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Input_Read_Model>(__url, device_Read_Input, {headers: __headers, params: __urlparams});
	}

	Read_Manual(device_Read_Manual: Read_Manual_Model)
	{
		let __url = '/api/Device/Read_Manual'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<Manual_Read_Model>(__url, device_Read_Manual, {headers: __headers, params: __urlparams});
	}

	Cancel(device_Cancel: Cancel_Model)
	{
		let __url = '/api/Device/Cancel'
		let __headers = new HttpHeaders();
		let __urlparams = new HttpParams();
		__headers.set('Content-Type', 'application/json');
	
		return this.__httpClient.post<boolean>(__url, device_Cancel, {headers: __headers, params: __urlparams});
	}

}
