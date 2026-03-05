import { Bolt_Model } from "./Bolt_Model"

export interface SnapPay_Model
{
	accountId: number | null | undefined
	merchantId: string | null | undefined
	companyCode: string | null | undefined
	userId: string | null | undefined
	apiUser: string | null | undefined
	apiPassword: string | null | undefined
	authCode: string | null | undefined
	currencyCode: string | null | undefined
	transactionType: string | null | undefined
	paymentMethod: string | null | undefined
	cvvrequired: string | null | undefined
	language: string | null | undefined
	ecomind: string | null | undefined
	openInIFrame: string | null | undefined
	processor: string | null | undefined
	frameOrigin: string | null | undefined
	origin: string | null | undefined
	bolt: Bolt_Model | null | undefined
}
