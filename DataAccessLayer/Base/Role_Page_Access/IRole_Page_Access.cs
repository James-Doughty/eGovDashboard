using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IRole_Page_Access
	{
		Task<IList<Model.Role_Page_Access>> By_Role_Id(
		int? role_Id = null
		);
		Task<bool> Delete(
		int? page_Access_Id = null,
		int? role_Id = null,
		int? user_Id_Stamp = null
		);
		Task<Model.Role_Page_Access> Save(
		Model.Role_Page_Access __data
		);
	}
}
