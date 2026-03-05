import { Bolt_Model } from "./Bolt_Model"

export interface CardConnect_Model
{
	accountName: string | null | undefined
	password: string | null | undefined
	merchantIdentifier: string | null | undefined
	processor: string | null | undefined
	origin: string | null | undefined
	bolt: Bolt_Model | null | undefined
}
