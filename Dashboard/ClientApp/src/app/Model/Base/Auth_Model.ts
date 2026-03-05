
export interface Auth_Model
{
	includeSignature: string | null | undefined
	signatureFormat: string | null | undefined
	gzipSignature: string | null | undefined
	signatureDimensions: string | null | undefined
	signatureImageType: string | null | undefined
	includeAmountDisplay: boolean | null | undefined
	confirmAmount: boolean | null | undefined
	beep: boolean | null | undefined
	aid: boolean | null | undefined
	includeAVS: string | null | undefined
	capture: string | null | undefined
	clearDisplayDelay: string | null | undefined
}
