using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IGridUser
	{
		Task<IList<Model.GridUser>> Search(
		int? user_Id = null,
		int? pageNumber = null,
		int? pageSize = null,
		string? sortColumn = null,
		string? sortDirection = null,
		string? filterFirst = null,
		string? filterLast = null,
		string? filterEmail = null,
		int? filterRole = null,
		int? filterStatus = null,
		int? filterMerchant = null,
		int? userId = null
		);
	}
}
