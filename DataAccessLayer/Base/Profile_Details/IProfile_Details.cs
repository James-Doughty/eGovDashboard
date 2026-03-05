using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IProfile_Details
	{
		Task<IList<Model.Profile_Details>> By_Profile_Id(
		string? profile_Id = null
		);
	}
}
