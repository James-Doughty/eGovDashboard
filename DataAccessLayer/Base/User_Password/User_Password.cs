using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class User_Password : IUser_Password
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public User_Password(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="__data"></param>
		/// <returns>Task<Model.User_Password></returns>
		public virtual async Task<Model.User_Password> Save(
		Model.User_Password __data
		)
		{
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
			__cmd.CommandText = "[dbo].[User_Password__Save]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Id",__data.Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_ID",__data.User_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Password",__data.Password);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@DateAdded",__data.Dateadded);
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
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="user_ID"></param>
		/// <returns>Task<IList<Model.User_Password>></returns>
		public virtual async Task<IList<Model.User_Password>> Uses_By_User_ID(
		int? user_ID = null
		)
		{
			var __data = new List<Model.User_Password>();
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
			__cmd.CommandText = "[dbo].[User_Password__Uses_By_User_ID]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_ID",user_ID);
			// Open the connection
			await this.__connection.OpenAsync();
			using var __reader = await __cmd.ExecuteReaderAsync();
			while (await __reader.ReadAsync())
			{
				__data.Add(Read(__reader));
			}
			return __data;
		}
		
		/// <summary>
		/// Read the data from the database and populate a model object.
		/// </summary>
		/// <param name="rdr">The SqlDataReader instance.</param>
		/// <returns>An instance of the model populated with data from the database.</returns>
		protected Model.User_Password Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.User_Password __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				User_Id = __reader["User_ID"] != DBNull.Value ? (int?)__reader["User_ID"] : null,
				Password = __reader["Password"] != DBNull.Value ? (string?)__reader["Password"] : null,
				Dateadded = __reader["DateAdded"] != DBNull.Value ? (DateTime?)__reader["DateAdded"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
