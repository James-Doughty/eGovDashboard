namespace BusinessObjectLayer
{
	public partial interface INotification_Type
	{
		Task<IList<Model.Notification_Type>> List();
	}
}
