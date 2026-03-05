using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface INotification_Type
	{
		Task<IList<Model.Notification_Type>> List();
	}
}
