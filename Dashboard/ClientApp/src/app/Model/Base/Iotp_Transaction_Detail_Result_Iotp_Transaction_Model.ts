import { Iotp_Transaction_Detail_Result_Iotp_Transaction_Void_Model } from "./Iotp_Transaction_Detail_Result_Iotp_Transaction_Void_Model"

export interface Iotp_Transaction_Detail_Result_Iotp_Transaction_Model
{
	id: number | null | undefined
	status_Description: string | null | undefined
	description: string | null | undefined
	iotptrans_Id: string | null | undefined
	transaction_Type: string | null | undefined
	amount: number | null | undefined
	currency: string | null | undefined
	capture_Date: Date | null | undefined
	refund_Date: Date | null | undefined
	settle_Date: Date | null | undefined
	result: string | null | undefined
	time_Stamp: Date | null | undefined
	user_Id_Stamp: number | null | undefined
	void: Array<Iotp_Transaction_Detail_Result_Iotp_Transaction_Void_Model> | null | undefined
	voidJson: string | null | undefined
	ePayURL: string | null | undefined
	receiptURL: string | null | undefined
}
