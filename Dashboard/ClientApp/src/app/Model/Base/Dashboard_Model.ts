import { Dashboard_Brand_Model } from "./Dashboard_Brand_Model"

export interface Dashboard_Model
{
	fiscal_Year: number | null | undefined
	month: number | null | undefined
	todayJson: string | null | undefined
	today_Refunds: number | null | undefined
	today_Voids: number | null | undefined
	previous_Day_SettlementJson: string | null | undefined
	today: Array<Dashboard_Brand_Model> | null | undefined
	previous_Day_Settlement: Array<Dashboard_Brand_Model> | null | undefined
}
