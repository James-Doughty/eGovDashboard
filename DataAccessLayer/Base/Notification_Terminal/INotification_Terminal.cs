using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface INotification_Terminal
	{
		Task<IList<Model.Notification_Terminal>> By_Notification_Id(
		int? notification_Id = null
		);
		Task<bool> Delete(
		int? notification_Id = null,
		int? terminal_Id = null,
		int? user_Id_Stamp = null
		);
		Task<Model.Notification_Terminal> Save(
		Model.Notification_Terminal __data
		);
	}
}
