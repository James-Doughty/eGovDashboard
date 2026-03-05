using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IIotp_Customer
	{
		Task<Model.Iotp_Customer> By_Iotp_Trans_Id(
		string? iotp_Trans_Id = null
		);
		Task<Model.Iotp_Customer> By_Profile_Id_Account_Id(
		string? profile_Id = null,
		int? account_Id = null
		);
		Task<Model.Iotp_Customer> Save(
		Model.Iotp_Customer __data
		);
	}
}
