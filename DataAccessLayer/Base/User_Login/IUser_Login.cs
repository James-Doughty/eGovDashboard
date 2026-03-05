using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IUser_Login
	{
		Task<Model.User_Login> Save(
		Model.User_Login __data
		);
	}
}
