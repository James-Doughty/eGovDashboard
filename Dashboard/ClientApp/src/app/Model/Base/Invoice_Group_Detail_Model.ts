import { Invoice_Group_Detail_Terminal_Model } from "./Invoice_Group_Detail_Terminal_Model"

export interface Invoice_Group_Detail_Model
{
	id: number | null | undefined
	group_Name: string | null | undefined
	eMail_Address: string | null | undefined
	terminals: Array<Invoice_Group_Detail_Terminal_Model> | null | undefined
}
