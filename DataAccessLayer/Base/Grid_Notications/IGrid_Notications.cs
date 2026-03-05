using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IGrid_Notications
	{
		Task<IList<Model.Grid_Notications>> grid_Notications(
		int? user_Id = null
		);
	}
}
