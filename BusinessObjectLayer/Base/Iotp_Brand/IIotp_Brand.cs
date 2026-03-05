namespace BusinessObjectLayer
{
	public partial interface IIotp_Brand
	{
		public Task<Model.Iotp_Brand> By_Id(
		int? id
		);
		public Task<bool> Delete(
		int? id,
		int? user_Id_Stamp
		);
		Task<IList<Model.Iotp_Brand>> List();
	}
}
