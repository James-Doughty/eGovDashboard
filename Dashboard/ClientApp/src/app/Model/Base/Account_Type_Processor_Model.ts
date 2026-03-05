import { SnapPay_Model } from "./SnapPay_Model"
import { CardConnect_Model } from "./CardConnect_Model"

export interface Account_Type_Processor_Model
{
	account_Type: number | null | undefined
	action: string | null | undefined
	active: boolean | null | undefined
	snapPay: SnapPay_Model | null | undefined
	cardConnect: CardConnect_Model | null | undefined
}
