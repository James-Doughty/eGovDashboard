using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Device : IDevice
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Device(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="account_Type_Id"></param>
		/// <returns>Task<IList<Model.Device>></returns>
		public virtual async Task<IList<Model.Device>> By_Account_Type_Id(
		int? account_Type_Id = null
		)
		{
			var __data = new List<Model.Device>();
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
			__cmd.CommandText = "[dbo].[Device__By_Account_Type_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Account_Type_Id",account_Type_Id);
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
		/// <param name="hsn"></param>
		/// <returns>Task<Model.Device></returns>
		public virtual async Task<Model.Device> By_HSN(
		string? hsn = null
		)
		{
			Model.Device __data = new();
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
			__cmd.CommandText = "[dbo].[Device__By_HSN]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@HSN",hsn);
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
		/// <param name="id"></param>
		/// <returns>Task<Model.Device></returns>
		public virtual async Task<Model.Device> By_Id(
		int? id = null
		)
		{
			Model.Device __data = new();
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
			__cmd.CommandText = "[dbo].[Device__By_Id]";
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
		/// <param name="reference_Name"></param>
		/// <returns>Task<IList<Model.Device>></returns>
		public virtual async Task<IList<Model.Device>> By_Reference_Name(
		string? reference_Name = null
		)
		{
			var __data = new List<Model.Device>();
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
			__cmd.CommandText = "[dbo].[Device__By_Reference_Name]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Reference_Name",reference_Name);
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
			__cmd.CommandText = "[dbo].[Device__Delete]";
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
		/// <returns>Task<Model.Device></returns>
		public virtual async Task<Model.Device> Save(
		Model.Device __data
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
			__cmd.CommandText = "[dbo].[Device__Save]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Id",__data.Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Account_Type_Id",__data.Account_Type_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@HSN",__data.Hsn);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@MerchantId",__data.Merchantid);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@TerminalId",__data.Terminalid);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_Id_Stamp",__data.User_Id_Stamp);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Reference_Name",__data.Reference_Name);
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
		protected Model.Device Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Device __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				Account_Type_Id = __reader["Account_Type_Id"] != DBNull.Value ? (int?)__reader["Account_Type_Id"] : null,
				Hsn = __reader["HSN"] != DBNull.Value ? (string?)__reader["HSN"] : null,
				Merchantid = __reader["MerchantId"] != DBNull.Value ? (int?)__reader["MerchantId"] : null,
				Terminalid = __reader["TerminalId"] != DBNull.Value ? (int?)__reader["TerminalId"] : null,
				Time_Stamp = __reader["Time_Stamp"] != DBNull.Value ? (DateTime?)__reader["Time_Stamp"] : null,
				User_Id_Stamp = __reader["User_Id_Stamp"] != DBNull.Value ? (int?)__reader["User_Id_Stamp"] : null,
				Reference_Name = __reader["Reference Name"] != DBNull.Value ? (string?)__reader["Reference Name"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
