import { Notification_Terminal_Terminals_Model } from "./Notification_Terminal_Terminals_Model"

export interface Notification_Terminals_Model
{
	notification_Id: number | null | undefined
	configuration: string | null | undefined
	notification_Type_Id: number | null | undefined
	terminals: Array<Notification_Terminal_Terminals_Model> | null | undefined
}
