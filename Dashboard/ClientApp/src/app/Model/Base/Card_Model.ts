import { Profile_Model } from "./Profile_Model"

export interface Card_Model
{
	token: string | null | undefined
	name: string | null | undefined
	number: string | null | undefined
	cvv: string | null | undefined
	expDate: string | null | undefined
	merchant: string | null | undefined
	product: string | null | undefined
	phone: string | null | undefined
	profile: Profile_Model | null | undefined
}
