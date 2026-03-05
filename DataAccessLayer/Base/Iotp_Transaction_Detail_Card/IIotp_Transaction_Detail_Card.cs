using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IIotp_Transaction_Detail_Card
	{
		Task<Model.Iotp_Transaction_Detail_Card> By_Iotp_Trans_Id(
		string? iotp_Trans_Id = null
		);
		Task<Model.Iotp_Transaction_Detail_Card> By_Profile_Id_Account_Id(
		string? profile_Id = null,
		int? account_Id = null
		);
		Task<Model.Iotp_Transaction_Detail_Card> Save(
		Model.Iotp_Transaction_Detail_Card __data
		);
	}
}
