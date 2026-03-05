import { UserNavigationBar_Model } from "./UserNavigationBar_Model"
import { UserMerchant_Model } from "./UserMerchant_Model"
import { UserAccessControl_Model } from "./UserAccessControl_Model"

export interface UserAccess_Payload_Model
{
	password_Expired: boolean | null | undefined
	navigationBar: Array<UserNavigationBar_Model> | null | undefined
	merchant_Terminal_Access: Array<UserMerchant_Model> | null | undefined
	userAccessControl: Array<UserAccessControl_Model> | null | undefined
}
