import { Iotp_Transaction_Detail_Result_Iotp_Transaction_Model } from "./Iotp_Transaction_Detail_Result_Iotp_Transaction_Model"
import { Iotp_Transaction_Detail_Result_Iotp_Transaction_Detail_Card_Model } from "./Iotp_Transaction_Detail_Result_Iotp_Transaction_Detail_Card_Model"
import { Iotp_Transaction_Detail_Result_Iotp_Transaction_Detail_Ach_Model } from "./Iotp_Transaction_Detail_Result_Iotp_Transaction_Detail_Ach_Model"
import { Iotp_Transaction_Detail_Result_Iotp_Customer_Model } from "./Iotp_Transaction_Detail_Result_Iotp_Customer_Model"
import { Iotp_Transaction_Detail_Result_Iotp_Result_Model } from "./Iotp_Transaction_Detail_Result_Iotp_Result_Model"
import { Iotp_Transaction_Detail_Result_Iotp_Trans_History_Model } from "./Iotp_Transaction_Detail_Result_Iotp_Trans_History_Model"
import { Iotp_Transaction_Detail_Result_IOTP_Trans_Refund_Model } from "./Iotp_Transaction_Detail_Result_IOTP_Trans_Refund_Model"
import { Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model } from "./Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model"
import { Iotp_Transaction_Detail_Result_Oasis_Model } from "./Iotp_Transaction_Detail_Result_Oasis_Model"
import { Iotp_Transaction_Detail_Result_Comment_Model } from "./Iotp_Transaction_Detail_Result_Comment_Model"

export interface Iotp_Transaction_Detail_Result_Model
{
	id: number | null | undefined
	iotp_Transaction: Iotp_Transaction_Detail_Result_Iotp_Transaction_Model | null | undefined
	iotp_Transaction_Detail_Card: Array<Iotp_Transaction_Detail_Result_Iotp_Transaction_Detail_Card_Model> | null | undefined
	iotp_Transaction_Detail_Ach: Array<Iotp_Transaction_Detail_Result_Iotp_Transaction_Detail_Ach_Model> | null | undefined
	iotp_Customer: Iotp_Transaction_Detail_Result_Iotp_Customer_Model | null | undefined
	iotp_Result: Iotp_Transaction_Detail_Result_Iotp_Result_Model | null | undefined
	iotp_Trans_History: Array<Iotp_Transaction_Detail_Result_Iotp_Trans_History_Model> | null | undefined
	iotp_Trans_Refund: Array<Iotp_Transaction_Detail_Result_IOTP_Trans_Refund_Model> | null | undefined
	merchant_Terminal_Split: Array<Iotp_Transaction_Detail_Result_Merchant_Terminal_Split_Model> | null | undefined
	oasis: Array<Iotp_Transaction_Detail_Result_Oasis_Model> | null | undefined
	comment: Array<Iotp_Transaction_Detail_Result_Comment_Model> | null | undefined
}
