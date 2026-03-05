using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IePay
	{
		Task<Model.ePay> Generate(
		string? returnPage = null,
		string? page = null,
		string? profileId = null
		);
	}
}
