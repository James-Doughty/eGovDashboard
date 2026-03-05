import { Role_Model } from "./Role_Model"
import { Control_Page_Access_Model } from "./Control_Page_Access_Model"

export interface Role_Control_Page_Access_Model
{
	role: Role_Model | null | undefined
	control_page_access: Array<Control_Page_Access_Model> | null | undefined
}
