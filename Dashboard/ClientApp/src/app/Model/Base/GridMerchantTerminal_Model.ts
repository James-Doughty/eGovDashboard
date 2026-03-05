import { Terminal_Model } from "./Terminal_Model"

export interface GridMerchantTerminal_Model
{
	id: number | null | undefined
	mid: string | null | undefined
	merchant_Name: string | null | undefined
	short_Name: string | null | undefined
	state_Orginization: string | null | undefined
	rowNum: number | null | undefined
	totalCount: number | null | undefined
	other_Number: string | null | undefined
	terminals: Array<Terminal_Model> | null | undefined
}
