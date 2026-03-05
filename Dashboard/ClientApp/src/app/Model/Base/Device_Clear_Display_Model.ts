import { Device_Session_Model } from "./Device_Session_Model"

export interface Device_Clear_Display_Model
{
	deviceSession: Device_Session_Model | null | undefined
	hsn: string | null | undefined
}
