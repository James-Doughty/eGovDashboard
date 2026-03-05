import { Role_Model } from "./Role_Model"

export interface Role_Right_Access_Model
{
	role: Role_Model | null | undefined
	id: number | null | undefined
	description: string | null | undefined
	access: boolean | null | undefined
}
