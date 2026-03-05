using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IUserAccess_Payload
	{
		Task<Model.UserAccess_Payload> userAccess_Payload(
		int? userId = null
		);
	}
}
