using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class User_Status: IUser_Status
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.IUser_Status _user_Status;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public User_Status(DataAccessLayer.IUser_Status _user_Status)
		{
			// Assign the local variable with the reference
			this._user_Status = _user_Status;
		}

		public async Task<Model.User_Status> By_Id(
		int? id
		)
		{
			return await this._user_Status.By_Id(
			id:id
			);
		}
		public async Task<IList<Model.User_Status>> List()
		{
			return await this._user_Status.List();
		}
	}
}
