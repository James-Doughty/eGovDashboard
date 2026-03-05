using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IApplication_Email_Sent
	{
		Task<Model.Application_Email_Sent> Save(
		Model.Application_Email_Sent __data
		);
	}
}
