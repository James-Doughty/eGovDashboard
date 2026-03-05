using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class Profile_Details: IProfile_Details
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.IProfile_Details _profile_Details;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public Profile_Details(DataAccessLayer.IProfile_Details _profile_Details)
		{
			// Assign the local variable with the reference
			this._profile_Details = _profile_Details;
		}

		public async Task<IList<Model.Profile_Details>> By_Profile_Id(
		string? profile_Id
		)
		{
			return await this._profile_Details.By_Profile_Id(
			profile_Id:profile_Id
			);
		}
	}
}
