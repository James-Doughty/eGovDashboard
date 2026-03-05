using System;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial interface IConnection : IDisposable
	{
		IOptions<Model.ConnectionStrings> __databaseConfiguration { get; set; }
		SqlConnection? connection { get; set; }
		ITransaction? Transaction { get; }    // Abstract SqlTransaction
		ITransaction? BeginTransaction();       // transaction start
		Task<ITransaction?> BeginTransactionAsync();       // Async transaction start
		void Commit();
		void Rollback();
		Task OpenAsync();
		void Open();
	}
}
