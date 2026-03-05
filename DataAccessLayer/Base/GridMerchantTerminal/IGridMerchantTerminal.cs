using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IGridMerchantTerminal
	{
		Task<IList<Model.GridMerchantTerminal>> Search(
		int? pageNumber = null,
		int? pageSize = null,
		string? sortColumn = null,
		string? sortOrder = null,
		string? mid = null,
		string? merchant_Name = null,
		string? shortName = null,
		string? stateOrg = null,
		int? merchant_Id = null
		);
	}
}
