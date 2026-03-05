import { Role_Model } from "./Role_Model"
import { Role_Right_Access_Model } from "./Role_Right_Access_Model"

export interface Role_Rights_Access_Model
{
	role: Role_Model | null | undefined
	role_rights_access: Array<Role_Right_Access_Model> | null | undefined
}
