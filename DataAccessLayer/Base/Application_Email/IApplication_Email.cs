using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IApplication_Email
	{
		Task<Model.Application_Email> Generate(
		int? id = null,
		string? data = null
		);
	}
}
