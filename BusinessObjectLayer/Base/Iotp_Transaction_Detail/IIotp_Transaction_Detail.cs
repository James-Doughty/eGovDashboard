namespace BusinessObjectLayer
{
	public partial interface IIotp_Transaction_Detail
	{
		public Task<Model.Iotp_Transaction_Detail> By_Id(
		int? user_id,
		int? iotp_Transaction_Id
		);
	}
}
