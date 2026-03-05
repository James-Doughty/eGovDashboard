import { UserMerchant_Model } from "./UserMerchant_Model"
import { Forms_Model } from "./Forms_Model"
import { Microsoft_Model } from "./Microsoft_Model"
import { Google_Model } from "./Google_Model"

export interface User_Account_Model
{
	id: number | null | undefined
	firstName: string | null | undefined
	lastName: string | null | undefined
	phone: string | null | undefined
	email: string | null | undefined
	contactTypeId: number | null | undefined
	roleId: number | null | undefined
	merchant_Terminal_Access: Array<UserMerchant_Model> | null | undefined
	user_Status_Id: number | null | undefined
	forms: Forms_Model | null | undefined
	microsoft: Microsoft_Model | null | undefined
	google: Google_Model | null | undefined
}
