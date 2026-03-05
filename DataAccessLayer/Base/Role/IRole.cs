using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IRole
	{
		Task<Model.Role> By_Id(
		int? id = null
		);
		Task<IList<Model.Role>> By_User_Id(
		int? user_Id = null
		);
		Task<bool> Delete(
		int? id = null,
		int? user_Id_Stamp = null
		);
		Task<Model.Role> Save(
		Model.Role __data
		);
	}
}
