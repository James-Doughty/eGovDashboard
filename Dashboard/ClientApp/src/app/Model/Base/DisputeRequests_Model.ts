import { DisputeRequest_Model } from "./DisputeRequest_Model"

export interface DisputeRequests_Model
{
	dispute: DisputeRequest_Model | null | undefined
	iotptrans_Id: string | null | undefined
	preventBankTransmit: boolean | null | undefined
	pullOff: boolean | null | undefined
	return: boolean | null | undefined
	comments: string | null | undefined
	iotp_Transaction_Id: number | null | undefined
}
