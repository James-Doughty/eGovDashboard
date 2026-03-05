import { Session_Model } from "./Session_Model"

export interface Cancel_Model
{
	deviceSession: Session_Model | null | undefined
	hsn: string | null | undefined
}
