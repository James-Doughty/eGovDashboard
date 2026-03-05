using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Password_Expiration : IPassword_Expiration
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Password_Expiration(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <returns>Task<Model.Password_Expiration></returns>
		public virtual async Task<Model.Password_Expiration> Generate()
		{
			Model.Password_Expiration __data = new();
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
			__cmd.CommandText = "[dbo].[Password_Expiration__Generate]";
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
		protected Model.Password_Expiration Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Password_Expiration __data = new()
			{
				Expiration = __reader["Expiration"] != DBNull.Value ? (DateTime?)__reader["Expiration"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
