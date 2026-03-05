using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IImport
	{
		Task<IList<Model.Import>> By_Iotptrans_Id(
		string? iotptrans_Id = null
		);
	}
}
