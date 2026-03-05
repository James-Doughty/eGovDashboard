namespace BusinessObjectLayer
{
	public partial interface INotification_Terminals
	{
        public Task<Model.Action_Result> Save(
        Model.Notification_Terminals? __data
        );

        public Task<Model.Action_Result> Delete(
        int? id
        );

        Task<IList<Model.Notification_Terminals>> By_User_Id();
    }
}
