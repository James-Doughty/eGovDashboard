import { UserTerminal_Model } from "./UserTerminal_Model"

export interface UserMerchant_Model
{
	id: number | null | undefined
	mid: string | null | undefined
	terminals: Array<UserTerminal_Model> | null | undefined
	merchant_Name: string | null | undefined
	short_Name: string | null | undefined
	merchant_Level_Access: boolean | null | undefined
}
