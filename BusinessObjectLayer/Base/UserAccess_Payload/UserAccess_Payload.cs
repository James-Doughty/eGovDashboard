using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class UserAccess_Payload: IUserAccess_Payload
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.IUserAccess_Payload _userAccess_Payload;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public UserAccess_Payload(DataAccessLayer.IUserAccess_Payload _userAccess_Payload)
		{
			// Assign the local variable with the reference
			this._userAccess_Payload = _userAccess_Payload;
		}

		public async Task<Model.UserAccess_Payload> userAccess_Payload(
		int? userId
		)
		{
			return await this._userAccess_Payload.userAccess_Payload(
			userId:userId
			);
		}
	}
}
