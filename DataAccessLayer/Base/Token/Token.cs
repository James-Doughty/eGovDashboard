using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Token : IToken
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Token(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <returns>Task<Model.Token></returns>
		public virtual async Task<Model.Token> Current()
		{
			Model.Token __data = new();
			// Create the connection
			using var __connection = this.__connection.connection;
			// Create the command
			using var __cmd = new SqlCommand();
			// Assign the connection
			__cmd.Connection = __connection;
			// Set timeout
			__cmd.CommandTimeout = 0;
			// Set to be a stored procedure
			__cmd.CommandType = CommandType.StoredProcedure;
			// Set the name of the stored procedure
			__cmd.CommandText = "[dbo].[Token__Current]";
			// Open the connection
			await this.__connection.OpenAsync();
			using var __reader = await __cmd.ExecuteReaderAsync();
			while (await __reader.ReadAsync())
			{
				__data = Read(__reader);
			}
			return __data;
		}
		
		/// <summary>
		/// Read the data from the database and populate a model object.
		/// </summary>
		/// <param name="rdr">The SqlDataReader instance.</param>
		/// <returns>An instance of the model populated with data from the database.</returns>
		protected Model.Token Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Token __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				Key = __reader["Key"] != DBNull.Value ? (string?)__reader["Key"] : null,
				Active = __reader["Active"] != DBNull.Value ? (bool?)__reader["Active"] : null,
				Time_Stamp = __reader["Time_Stamp"] != DBNull.Value ? (DateTime?)__reader["Time_Stamp"] : null,
				Deactivated = __reader["DeActivated"] != DBNull.Value ? (DateTime?)__reader["DeActivated"] : null,
				Issuer = __reader["Issuer"] != DBNull.Value ? (string?)__reader["Issuer"] : null,
				Audience = __reader["Audience"] != DBNull.Value ? (string?)__reader["Audience"] : null,
				Lifetime = __reader["Lifetime"] != DBNull.Value ? (int?)__reader["Lifetime"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
