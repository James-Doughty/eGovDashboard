namespace BusinessObjectLayer
{
	public partial interface IContact_Type
	{
		Task<IList<Model.Contact_Type>> List();
	}
}
