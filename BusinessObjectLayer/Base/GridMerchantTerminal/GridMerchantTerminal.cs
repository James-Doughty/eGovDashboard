using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class GridMerchantTerminal: IGridMerchantTerminal
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.IGridMerchantTerminal _gridMerchantTerminal;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public GridMerchantTerminal(DataAccessLayer.IGridMerchantTerminal _gridMerchantTerminal)
		{
			// Assign the local variable with the reference
			this._gridMerchantTerminal = _gridMerchantTerminal;
		}

		public async Task<IList<Model.GridMerchantTerminal>> Search(
		int? pageNumber,
		int? pageSize,
		string? sortColumn,
		string? sortOrder,
		string? mid,
		string? merchant_Name,
		string? shortName,
		string? stateOrg,
		int? merchant_Id
		)
		{
			return await this._gridMerchantTerminal.Search(
			pageNumber:pageNumber,
			pageSize:pageSize,
			sortColumn:sortColumn,
			sortOrder:sortOrder,
			mid:mid,
			merchant_Name:merchant_Name,
			shortName:shortName,
			stateOrg:stateOrg,
			merchant_Id:merchant_Id
			);
		}
	}
}
