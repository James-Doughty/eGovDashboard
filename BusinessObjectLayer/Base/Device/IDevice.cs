namespace BusinessObjectLayer
{
	public partial interface IDevice
	{
		public Task<IList<Model.Device>> By_Account_Type_Id(
		int? account_Type_Id
		);
		public Task<Model.Device> By_HSN(
		string? hsn
		);
		public Task<Model.Device> By_Id(
		int? id
		);
		public Task<IList<Model.Device>> By_Reference_Name(
		string? reference_Name
		);
	}
}
