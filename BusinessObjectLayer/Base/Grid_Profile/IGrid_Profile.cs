namespace BusinessObjectLayer
{
	public partial interface IGrid_Profile
	{
		public Task<IList<Model.Grid_Profile>> Search(
		string? first_Name,
		string? last_Name,
		string? profileId,
		int? user_Id
		);
	}
}
