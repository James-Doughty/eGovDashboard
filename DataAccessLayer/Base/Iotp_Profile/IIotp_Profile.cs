using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IIotp_Profile
	{
		Task<Model.Iotp_Profile> By_Id(
		int? id = null
		);
		Task<Model.Iotp_Profile> By_ProfileId_Account_Id(
		string? profileId = null,
		int? account_Id = null
		);
		Task<bool> Delete_By_Profile_Id_Account_Id(
		string? profileId = null,
		int? account_Id = null,
		int? user_Id_Stamp = null
		);
	}
}
