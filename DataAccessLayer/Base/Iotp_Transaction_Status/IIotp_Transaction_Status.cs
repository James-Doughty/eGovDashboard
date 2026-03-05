using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IIotp_Transaction_Status
	{
		Task<Model.Iotp_Transaction_Status> By_Id(
		int? id = null
		);
		Task<IList<Model.Iotp_Transaction_Status>> By_Transaction_State(
		string? transaction_State = null
		);
		Task<IList<Model.Iotp_Transaction_Status>> List();
	}
}
