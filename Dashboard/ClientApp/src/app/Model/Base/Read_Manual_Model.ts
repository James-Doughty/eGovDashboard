import { Session_Model } from "./Session_Model"

export interface Read_Manual_Model
{
	deviceSession: Session_Model | null | undefined
	hsn: string | null | undefined
	amount: number | null | undefined
	includeSignature: boolean | null | undefined
	gzipSignature: boolean | null | undefined
	signatureDimensions: string | null | undefined
	signatureImageType: string | null | undefined
	signatureFormat: string | null | undefined
	beep: boolean | null | undefined
	includeExpirationDate: boolean | null | undefined
}
