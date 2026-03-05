using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IUser_Connection
	{
		Task<Model.User_Connection> Save(
		Model.User_Connection __data
		);
	}
}
