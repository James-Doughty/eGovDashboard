using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IContact
	{
		Task<IList<Model.Contact>> Agency_Admin(
		int? id = null
		);
		Task<Model.Contact> By_User_Id(
		int? user_Id = null
		);
		Task<Model.Contact> Save(
		Model.Contact __data
		);
	}
}
