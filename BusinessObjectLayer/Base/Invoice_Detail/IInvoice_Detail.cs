namespace BusinessObjectLayer
{
	public partial interface IInvoice_Detail
	{
		public Task<IList<Model.Invoice_Detail>> Additional_Charges_By_Invoice_Id(
		int? invoice_Id
		);
		public Task<IList<Model.Invoice_Detail>> By_Invoice_Id(
		int? invoice_Id
		);
		public Task<bool> Delete(
		int? id,
		int? user_Id_Stamp
		);
	}
}
