import { Profile_Payment_Merchant_Terminal_Model } from "./Profile_Payment_Merchant_Terminal_Model"
import { Iotp_Customer_Model } from "./Iotp_Customer_Model"
import { Iotp_Transaction_Detail_Card_Model } from "./Iotp_Transaction_Detail_Card_Model"

export interface Profile_Payment_Request_Model
{
	phone: string | null | undefined
	service_Fee: boolean | null | undefined
	merchant_Descriptor: string | null | undefined
	product_Descriptor: string | null | undefined
	account_Id: number | null | undefined
	iotp_Trans_Id: string | null | undefined
	profile_Id: string | null | undefined
	merchant_Terminals: Array<Profile_Payment_Merchant_Terminal_Model> | null | undefined
}
