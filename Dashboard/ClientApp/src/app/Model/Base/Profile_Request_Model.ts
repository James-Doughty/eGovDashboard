import { Iotp_Customer_Model } from "./Iotp_Customer_Model"
import { Iotp_Transaction_Detail_Card_Model } from "./Iotp_Transaction_Detail_Card_Model"
import { Profile_Merchant_Model } from "./Profile_Merchant_Model"
import { Profile_Returns_Model } from "./Profile_Returns_Model"

export interface Profile_Request_Model
{
	iotp_Trans_Id: string | null | undefined
	profile_Id: string | null | undefined
	default_Account: boolean | null | undefined
	account_Id: number | null | undefined
	customer: Iotp_Customer_Model | null | undefined
	card: Iotp_Transaction_Detail_Card_Model | null | undefined
	profile_Merchant_Terminal: Array<Profile_Merchant_Model> | null | undefined
	returns: Profile_Returns_Model | null | undefined
}
