using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IGrid_Invoice_Group
	{
		Task<IList<Model.Grid_Invoice_Group>> grid_Invoice_Group(
		string? name = null,
		int? invoice_Group_Id = null
		);
	}
}
