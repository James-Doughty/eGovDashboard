using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IUser_Password
	{
		Task<Model.User_Password> Save(
		Model.User_Password __data
		);
		Task<IList<Model.User_Password>> Uses_By_User_ID(
		int? user_ID = null
		);
	}
}
