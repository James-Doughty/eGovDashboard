using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IIotp_Transaction
	{
		Task<IList<Model.Iotp_Transaction>> By_Iotptrans_Id(
		string? iotptrans_Id = null
		);
		Task<Model.Iotp_Transaction> Save(
		Model.Iotp_Transaction __data
		);
	}
}
