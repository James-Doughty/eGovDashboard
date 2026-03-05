using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class Notification_Type: INotification_Type
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.INotification_Type _notification_Type;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public Notification_Type(DataAccessLayer.INotification_Type _notification_Type)
		{
			// Assign the local variable with the reference
			this._notification_Type = _notification_Type;
		}

		public async Task<IList<Model.Notification_Type>> List()
		{
			return await this._notification_Type.List();
		}
	}
}
