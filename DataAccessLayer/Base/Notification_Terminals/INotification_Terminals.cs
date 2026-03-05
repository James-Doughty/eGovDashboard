using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface INotification_Terminals
	{
		Task<Model.Notification_Terminals> By_Id(
		int? id = null
		);
		Task<IList<Model.Notification_Terminals>> By_User_Id(
		int? user_Id = null
		);
	}
}
