using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IRole_Right
	{
		Task<IList<Model.Role_Right>> By_Role_Id(
		int? role_Id = null
		);
		Task<bool> Delete(
		int? role_Id = null,
		int? right_Id = null,
		int? user_Id_Stamp = null
		);
		Task<Model.Role_Right> Save(
		Model.Role_Right __data
		);
	}
}
