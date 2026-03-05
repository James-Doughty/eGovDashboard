namespace BusinessObjectLayer
{
	public partial interface IGrid_Invoice_Group
	{
		public Task<IList<Model.Grid_Invoice_Group>> grid_Invoice_Group(
		string? name,
		int? invoice_Group_Id
		);
	}
}
