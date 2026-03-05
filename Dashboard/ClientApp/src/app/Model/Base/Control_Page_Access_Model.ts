import { Control_Page_Access_Control_Model } from "./Control_Page_Access_Control_Model"
import { Report_Page_Access_Control_Model } from "./Report_Page_Access_Control_Model"

export interface Control_Page_Access_Model
{
	id: number | null | undefined
	friendly_Name: string | null | undefined
	access: boolean | null | undefined
	parent_Id: number | null | undefined
	navigatable: boolean | null | undefined
	control: Array<Control_Page_Access_Control_Model> | null | undefined
	report: Array<Report_Page_Access_Control_Model> | null | undefined
}
