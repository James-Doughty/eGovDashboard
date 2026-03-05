namespace BusinessObjectLayer
{
	public partial interface IAccount_Type
	{
		public Task<Model.Action_Result> Save(Model.Account_Type data);
	}
}
