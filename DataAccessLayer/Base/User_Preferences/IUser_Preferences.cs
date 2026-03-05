using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IUser_Preferences
	{
		Task<Model.User_Preferences> By_User_Id_Page_Access_ID(
		int? user_Id = null,
		int? page_Access_ID = null
		);
		Task<Model.User_Preferences> Save(
		Model.User_Preferences __data
		);
	}
}
