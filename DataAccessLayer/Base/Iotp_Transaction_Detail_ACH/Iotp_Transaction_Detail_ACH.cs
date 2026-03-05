using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Iotp_Transaction_Detail_ACH : IIotp_Transaction_Detail_ACH
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Iotp_Transaction_Detail_ACH(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="account"></param>
		/// <returns>Task<IList<Model.Iotp_Transaction_Detail_ACH>></returns>
		public virtual async Task<IList<Model.Iotp_Transaction_Detail_ACH>> By_Account(
		string? account = null
		)
		{
			var __data = new List<Model.Iotp_Transaction_Detail_ACH>();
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
			__cmd.CommandText = "[dbo].[Iotp_Transaction_Detail_ACH__By_Account]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Account",account);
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
		/// <param name="account_Type_Id"></param>
		/// <returns>Task<IList<Model.Iotp_Transaction_Detail_ACH>></returns>
		public virtual async Task<IList<Model.Iotp_Transaction_Detail_ACH>> By_Account_Type_Id(
		int? account_Type_Id = null
		)
		{
			var __data = new List<Model.Iotp_Transaction_Detail_ACH>();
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
			__cmd.CommandText = "[dbo].[Iotp_Transaction_Detail_ACH__By_Account_Type_Id]";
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
		/// <param name="iotp_Transaction_Id"></param>
		/// <returns>Task<IList<Model.Iotp_Transaction_Detail_ACH>></returns>
		public virtual async Task<IList<Model.Iotp_Transaction_Detail_ACH>> By_Iotp_Transaction_Id(
		int? iotp_Transaction_Id = null
		)
		{
			var __data = new List<Model.Iotp_Transaction_Detail_ACH>();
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
			__cmd.CommandText = "[dbo].[Iotp_Transaction_Detail_ACH__By_Iotp_Transaction_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotp_Transaction_Id",iotp_Transaction_Id);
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
		/// <param name="participant_Id"></param>
		/// <returns>Task<IList<Model.Iotp_Transaction_Detail_ACH>></returns>
		public virtual async Task<IList<Model.Iotp_Transaction_Detail_ACH>> By_Participant_Id(
		string? participant_Id = null
		)
		{
			var __data = new List<Model.Iotp_Transaction_Detail_ACH>();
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
			__cmd.CommandText = "[dbo].[Iotp_Transaction_Detail_ACH__By_Participant_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Participant_Id",participant_Id);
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
		/// <param name="routing"></param>
		/// <returns>Task<IList<Model.Iotp_Transaction_Detail_ACH>></returns>
		public virtual async Task<IList<Model.Iotp_Transaction_Detail_ACH>> By_Routing(
		string? routing = null
		)
		{
			var __data = new List<Model.Iotp_Transaction_Detail_ACH>();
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
			__cmd.CommandText = "[dbo].[Iotp_Transaction_Detail_ACH__By_Routing]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Routing",routing);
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
		/// <param name="token"></param>
		/// <returns>Task<IList<Model.Iotp_Transaction_Detail_ACH>></returns>
		public virtual async Task<IList<Model.Iotp_Transaction_Detail_ACH>> By_Token(
		string? token = null
		)
		{
			var __data = new List<Model.Iotp_Transaction_Detail_ACH>();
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
			__cmd.CommandText = "[dbo].[Iotp_Transaction_Detail_ACH__By_Token]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Token",token);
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
		/// <param name="__data"></param>
		/// <param name="int? id = null"></param>
		/// <returns>Task<Model.Iotp_Transaction_Detail_ACH></returns>
		public virtual async Task<Model.Iotp_Transaction_Detail_ACH> Save(
		Model.Iotp_Transaction_Detail_ACH __data,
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
			__cmd.CommandText = "[dbo].[Iotp_Transaction_Detail_ACH__Save]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Id",id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotp_Transaction_Id",__data.Iotp_Transaction_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@ACH_Class",__data.Ach_Class);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@ACH_Header",__data.Ach_Header);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Participant_Id",__data.Participant_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Name",__data.Name);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Routing",__data.Routing);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Account",__data.Account);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_Id_Stamp",__data.User_Id_Stamp);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Settlement_Date",__data.Settlement_Date);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Account_Type_Id",__data.Account_Type_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Token",__data.Token);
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
		protected Model.Iotp_Transaction_Detail_ACH Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Iotp_Transaction_Detail_ACH __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				Iotp_Transaction_Id = __reader["Iotp_Transaction_Id"] != DBNull.Value ? (int?)__reader["Iotp_Transaction_Id"] : null,
				Ach_Class = __reader["ACH_Class"] != DBNull.Value ? (string?)__reader["ACH_Class"] : null,
				Ach_Header = __reader["ACH_Header"] != DBNull.Value ? (string?)__reader["ACH_Header"] : null,
				Participant_Id = __reader["Participant_Id"] != DBNull.Value ? (string?)__reader["Participant_Id"] : null,
				Name = __reader["Name"] != DBNull.Value ? (string?)__reader["Name"] : null,
				Routing = __reader["Routing"] != DBNull.Value ? (string?)__reader["Routing"] : null,
				Account = __reader["Account"] != DBNull.Value ? (string?)__reader["Account"] : null,
				Time_Stamp = __reader["Time_Stamp"] != DBNull.Value ? (DateTime?)__reader["Time_Stamp"] : null,
				User_Id_Stamp = __reader["User_Id_Stamp"] != DBNull.Value ? (int?)__reader["User_Id_Stamp"] : null,
				Settlement_Date = __reader["Settlement_Date"] != DBNull.Value ? (DateTime?)__reader["Settlement_Date"] : null,
				Account_Type_Id = __reader["Account_Type_Id"] != DBNull.Value ? (int?)__reader["Account_Type_Id"] : null,
				Token = __reader["Token"] != DBNull.Value ? (string?)__reader["Token"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
