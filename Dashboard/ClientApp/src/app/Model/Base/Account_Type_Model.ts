import { Account_Type_Processor_Model } from "./Account_Type_Processor_Model"

export interface Account_Type_Model
{
	id: number | null | undefined
	name: string | null | undefined
	configuration: string | null | undefined
	processor_Id: number | null | undefined
	processor: Account_Type_Processor_Model | null | undefined
}
