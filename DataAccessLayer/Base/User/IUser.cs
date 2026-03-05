using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IUser
	{
		Task<Model.User> By_Email(
		string? email = null
		);
		Task<Model.User> By_Id(
		int? id = null
		);
		Task<Model.User> By_OID_TID_Email(
		string? oid = null,
		string? tid = null,
		string? email = null
		);
		Task<Model.User> By_UserId_Email(
		string? userId = null,
		string? email = null
		);
		Task<Model.User> By_UserName(
		string? userName = null
		);
		Task<bool> Delete(
		int? id = null,
		int? user_Id_Stamp = null
		);
		Task<Model.User> Save(
		Model.User __data
		);
	}
}
