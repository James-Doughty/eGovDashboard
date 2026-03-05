using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Role_Page_Access : IRole_Page_Access
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Role_Page_Access(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="role_Id"></param>
		/// <returns>Task<IList<Model.Role_Page_Access>></returns>
		public virtual async Task<IList<Model.Role_Page_Access>> By_Role_Id(
		int? role_Id = null
		)
		{
			var __data = new List<Model.Role_Page_Access>();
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
			__cmd.CommandText = "[dbo].[Role_Page_Access__By_Role_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Role_Id",role_Id);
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
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="page_Access_Id"></param>
		/// <param name="role_Id"></param>
		/// <param name="user_Id_Stamp"></param>
		/// <returns>Task<bool></returns>
		public virtual async Task<bool> Delete(
		int? page_Access_Id = null,
		int? role_Id = null,
		int? user_Id_Stamp = null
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
			__cmd.CommandText = "[dbo].[Role_Page_Access__Delete]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Page_Access_Id",page_Access_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Role_Id",role_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_Id_Stamp",user_Id_Stamp);
			// Open the connection
			await this.__connection.OpenAsync();
			// Execute the command
			var __reader = await __cmd.ExecuteNonQueryAsync();
			// Return the results
			return __reader > 0;
		}
		
		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="__data"></param>
		/// <returns>Task<Model.Role_Page_Access></returns>
		public virtual async Task<Model.Role_Page_Access> Save(
		Model.Role_Page_Access __data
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
			__cmd.CommandText = "[dbo].[Role_Page_Access__Save]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Page_Access_Id",__data.Page_Access_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Role_Id",__data.Role_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_Id_Stamp",__data.User_Id_Stamp);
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
		protected Model.Role_Page_Access Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Role_Page_Access __data = new()
			{
				Page_Access_Id = __reader["Page_Access_Id"] != DBNull.Value ? (int?)__reader["Page_Access_Id"] : null,
				Role_Id = __reader["Role_Id"] != DBNull.Value ? (int?)__reader["Role_Id"] : null,
				Time_Stamp = __reader["Time_Stamp"] != DBNull.Value ? (DateTime?)__reader["Time_Stamp"] : null,
				User_Id_Stamp = __reader["User_Id_Stamp"] != DBNull.Value ? (int?)__reader["User_Id_Stamp"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
