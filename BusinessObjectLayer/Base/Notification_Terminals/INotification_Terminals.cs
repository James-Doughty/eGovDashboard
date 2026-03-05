namespace BusinessObjectLayer
{
	public partial interface INotification_Terminals
	{
		public Task<Model.Notification_Terminals> By_Id(
		int? id
		);
	}
}
