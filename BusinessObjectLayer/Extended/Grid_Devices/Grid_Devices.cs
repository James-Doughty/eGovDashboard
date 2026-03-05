using BusinessObjectLayer.Security;
using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class Grid_Devices: IGrid_Devices
	{
        private readonly IUserToken? userToken; // Optional user token for authentication
        /// Add a reference to the interface
        private readonly DataAccessLayer.IGrid_Devices __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public Grid_Devices(DataAccessLayer.IGrid_Devices __ref, IUserToken userToken)
		{
			// Assign the local variable with the reference
			this.__ref = __ref;
            this.userToken = userToken;
        }

		public async Task<IList<Model.Grid_Devices>?> grid_Devices(
		string? hsn,
		string? referenceName,
		int? accountTypeId
		)
		{
			// Check if the user token is not null
			if (this.userToken != null)
			{
				// Get the user from the user token
				var user = await this.userToken.GetUser();

				// If the user is valid, proceed with the search
				if (user != null)
				{
					return await this.__ref.grid_Devices(
						hsn: hsn,
						referenceName: referenceName,
						accountTypeId: accountTypeId,
						user_Id: user.Id
					);
				}
			}
			return null;
		}
	}
}
