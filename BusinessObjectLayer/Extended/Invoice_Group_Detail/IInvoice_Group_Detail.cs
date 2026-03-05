namespace BusinessObjectLayer
{
	public partial interface IInvoice_Group_Detail
	{
		public Task<Model.Action_Result> Save(
        Model.Invoice_Group_Detail __data
		);
	}
}
