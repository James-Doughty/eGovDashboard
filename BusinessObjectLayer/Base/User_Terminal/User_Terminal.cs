using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class User_Terminal: IUser_Terminal
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.IUser_Terminal _user_Terminal;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public User_Terminal(DataAccessLayer.IUser_Terminal _user_Terminal)
		{
			// Assign the local variable with the reference
			this._user_Terminal = _user_Terminal;
		}

		public async Task<IList<Model.User_Terminal>> By_User_ID(
		int? user_ID
		)
		{
			return await this._user_Terminal.By_User_ID(
			user_ID:user_ID
			);
		}
		public async Task<IList<Model.User_Terminal>> By_User_ID_Merchant_Id(
		int? user_ID,
		int? merchant_Id
		)
		{
			return await this._user_Terminal.By_User_ID_Merchant_Id(
			user_ID:user_ID,
			merchant_Id:merchant_Id
			);
		}
		public async Task<bool> Delete(
		int? terminal_Id,
		int? user_ID,
		int? user_Id_Stamp
		)
		{
			return await this._user_Terminal.Delete(
			terminal_Id:terminal_Id,
			user_ID:user_ID,
			user_Id_Stamp:user_Id_Stamp
			);
		}
		public async Task<Model.User_Terminal> Save(
		Model.User_Terminal __data
		)
		{
			return await this._user_Terminal.Save(
			__data:__data
			);
		}
	}
}
