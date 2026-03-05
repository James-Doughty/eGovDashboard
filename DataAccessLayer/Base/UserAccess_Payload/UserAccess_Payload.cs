using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class UserAccess_Payload : IUserAccess_Payload
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public UserAccess_Payload(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="userId"></param>
		/// <returns>Task<Model.UserAccess_Payload></returns>
		public virtual async Task<Model.UserAccess_Payload> userAccess_Payload(
		int? userId = null
		)
		{
			Model.UserAccess_Payload __data = new();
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
			__cmd.CommandText = "[dbo].[UserAccess_Payload]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@UserId",userId);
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
		protected Model.UserAccess_Payload Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.UserAccess_Payload __data = new()
			{
				Usermerchantterminalsjson = __reader["UserMerchantTerminalsJson"] != DBNull.Value ? (string?)__reader["UserMerchantTerminalsJson"] : null,
				Pageaccessjson = __reader["PageAccessJson"] != DBNull.Value ? (string?)__reader["PageAccessJson"] : null,
				Securityjson = __reader["SecurityJson"] != DBNull.Value ? (string?)__reader["SecurityJson"] : null,
				Password_Expired = __reader["Password_Expired"] != DBNull.Value ? (bool?)__reader["Password_Expired"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
