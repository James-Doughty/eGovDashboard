using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class User_Preferences : IUser_Preferences
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public User_Preferences(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="user_Id"></param>
		/// <param name="page_Access_ID"></param>
		/// <returns>Task<Model.User_Preferences></returns>
		public virtual async Task<Model.User_Preferences> By_User_Id_Page_Access_ID(
		int? user_Id = null,
		int? page_Access_ID = null
		)
		{
			Model.User_Preferences __data = new();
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
			__cmd.CommandText = "[dbo].[User_Preferences__By_User_Id_Page_Access_ID]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_Id",user_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Page_Access_ID",page_Access_ID);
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
		/// <param name="__data"></param>
		/// <returns>Task<Model.User_Preferences></returns>
		public virtual async Task<Model.User_Preferences> Save(
		Model.User_Preferences __data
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
			__cmd.CommandText = "[dbo].[User_Preferences__Save]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Id",__data.Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_Id",__data.User_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Page_Access_ID",__data.Page_Access_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Preferences",__data.Preferences);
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
		protected Model.User_Preferences Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.User_Preferences __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				User_Id = __reader["User_Id"] != DBNull.Value ? (int?)__reader["User_Id"] : null,
				Page_Access_Id = __reader["Page_Access_ID"] != DBNull.Value ? (int?)__reader["Page_Access_ID"] : null,
				Preferences = __reader["Preferences"] != DBNull.Value ? (string?)__reader["Preferences"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
