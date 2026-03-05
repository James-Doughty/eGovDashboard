namespace BusinessObjectLayer
{
	public partial interface IMerchant
	{
		public Task<Model.Merchant> By_Id(
		int? id
		);
		public Task<Model.Merchant> By_MID(
		string? mid
		);
		public Task<IList<Model.Merchant>> By_User_Id(
		int? user_Id
		);
		Task<IList<Model.Merchant>> List();
	}
}
