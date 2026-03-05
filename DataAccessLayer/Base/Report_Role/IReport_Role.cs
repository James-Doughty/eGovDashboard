using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IReport_Role
	{
		Task<IList<Model.Report_Role>> By_Role_Id(
		int? role_Id = null
		);
		Task<bool> Delete(
		int? report_Id = null,
		int? role_Id = null,
		int? user_Id_Stamp = null
		);
		Task<Model.Report_Role> Save(
		Model.Report_Role __data
		);
	}
}
