import { Profile_Payment_Merchant_Terminal_Model } from "./Profile_Payment_Merchant_Terminal_Model"

export interface Profile_Payment_Model
{
	return_Page: string | null | undefined
	page: string | null | undefined
	profile_Id: string | null | undefined
	merchants_Terminals: Array<Profile_Payment_Merchant_Terminal_Model> | null | undefined
}
