import { Session_Model } from "./Session_Model"

export interface Display_Model
{
	deviceSession: Session_Model | null | undefined
	hsn: string | null | undefined
	text: string | null | undefined
}
