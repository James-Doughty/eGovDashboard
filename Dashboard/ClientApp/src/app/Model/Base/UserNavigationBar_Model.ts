import { Report_Page_Access_Control_Model } from "./Report_Page_Access_Control_Model"
import { Preference_Model } from "./Preference_Model"

export interface UserNavigationBar_Model
{
	id: number | null | undefined
	friendly_Name: string | null | undefined
	url: string | null | undefined
	order: number | null | undefined
	parent_Id: number | null | undefined
	report_Json: string | null | undefined
	reports: Array<Report_Page_Access_Control_Model> | null | undefined
	preferencesJson: string | null | undefined
	preferences: Array<Preference_Model> | null | undefined
}
