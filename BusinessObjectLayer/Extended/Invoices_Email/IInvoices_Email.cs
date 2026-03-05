namespace BusinessObjectLayer
{
	public partial interface IInvoices_Email
	{
        Task<IList<Model.Invoices_Email>> Save(
            IList<Model.Invoices_Email> invoices_Emails);
    }
}
