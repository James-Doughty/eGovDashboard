namespace BusinessObjectLayer
{
	public partial interface IUser_Terminal
	{
		public Task<IList<Model.User_Terminal>> By_User_ID(
		int? user_ID
		);
		public Task<IList<Model.User_Terminal>> By_User_ID_Merchant_Id(
		int? user_ID,
		int? merchant_Id
		);
		public Task<bool> Delete(
		int? terminal_Id,
		int? user_ID,
		int? user_Id_Stamp
		);
		public Task<Model.User_Terminal> Save(
		Model.User_Terminal __data
		);
	}
}
