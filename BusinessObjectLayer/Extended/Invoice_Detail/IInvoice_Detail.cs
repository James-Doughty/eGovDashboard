namespace BusinessObjectLayer
{
	public partial interface IInvoice_Detail
	{
        public Task<Model.Action_Result> Save(Model.Invoice_Detail? __data);
        public Task<Model.Action_Result> Delete(Model.Invoice_Detail? __data);
    }
}
