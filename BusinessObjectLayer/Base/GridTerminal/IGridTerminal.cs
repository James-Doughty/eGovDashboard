namespace BusinessObjectLayer
{
	public partial interface IGridTerminal
	{
		public Task<IList<Model.GridTerminal>> Search(
		string? sortColumn,
		string? sortOrder,
		string? tid,
		string? terminal_Name,
		string? accounting_Template,
		int? merchant_Id
		);
	}
}
