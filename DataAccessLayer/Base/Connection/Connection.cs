using System;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Connection : IConnection, IDisposable
	{
		#region injection
		public IOptions<Model.ConnectionStrings> __databaseConfiguration { get; set; }
		#endregion
		private SqlConnection? _connection = null;
		public SqlConnection? connection
		{
			get
			{
				if (_connection == null)
				{
					_connection = new Microsoft.Data.SqlClient.SqlConnection(connectionString: __databaseConfiguration.Value.SQLServer);
				}
				if (_connection.ConnectionString == "")
				{
					_connection = new Microsoft.Data.SqlClient.SqlConnection(connectionString: __databaseConfiguration.Value.SQLServer);
				}
				return _connection;
			}
			set
			{
				_connection = value;
			}
		}
		public ITransaction? Transaction { get; } = null;

		#region constructor
		public Connection(
		IOptions<Model.ConnectionStrings> __databaseConfiguration) => this.__databaseConfiguration = __databaseConfiguration;
		#endregion

		/// <summary>
		/// Create the connections
		/// </summary>
		/// <param name="id"></param>
		public ITransaction? BeginTransaction()
			{
			// Create the connection
			connection = new Microsoft.Data.SqlClient.SqlConnection(connectionString: __databaseConfiguration.Value.SQLServer);
			try
			{
				this.Open();
				var transaction = connection.BeginTransaction();
				return (ITransaction)(new Transaction(transaction));
			}
			catch
			{
				return null;
			}
		}

		/// <summary>
		/// Create the connections
		/// </summary>
		/// <param name="id"></param>
		public async Task<ITransaction?> BeginTransactionAsync()
			{
			// Create the connection
			connection = new Microsoft.Data.SqlClient.SqlConnection(connectionString: __databaseConfiguration.Value.SQLServer);
			try
			{
				await this.OpenAsync();
				var transaction = connection.BeginTransaction();
				return (ITransaction)(new Transaction(transaction));
			}
			catch
			{
				return null;
			}
		}

		/// <summary>
		/// Commit the connections
		/// </summary>
		/// <param name="id"></param>
		public void Commit()
		{
			Transaction?.Commit();
		}
		
		/// <summary>
		/// Rollback the connections
		/// </summary>
		/// <param name="id"></param>
		public void Rollback()
		{
			Transaction?.Rollback();
		}

		public void Open() {
			if (this.connection != null)
			{
				if (this.connection?.State != System.Data.ConnectionState.Open)
				{
					this.connection!.Open();
				}
			}
		}

		public async Task OpenAsync() {
			if (this.connection != null)
			{
				if (this.connection?.State != System.Data.ConnectionState.Open)
				{
					await this.connection!.OpenAsync();
				}
			}
		}

		public void Dispose()
		{
			try
			{
				Transaction?.Dispose();
			}
			catch { }

			try
			{
				if (connection != null)
				{
					if (connection.State != System.Data.ConnectionState.Closed)
						connection.Close();
					connection.Dispose();
					connection = null;
				}
			}
			catch { }
		}
	}
}
