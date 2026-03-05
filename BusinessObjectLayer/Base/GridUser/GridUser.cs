using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class GridUser: IGridUser
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.IGridUser _gridUser;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public GridUser(DataAccessLayer.IGridUser _gridUser)
		{
			// Assign the local variable with the reference
			this._gridUser = _gridUser;
		}

		public async Task<IList<Model.GridUser>> Search(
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
		)
		{
			return await this._gridUser.Search(
			user_Id:user_Id,
			pageNumber:pageNumber,
			pageSize:pageSize,
			sortColumn:sortColumn,
			sortDirection:sortDirection,
			filterFirst:filterFirst,
			filterLast:filterLast,
			filterEmail:filterEmail,
			filterRole:filterRole,
			filterStatus:filterStatus,
			filterMerchant:filterMerchant,
			userId:userId
			);
		}
	}
}
