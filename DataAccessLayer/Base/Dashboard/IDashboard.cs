using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IDashboard
	{
		Task<Model.Dashboard> User(
		int? user_id = null
		);
	}
}
