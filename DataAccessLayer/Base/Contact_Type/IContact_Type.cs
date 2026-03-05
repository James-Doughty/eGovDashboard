using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IContact_Type
	{
		Task<IList<Model.Contact_Type>> List();
	}
}
