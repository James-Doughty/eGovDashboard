using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IGridTerminal
	{
		Task<IList<Model.GridTerminal>> Search(
		string? sortColumn = null,
		string? sortOrder = null,
		string? tid = null,
		string? terminal_Name = null,
		string? accounting_Template = null,
		int? merchant_Id = null
		);
	}
}
