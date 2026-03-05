using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class Grid_Invoice_Unassigned: IGrid_Invoice_Unassigned
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.IGrid_Invoice_Unassigned _grid_Invoice_Unassigned;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public Grid_Invoice_Unassigned(DataAccessLayer.IGrid_Invoice_Unassigned _grid_Invoice_Unassigned)
		{
			// Assign the local variable with the reference
			this._grid_Invoice_Unassigned = _grid_Invoice_Unassigned;
		}

		public async Task<IList<Model.Grid_Invoice_Unassigned>> grid_Invoice_Unassigned()
		{
			return await this._grid_Invoice_Unassigned.grid_Invoice_Unassigned();
		}
	}
}
