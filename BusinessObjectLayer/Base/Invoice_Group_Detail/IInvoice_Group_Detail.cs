namespace BusinessObjectLayer
{
	public partial interface IInvoice_Group_Detail
	{
		public Task<Model.Invoice_Group_Detail> By_Group_Id(
		int? invoice_Group_Id
		);
	}
}
