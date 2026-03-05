namespace BusinessObjectLayer
{
	public partial interface IProfile_Details
	{
		public Task<IList<Model.Profile_Details>> By_Profile_Id(
		string? profile_Id
		);
	}
}
