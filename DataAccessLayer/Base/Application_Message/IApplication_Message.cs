using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IApplication_Message
	{
		Task<Model.Application_Message> Generate(
		int? id = null,
		string? data = null
		);
	}
}
