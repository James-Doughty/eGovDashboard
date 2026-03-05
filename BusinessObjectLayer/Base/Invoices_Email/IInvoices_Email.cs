namespace BusinessObjectLayer
{
	public partial interface IInvoices_Email
	{
		public Task<IList<Model.Invoices_Email>> By_Year_Month(
		int? billing_Year,
		int? billing_Month
		);
	}
}
