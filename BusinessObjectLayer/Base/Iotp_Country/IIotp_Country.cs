namespace BusinessObjectLayer
{
	public partial interface IIotp_Country
	{
		public Task<Model.Iotp_Country> By_Id(
		int? id
		);
		Task<IList<Model.Iotp_Country>> List();
	}
}
