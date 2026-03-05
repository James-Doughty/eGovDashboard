using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IUser_Password_Reset
	{
		Task<Model.User_Password_Reset> By_User_ID_Active(
		int? user_ID = null
		);
		Task<Model.User_Password_Reset> Save(
		Model.User_Password_Reset __data
		);
	}
}
