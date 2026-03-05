
export interface Invoice_Detail_Model
{
	id: number | null | undefined
	invoice_Id: number | null | undefined
	invoice_Activity_Type_Id: number | null | undefined
	transactions_Processed: number | null | undefined
	total_Revenue: number | null | undefined
	cost_Per_Transaction: number | null | undefined
	discount_Fee: number | null | undefined
	amount_Due: number | null | undefined
	convience_Fee_Collected: number | null | undefined
	amount_Owed: number | null | undefined
	description: string | null | undefined
}
