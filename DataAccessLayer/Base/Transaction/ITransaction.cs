using System;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface ITransaction : IDisposable
	{
		void Commit();
		void Rollback();
		SqlTransaction? transaction { get; }
		SqlConnection? Connection { get; }
	}
}
