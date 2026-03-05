using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IControl_Page_Access
	{
		Task<IList<Model.Control_Page_Access>> By_Role_Id(
		int? role_Id = null
		);
	}
}
