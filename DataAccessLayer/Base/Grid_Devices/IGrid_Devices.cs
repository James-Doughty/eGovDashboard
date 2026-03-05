using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IGrid_Devices
	{
		Task<IList<Model.Grid_Devices>> grid_Devices(
		string? hsn = null,
		string? referenceName = null,
		int? accountTypeId = null,
		int? user_Id = null
		);
	}
}
