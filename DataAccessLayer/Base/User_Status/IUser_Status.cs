using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IUser_Status
	{
		Task<Model.User_Status> By_Id(
		int? id = null
		);
		Task<IList<Model.User_Status>> List();
	}
}
