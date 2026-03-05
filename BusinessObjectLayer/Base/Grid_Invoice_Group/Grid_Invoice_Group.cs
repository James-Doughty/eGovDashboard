using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class Grid_Invoice_Group: IGrid_Invoice_Group
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.IGrid_Invoice_Group _grid_Invoice_Group;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public Grid_Invoice_Group(DataAccessLayer.IGrid_Invoice_Group _grid_Invoice_Group)
		{
			// Assign the local variable with the reference
			this._grid_Invoice_Group = _grid_Invoice_Group;
		}

		public async Task<IList<Model.Grid_Invoice_Group>> grid_Invoice_Group(
		string? name,
		int? invoice_Group_Id
		)
		{
			return await this._grid_Invoice_Group.grid_Invoice_Group(
			name:name,
			invoice_Group_Id:invoice_Group_Id
			);
		}
	}
}
