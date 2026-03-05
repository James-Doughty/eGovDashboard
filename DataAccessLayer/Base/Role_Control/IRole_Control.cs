using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IRole_Control
	{
		Task<IList<Model.Role_Control>> By_Role_Id(
		int? role_Id = null
		);
		Task<bool> Delete(
		int? control_Id = null,
		int? role_Id = null,
		int? user_Id_Stamp = null
		);
		Task<Model.Role_Control> Save(
		Model.Role_Control __data
		);
	}
}
