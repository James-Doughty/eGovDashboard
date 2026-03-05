using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IIotp_Result
	{
		Task<IList<Model.Iotp_Result>> By_Result(
		string? result = null
		);
	}
}
