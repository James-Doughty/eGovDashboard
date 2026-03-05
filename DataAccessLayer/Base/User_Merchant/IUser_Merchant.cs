using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IUser_Merchant
	{
		Task<IList<Model.User_Merchant>> By_User_ID(
		int? user_ID = null
		);
		Task<bool> Delete(
		int? merchant_Id = null,
		int? user_ID = null,
		int? user_Id_Stamp = null
		);
		Task<Model.User_Merchant> Save(
		Model.User_Merchant __data
		);
	}
}
