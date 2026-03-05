namespace BusinessObjectLayer
{
	public partial interface IInvoice_Charge_Type
	{
		Task<IList<Model.Invoice_Charge_Type>> List();
	}
}
