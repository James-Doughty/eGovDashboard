using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IGrid_Profile
	{
		Task<IList<Model.Grid_Profile>> Search(
		string? first_Name = null,
		string? last_Name = null,
		string? profileId = null,
		int? user_Id = null
		);
	}
}
