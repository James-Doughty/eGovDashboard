namespace BusinessObjectLayer
{
	public partial interface IGrid_Devices
	{
		public Task<IList<Model.Grid_Devices>?> grid_Devices(
		string? hsn,
		string? referenceName,
		int? accountTypeId
		);
	}
}
