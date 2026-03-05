using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IMerchant
	{
		Task<Model.Merchant> By_Id(
		int? id = null
		);
		Task<IList<Model.Merchant>> By_Iotp_Trans_Id(
		string? iotp_Trans_Id = null,
		bool? include_Service_Fee = null
		);
		Task<Model.Merchant> By_MID(
		string? mid = null
		);
		Task<IList<Model.Merchant>> By_Profile_Id(
		string? profile_Id = null
		);
		Task<IList<Model.Merchant>> By_User_Id(
		int? user_Id = null
		);
		Task<bool> Delete(
		int? id = null,
		int? user_Id_Stamp = null
		);
		Task<IList<Model.Merchant>> List();
		Task<Model.Merchant> Save(
		Model.Merchant __data
		);
	}
}
