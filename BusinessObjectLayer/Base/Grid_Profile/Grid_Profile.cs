using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class Grid_Profile: IGrid_Profile
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.IGrid_Profile _grid_Profile;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public Grid_Profile(DataAccessLayer.IGrid_Profile _grid_Profile)
		{
			// Assign the local variable with the reference
			this._grid_Profile = _grid_Profile;
		}

		public async Task<IList<Model.Grid_Profile>> Search(
		string? first_Name,
		string? last_Name,
		string? profileId,
		int? user_Id
		)
		{
			return await this._grid_Profile.Search(
			first_Name:first_Name,
			last_Name:last_Name,
			profileId:profileId,
			user_Id:user_Id
			);
		}
	}
}
