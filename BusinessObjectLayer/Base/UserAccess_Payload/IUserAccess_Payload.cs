namespace BusinessObjectLayer
{
	public partial interface IUserAccess_Payload
	{
		public Task<Model.UserAccess_Payload> userAccess_Payload(
		int? userId
		);
	}
}
