using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Configuration : IConfiguration
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Configuration(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="id"></param>
		/// <returns>Task<Model.Configuration></returns>
		public virtual async Task<Model.Configuration> By_Id(
		int? id = null
		)
		{
			Model.Configuration __data = new();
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
			__cmd.CommandText = "[dbo].[Configuration__By_Id]";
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
		/// <returns>Task<Model.Configuration></returns>
		public virtual async Task<Model.Configuration> Default_Role()
		{
			Model.Configuration __data = new();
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
			__cmd.CommandText = "[dbo].[Configuration__Default_Role]";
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
		/// <returns>Task<Model.Configuration></returns>
		public virtual async Task<Model.Configuration> Default_Service_Fee()
		{
			Model.Configuration __data = new();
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
			__cmd.CommandText = "[dbo].[Configuration__Default_Service_Fee]";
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
		/// <returns>Task<Model.Configuration></returns>
		public virtual async Task<Model.Configuration> Email()
		{
			Model.Configuration __data = new();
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
			__cmd.CommandText = "[dbo].[Configuration__Email]";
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
		/// <returns>Task<Model.Configuration></returns>
		public virtual async Task<Model.Configuration> ePay_Redirect()
		{
			Model.Configuration __data = new();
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
			__cmd.CommandText = "[dbo].[Configuration__ePay_Redirect]";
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
		/// <returns>Task<Model.Configuration></returns>
		public virtual async Task<Model.Configuration> ePay_Service_URL()
		{
			Model.Configuration __data = new();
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
			__cmd.CommandText = "[dbo].[Configuration__ePay_Service_URL]";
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
		/// <returns>Task<Model.Configuration></returns>
		public virtual async Task<Model.Configuration> Inactivity_Timeout()
		{
			Model.Configuration __data = new();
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
			__cmd.CommandText = "[dbo].[Configuration__Inactivity_Timeout]";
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
		/// <returns>Task<Model.Configuration></returns>
		public virtual async Task<Model.Configuration> Report_Render()
		{
			Model.Configuration __data = new();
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
			__cmd.CommandText = "[dbo].[Configuration__Report_Render]";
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
		/// <returns>Task<Model.Configuration></returns>
		public virtual async Task<Model.Configuration> Report_Viewer()
		{
			Model.Configuration __data = new();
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
			__cmd.CommandText = "[dbo].[Configuration__Report_Viewer]";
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
		/// <param name="int? id = null"></param>
		/// <returns>Task<Model.Configuration></returns>
		public virtual async Task<Model.Configuration> Save(
		Model.Configuration __data,
		int? id = null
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
			__cmd.CommandText = "[dbo].[Configuration__Save]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Id",id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Name",__data.Name);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Value",__data.Value);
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
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <returns>Task<Model.Configuration></returns>
		public virtual async Task<Model.Configuration> Service_Account()
		{
			Model.Configuration __data = new();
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
			__cmd.CommandText = "[dbo].[Configuration__Service_Account]";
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
		/// <returns>Task<Model.Configuration></returns>
		public virtual async Task<Model.Configuration> Two_Factor_Authentication()
		{
			Model.Configuration __data = new();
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
			__cmd.CommandText = "[dbo].[Configuration__Two_Factor_Authentication]";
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
		protected Model.Configuration Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Configuration __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				Name = __reader["Name"] != DBNull.Value ? (string?)__reader["Name"] : null,
				Value = __reader["Value"] != DBNull.Value ? (string?)__reader["Value"] : null,
				Time_Stamp = __reader["Time_Stamp"] != DBNull.Value ? (DateTime?)__reader["Time_Stamp"] : null,
				User_Id_Stamp = __reader["User_Id_Stamp"] != DBNull.Value ? (int?)__reader["User_Id_Stamp"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
