using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Iotp_Profile : IIotp_Profile
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Iotp_Profile(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="id"></param>
		/// <returns>Task<Model.Iotp_Profile></returns>
		public virtual async Task<Model.Iotp_Profile> By_Id(
		int? id = null
		)
		{
			Model.Iotp_Profile __data = new();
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
			__cmd.CommandText = "[dbo].[Iotp_Profile__By_Id]";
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
		/// <param name="profileId"></param>
		/// <param name="account_Id"></param>
		/// <returns>Task<Model.Iotp_Profile></returns>
		public virtual async Task<Model.Iotp_Profile> By_ProfileId_Account_Id(
		string? profileId = null,
		int? account_Id = null
		)
		{
			Model.Iotp_Profile __data = new();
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
			__cmd.CommandText = "[dbo].[Iotp_Profile__By_ProfileId_Account_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@ProfileId",profileId);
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
		/// <param name="profileId"></param>
		/// <param name="account_Id"></param>
		/// <param name="user_Id_Stamp"></param>
		/// <returns>Task<bool></returns>
		public virtual async Task<bool> Delete_By_Profile_Id_Account_Id(
		string? profileId = null,
		int? account_Id = null,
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
			__cmd.CommandText = "[dbo].[Iotp_Profile__Delete_By_Profile_Id_Account_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@ProfileId",profileId);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Account_Id",account_Id);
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
		/// Read the data from the database and populate a model object.
		/// </summary>
		/// <param name="rdr">The SqlDataReader instance.</param>
		/// <returns>An instance of the model populated with data from the database.</returns>
		protected Model.Iotp_Profile Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Iotp_Profile __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				Iotp_Customer_Id = __reader["Iotp_Customer_Id"] != DBNull.Value ? (int?)__reader["Iotp_Customer_Id"] : null,
				Profileid = __reader["ProfileId"] != DBNull.Value ? (string?)__reader["ProfileId"] : null,
				Account_Id = __reader["Account_Id"] != DBNull.Value ? (int?)__reader["Account_Id"] : null,
				Default_Account = __reader["Default_Account"] != DBNull.Value ? (bool?)__reader["Default_Account"] : null,
				Time_Stamp = __reader["Time_Stamp"] != DBNull.Value ? (DateTime?)__reader["Time_Stamp"] : null,
				User_Id_Stamp = __reader["User_Id_Stamp"] != DBNull.Value ? (int?)__reader["User_Id_Stamp"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
