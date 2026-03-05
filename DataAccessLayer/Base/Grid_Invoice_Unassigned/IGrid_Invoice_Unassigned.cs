using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IGrid_Invoice_Unassigned
	{
		Task<IList<Model.Grid_Invoice_Unassigned>> grid_Invoice_Unassigned();
	}
}
