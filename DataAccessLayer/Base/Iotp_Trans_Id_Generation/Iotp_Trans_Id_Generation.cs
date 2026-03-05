using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Iotp_Trans_Id_Generation : IIotp_Trans_Id_Generation
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Iotp_Trans_Id_Generation(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="iotptrans_Id"></param>
		/// <returns>Task<Model.Iotp_Trans_Id_Generation></returns>
		public virtual async Task<Model.Iotp_Trans_Id_Generation> Dispute(
		string? iotptrans_Id = null
		)
		{
			Model.Iotp_Trans_Id_Generation __data = new();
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
			__cmd.CommandText = "[dbo].[Iotp_Trans_Id_Generation__Dispute]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotptrans_Id",iotptrans_Id);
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
		/// <param name="iotptrans_Id"></param>
		/// <returns>Task<Model.Iotp_Trans_Id_Generation></returns>
		public virtual async Task<Model.Iotp_Trans_Id_Generation> Dispute_Cancel(
		string? iotptrans_Id = null
		)
		{
			Model.Iotp_Trans_Id_Generation __data = new();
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
			__cmd.CommandText = "[dbo].[Iotp_Trans_Id_Generation__Dispute_Cancel]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotptrans_Id",iotptrans_Id);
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
		/// <param name="iotptrans_Id"></param>
		/// <param name="profile_Id"></param>
		/// <param name="user_Id_Stamp"></param>
		/// <returns>Task<Model.Iotp_Trans_Id_Generation></returns>
		public virtual async Task<Model.Iotp_Trans_Id_Generation> Payment(
		string? iotptrans_Id = null,
		string? profile_Id = null,
		int? user_Id_Stamp = null
		)
		{
			Model.Iotp_Trans_Id_Generation __data = new();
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
			__cmd.CommandText = "[dbo].[Iotp_Trans_Id_Generation__Payment]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotptrans_Id",iotptrans_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@profile_Id",profile_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_Id_Stamp",user_Id_Stamp);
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
		/// <param name="iotptrans_Id"></param>
		/// <param name="profile_Id"></param>
		/// <param name="user_Id_Stamp"></param>
		/// <returns>Task<Model.Iotp_Trans_Id_Generation></returns>
		public virtual async Task<Model.Iotp_Trans_Id_Generation> Profile(
		string? iotptrans_Id = null,
		string? profile_Id = null,
		int? user_Id_Stamp = null
		)
		{
			Model.Iotp_Trans_Id_Generation __data = new();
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
			__cmd.CommandText = "[dbo].[Iotp_Trans_Id_Generation__Profile]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotptrans_Id",iotptrans_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@profile_Id",profile_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_Id_Stamp",user_Id_Stamp);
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
		/// <param name="iotptrans_Id"></param>
		/// <returns>Task<Model.Iotp_Trans_Id_Generation></returns>
		public virtual async Task<Model.Iotp_Trans_Id_Generation> Refund(
		string? iotptrans_Id = null
		)
		{
			Model.Iotp_Trans_Id_Generation __data = new();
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
			__cmd.CommandText = "[dbo].[Iotp_Trans_Id_Generation__Refund]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotptrans_Id",iotptrans_Id);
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
		/// <param name="iotptrans_Id"></param>
		/// <returns>Task<Model.Iotp_Trans_Id_Generation></returns>
		public virtual async Task<Model.Iotp_Trans_Id_Generation> Refund_Cancel(
		string? iotptrans_Id = null
		)
		{
			Model.Iotp_Trans_Id_Generation __data = new();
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
			__cmd.CommandText = "[dbo].[Iotp_Trans_Id_Generation__Refund_Cancel]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotptrans_Id",iotptrans_Id);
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
		/// <param name="iotptrans_Id"></param>
		/// <returns>Task<Model.Iotp_Trans_Id_Generation></returns>
		public virtual async Task<Model.Iotp_Trans_Id_Generation> Void(
		string? iotptrans_Id = null
		)
		{
			Model.Iotp_Trans_Id_Generation __data = new();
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
			__cmd.CommandText = "[dbo].[Iotp_Trans_Id_Generation__Void]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotptrans_Id",iotptrans_Id);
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
		protected Model.Iotp_Trans_Id_Generation Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Iotp_Trans_Id_Generation __data = new()
			{
				Iotptrans_Id = __reader["Iotptrans_Id"] != DBNull.Value ? (string?)__reader["Iotptrans_Id"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
