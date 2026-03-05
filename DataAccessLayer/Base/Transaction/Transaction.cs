using System;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial class Transaction : ITransaction, IDisposable
	{
		private readonly SqlTransaction? _transaction;
		public Transaction() => _transaction = null;
		public Transaction(SqlTransaction transaction) => _transaction = transaction ?? throw new ArgumentNullException(nameof(transaction));
		public void Commit() => _transaction?.Commit();
		public void Rollback() => _transaction?.Rollback();
		public SqlTransaction? transaction { get { return _transaction; } }
		public void Dispose() => _transaction.Dispose();
		public SqlConnection? Connection { get { return _transaction?.Connection; } }
	}
}
