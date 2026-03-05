namespace BusinessObjectLayer
{
	public partial interface IAccount_Type
	{
		public Task<Model.Account_Type> By_Id(
		int? id
		);
		public Task<IList<Model.Account_Type>> List(
		bool? onlyActive
		);
	}
}
