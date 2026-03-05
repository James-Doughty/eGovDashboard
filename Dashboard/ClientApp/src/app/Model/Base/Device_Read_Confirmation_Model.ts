import { Device_Session_Model } from "./Device_Session_Model"

export interface Device_Read_Confirmation_Model
{
	deviceSession: Device_Session_Model | null | undefined
	hsn: string | null | undefined
	prompt: string | null | undefined
	beep: boolean | null | undefined
}
