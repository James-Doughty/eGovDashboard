namespace BusinessObjectLayer
{
	public partial interface IIotp_Transaction_Status
	{
		public Task<Model.Iotp_Transaction_Status> By_Id(
		int? id
		);
		Task<IList<Model.Iotp_Transaction_Status>> List();
	}
}
