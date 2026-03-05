import { Session_Model } from "./Session_Model"

export interface Read_Input_Model
{
	deviceSession: Session_Model | null | undefined
	hsn: string | null | undefined
	prompt: string | null | undefined
	format: string | null | undefined
	beep: boolean | null | undefined
}
