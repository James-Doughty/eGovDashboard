import { Preference_Column_Model } from "./Preference_Column_Model"

export interface Preference_Model
{
	control: string | null | undefined
	columns: Array<Preference_Column_Model> | null | undefined
}
