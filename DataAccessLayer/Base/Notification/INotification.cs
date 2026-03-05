using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface INotification
	{
		Task<bool> Delete(
		int? id = null,
		int? user_Id_Stamp = null
		);
		Task<Model.Notification> Save(
		Model.Notification __data
		);
	}
}
