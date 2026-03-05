import { RefundRequest_Model } from "./RefundRequest_Model"

export interface RefundRequests_Model
{
	refund: Array<RefundRequest_Model> | null | undefined
	iotptrans_Id: string | null | undefined
	preventBankTransmit: boolean | null | undefined
	pullOff: boolean | null | undefined
	return: boolean | null | undefined
	comments: string | null | undefined
	iotp_Transaction_Id: number | null | undefined
}
