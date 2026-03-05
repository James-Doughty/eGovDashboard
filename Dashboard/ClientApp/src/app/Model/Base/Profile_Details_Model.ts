import { Iotp_Customer_Model } from "./Iotp_Customer_Model"
import { Iotp_Transaction_Detail_Card_Model } from "./Iotp_Transaction_Detail_Card_Model"
import { Profile_Details_Merchant_Model } from "./Profile_Details_Merchant_Model"

export interface Profile_Details_Model
{
	id: number | null | undefined
	profileId: string | null | undefined
	account_Id: number | null | undefined
	default_Account: boolean | null | undefined
	brand_Id: number | null | undefined
	customer: Iotp_Customer_Model | null | undefined
	card: Iotp_Transaction_Detail_Card_Model | null | undefined
	merchant_Access: Array<Profile_Details_Merchant_Model> | null | undefined
}
