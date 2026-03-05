using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Iotp_Transaction_Detail_Card : IIotp_Transaction_Detail_Card
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Iotp_Transaction_Detail_Card(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="iotp_Trans_Id"></param>
		/// <returns>Task<Model.Iotp_Transaction_Detail_Card></returns>
		public virtual async Task<Model.Iotp_Transaction_Detail_Card> By_Iotp_Trans_Id(
		string? iotp_Trans_Id = null
		)
		{
			Model.Iotp_Transaction_Detail_Card __data = new();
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
			__cmd.CommandText = "[dbo].[Iotp_Transaction_Detail_Card__By_Iotp_Trans_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotp_Trans_Id",iotp_Trans_Id);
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
		/// <param name="profile_Id"></param>
		/// <param name="account_Id"></param>
		/// <returns>Task<Model.Iotp_Transaction_Detail_Card></returns>
		public virtual async Task<Model.Iotp_Transaction_Detail_Card> By_Profile_Id_Account_Id(
		string? profile_Id = null,
		int? account_Id = null
		)
		{
			Model.Iotp_Transaction_Detail_Card __data = new();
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
			__cmd.CommandText = "[dbo].[Iotp_Transaction_Detail_Card__By_Profile_Id_Account_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Profile_Id",profile_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Account_Id",account_Id);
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
		/// <returns>Task<Model.Iotp_Transaction_Detail_Card></returns>
		public virtual async Task<Model.Iotp_Transaction_Detail_Card> Save(
		Model.Iotp_Transaction_Detail_Card __data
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
			__cmd.CommandText = "[dbo].[Iotp_Transaction_Detail_Card__Save]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotp_Transaction_Id",__data.Iotp_Transaction_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Number",__data.Number);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Expiration",__data.Expiration);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Card_Holder_Name",__data.Card_Holder_Name);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Processor_Reference",__data.Processor_Reference);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Authorization_Code",__data.Authorization_Code);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Account_Type_Id",__data.Account_Type_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Settlement_Date",__data.Settlement_Date);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_Id_Stamp",__data.User_Id_Stamp);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Token",__data.Token);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Id",__data.Id);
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
		protected Model.Iotp_Transaction_Detail_Card Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Iotp_Transaction_Detail_Card __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				Iotp_Transaction_Id = __reader["Iotp_Transaction_Id"] != DBNull.Value ? (int?)__reader["Iotp_Transaction_Id"] : null,
				Number = __reader["Number"] != DBNull.Value ? (string?)__reader["Number"] : null,
				Expiration = __reader["Expiration"] != DBNull.Value ? (DateTime?)__reader["Expiration"] : null,
				Card_Holder_Name = __reader["Card_Holder_Name"] != DBNull.Value ? (string?)__reader["Card_Holder_Name"] : null,
				Processor_Reference = __reader["Processor_Reference"] != DBNull.Value ? (string?)__reader["Processor_Reference"] : null,
				Authorization_Code = __reader["Authorization_Code"] != DBNull.Value ? (string?)__reader["Authorization_Code"] : null,
				Account_Type_Id = __reader["Account_Type_Id"] != DBNull.Value ? (int?)__reader["Account_Type_Id"] : null,
				Settlement_Date = __reader["Settlement_Date"] != DBNull.Value ? (DateTime?)__reader["Settlement_Date"] : null,
				Time_Stamp = __reader["Time_Stamp"] != DBNull.Value ? (DateTime?)__reader["Time_Stamp"] : null,
				User_Id_Stamp = __reader["User_Id_Stamp"] != DBNull.Value ? (int?)__reader["User_Id_Stamp"] : null,
				Token = __reader["Token"] != DBNull.Value ? (string?)__reader["Token"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
