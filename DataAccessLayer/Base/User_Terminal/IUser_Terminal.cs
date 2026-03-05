using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IUser_Terminal
	{
		Task<IList<Model.User_Terminal>> By_User_ID(
		int? user_ID = null
		);
		Task<IList<Model.User_Terminal>> By_User_ID_Merchant_Id(
		int? user_ID = null,
		int? merchant_Id = null
		);
		Task<bool> Delete(
		int? terminal_Id = null,
		int? user_ID = null,
		int? user_Id_Stamp = null
		);
		Task<Model.User_Terminal> Save(
		Model.User_Terminal __data
		);
	}
}
