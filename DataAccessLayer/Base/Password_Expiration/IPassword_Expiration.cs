using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IPassword_Expiration
	{
		Task<Model.Password_Expiration> Generate();
	}
}
