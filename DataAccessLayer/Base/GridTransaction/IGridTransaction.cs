using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IGridTransaction
	{
		Task<IList<Model.GridTransaction>> Search(
		DateTime? capture_date_start,
		DateTime? capture_date_end,
		string? sort = null,
		int? page = null,
		int? pagesize = null,
		int? user_id = null,
		string? merchant_filter = null,
		string? terminal_filter = null,
		string? data_filter = null,
		decimal? from_amount = null,
		decimal? to_amount = null,
		string? iotp_Transaction_Status_Id = null,
		int? id = null
		);
	}
}
