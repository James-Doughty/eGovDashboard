import { Session_Model } from "./Session_Model"

export interface Read_Card_Model
{
	deviceSession: Session_Model | null | undefined
	hsn: string | null | undefined
	amount: number | null | undefined
	includeAmountDisplay: boolean | null | undefined
	includeSignature: boolean | null | undefined
	signatureFormat: string | null | undefined
	gzipSignature: boolean | null | undefined
	signatureDimensions: string | null | undefined
	signatureImageType: string | null | undefined
	confirmAmount: boolean | null | undefined
	beep: boolean | null | undefined
	aid: string | null | undefined
	includePIN: boolean | null | undefined
}
