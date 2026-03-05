using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class GridTerminal: IGridTerminal
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.IGridTerminal _gridTerminal;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public GridTerminal(DataAccessLayer.IGridTerminal _gridTerminal)
		{
			// Assign the local variable with the reference
			this._gridTerminal = _gridTerminal;
		}

		public async Task<IList<Model.GridTerminal>> Search(
		string? sortColumn,
		string? sortOrder,
		string? tid,
		string? terminal_Name,
		string? accounting_Template,
		int? merchant_Id
		)
		{
			return await this._gridTerminal.Search(
			sortColumn:sortColumn,
			sortOrder:sortOrder,
			tid:tid,
			terminal_Name:terminal_Name,
			accounting_Template:accounting_Template,
			merchant_Id:merchant_Id
			);
		}
	}
}
