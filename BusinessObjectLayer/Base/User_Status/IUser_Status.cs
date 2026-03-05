namespace BusinessObjectLayer
{
	public partial interface IUser_Status
	{
		public Task<Model.User_Status> By_Id(
		int? id
		);
		Task<IList<Model.User_Status>> List();
	}
}
