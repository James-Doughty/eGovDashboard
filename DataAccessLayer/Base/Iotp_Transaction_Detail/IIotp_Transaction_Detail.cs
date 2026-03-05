using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IIotp_Transaction_Detail
	{
		Task<Model.Iotp_Transaction_Detail> By_Id(
		int? user_id = null,
		int? iotp_Transaction_Id = null
		);
		Task<Model.Iotp_Transaction_Detail> By_IotpTrans_Id(
		int? user_id = null,
		string? iotptrans_Id = null
		);
	}
}
