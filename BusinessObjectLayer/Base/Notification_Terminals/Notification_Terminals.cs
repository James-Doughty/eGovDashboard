using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class Notification_Terminals: INotification_Terminals
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.INotification_Terminals _notification_Terminals;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public Notification_Terminals(DataAccessLayer.INotification_Terminals _notification_Terminals)
		{
			// Assign the local variable with the reference
			this._notification_Terminals = _notification_Terminals;
		}

		public async Task<Model.Notification_Terminals> By_Id(
		int? id
		)
		{
			return await this._notification_Terminals.By_Id(
			id:id
			);
		}
	}
}
