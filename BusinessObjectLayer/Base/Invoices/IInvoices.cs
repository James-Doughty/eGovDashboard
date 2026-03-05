namespace BusinessObjectLayer
{
	public partial interface IInvoices
	{
		public Task<IList<Model.Invoices>> By_Year_Month(
		int? billing_Year,
		int? billing_Month
		);
	}
}
