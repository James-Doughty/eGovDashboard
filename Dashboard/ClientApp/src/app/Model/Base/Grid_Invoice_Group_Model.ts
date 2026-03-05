import { Grid_Invoice_Group_Terminal_Model } from "./Grid_Invoice_Group_Terminal_Model"

export interface Grid_Invoice_Group_Model
{
	id: number | null | undefined
	group_Name: string | null | undefined
	eMail_Address: string | null | undefined
	terminals: Array<Grid_Invoice_Group_Terminal_Model> | null | undefined
}
