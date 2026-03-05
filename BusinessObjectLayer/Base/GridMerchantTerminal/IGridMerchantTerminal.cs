namespace BusinessObjectLayer
{
	public partial interface IGridMerchantTerminal
	{
		public Task<IList<Model.GridMerchantTerminal>> Search(
		int? pageNumber,
		int? pageSize,
		string? sortColumn,
		string? sortOrder,
		string? mid,
		string? merchant_Name,
		string? shortName,
		string? stateOrg,
		int? merchant_Id
		);
	}
}
