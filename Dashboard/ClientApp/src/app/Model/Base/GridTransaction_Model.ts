import { GridTransaction_Iotp_Transaction_Model } from "./GridTransaction_Iotp_Transaction_Model"
import { GridTransaction_Iotp_Transaction_Detail_Card_Model } from "./GridTransaction_Iotp_Transaction_Detail_Card_Model"
import { GridTransaction_Iotp_Transaction_Detail_Ach_Model } from "./GridTransaction_Iotp_Transaction_Detail_Ach_Model"
import { GridTransaction_Iotp_Customer_Model } from "./GridTransaction_Iotp_Customer_Model"
import { GridTransaction_Iotp_Trans_History_Model } from "./GridTransaction_Iotp_Trans_History_Model"
import { GridTransaction_IOTP_Trans_Refund_Model } from "./GridTransaction_IOTP_Trans_Refund_Model"
import { GridTransaction_IOTP_Trans_Void_Model } from "./GridTransaction_IOTP_Trans_Void_Model"
import { GridTransaction_Merchant_Terminal_Split_Model } from "./GridTransaction_Merchant_Terminal_Split_Model"
import { GridTransaction_Oasis_Model } from "./GridTransaction_Oasis_Model"
import { GridTransaction_Comment_Model } from "./GridTransaction_Comment_Model"

export interface GridTransaction_Model
{
	rowNum: number | null | undefined
	totalCount: number | null | undefined
	totalAmount: number | null | undefined
	id: number | null | undefined
	iotp_Transaction: GridTransaction_Iotp_Transaction_Model | null | undefined
	iotp_Transaction_Detail_Card: Array<GridTransaction_Iotp_Transaction_Detail_Card_Model> | null | undefined
	iotp_Transaction_Detail_Ach: Array<GridTransaction_Iotp_Transaction_Detail_Ach_Model> | null | undefined
	iotp_Customer: GridTransaction_Iotp_Customer_Model | null | undefined
	iotp_Trans_History: Array<GridTransaction_Iotp_Trans_History_Model> | null | undefined
	iotp_Trans_Refund: Array<GridTransaction_IOTP_Trans_Refund_Model> | null | undefined
	iotp_Trans_Void: Array<GridTransaction_IOTP_Trans_Void_Model> | null | undefined
	merchant_Terminal_Split: Array<GridTransaction_Merchant_Terminal_Split_Model> | null | undefined
	oasis: Array<GridTransaction_Oasis_Model> | null | undefined
	comment: Array<GridTransaction_Comment_Model> | null | undefined
}
