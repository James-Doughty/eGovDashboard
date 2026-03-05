namespace BusinessObjectLayer
{
	public partial interface IGridUser
	{
		public Task<IList<Model.GridUser>> Search(
		int? user_Id,
		int? pageNumber,
		int? pageSize,
		string? sortColumn,
		string? sortDirection,
		string? filterFirst,
		string? filterLast,
		string? filterEmail,
		int? filterRole,
		int? filterStatus,
		int? filterMerchant,
		int? userId
		);
	}
}
