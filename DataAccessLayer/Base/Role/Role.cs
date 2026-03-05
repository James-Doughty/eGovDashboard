using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Role : IRole
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Role(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="id"></param>
		/// <returns>Task<Model.Role></returns>
		public virtual async Task<Model.Role> By_Id(
		int? id = null
		)
		{
			Model.Role __data = new();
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
			__cmd.CommandText = "[dbo].[Role__By_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Id",id);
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
		/// <param name="user_Id"></param>
		/// <returns>Task<IList<Model.Role>></returns>
		public virtual async Task<IList<Model.Role>> By_User_Id(
		int? user_Id = null
		)
		{
			var __data = new List<Model.Role>();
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
			__cmd.CommandText = "[dbo].[Role__By_User_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_Id",user_Id);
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
		/// <param name="id"></param>
		/// <param name="user_Id_Stamp"></param>
		/// <returns>Task<bool></returns>
		public virtual async Task<bool> Delete(
		int? id = null,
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
			__cmd.CommandText = "[dbo].[Role__Delete]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Id",id);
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
		/// <returns>Task<Model.Role></returns>
		public virtual async Task<Model.Role> Save(
		Model.Role __data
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
			__cmd.CommandText = "[dbo].[Role__Save]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Id",__data.Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Role",__data.role);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@External_Account",__data.External_Account);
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
		protected Model.Role Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Role __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				role = __reader["Role"] != DBNull.Value ? (string?)__reader["Role"] : null,
				External_Account = __reader["External_Account"] != DBNull.Value ? (bool?)__reader["External_Account"] : null,
				Time_Stamp = __reader["Time_Stamp"] != DBNull.Value ? (DateTime?)__reader["Time_Stamp"] : null,
				User_Id_Stamp = __reader["User_Id_Stamp"] != DBNull.Value ? (int?)__reader["User_Id_Stamp"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
