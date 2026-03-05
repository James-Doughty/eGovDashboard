using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IAccount_Type
	{
		Task<Model.Account_Type> By_Id(
		int? id = null
		);
		Task<IList<Model.Account_Type>> List(
		bool? onlyActive = null
		);
		Task<Model.Account_Type> Save(
		Model.Account_Type __data
		);
	}
}
