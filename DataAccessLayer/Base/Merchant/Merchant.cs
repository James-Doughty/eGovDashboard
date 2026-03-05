using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Merchant : IMerchant
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Merchant(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="id"></param>
		/// <returns>Task<Model.Merchant></returns>
		public virtual async Task<Model.Merchant> By_Id(
		int? id = null
		)
		{
			Model.Merchant __data = new();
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
			__cmd.CommandText = "[dbo].[Merchant__By_Id]";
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
		/// <param name="iotp_Trans_Id"></param>
		/// <param name="include_Service_Fee"></param>
		/// <returns>Task<IList<Model.Merchant>></returns>
		public virtual async Task<IList<Model.Merchant>> By_Iotp_Trans_Id(
		string? iotp_Trans_Id = null,
		bool? include_Service_Fee = null
		)
		{
			var __data = new List<Model.Merchant>();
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
			__cmd.CommandText = "[dbo].[Merchant__By_Iotp_Trans_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotp_Trans_Id",iotp_Trans_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Include_Service_Fee",include_Service_Fee);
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
		/// <param name="mid"></param>
		/// <returns>Task<Model.Merchant></returns>
		public virtual async Task<Model.Merchant> By_MID(
		string? mid = null
		)
		{
			Model.Merchant __data = new();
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
			__cmd.CommandText = "[dbo].[Merchant__By_MID]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@MID",mid);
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
		/// <returns>Task<IList<Model.Merchant>></returns>
		public virtual async Task<IList<Model.Merchant>> By_Profile_Id(
		string? profile_Id = null
		)
		{
			var __data = new List<Model.Merchant>();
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
			__cmd.CommandText = "[dbo].[Merchant__By_Profile_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Profile_Id",profile_Id);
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
		/// <param name="user_Id"></param>
		/// <returns>Task<IList<Model.Merchant>></returns>
		public virtual async Task<IList<Model.Merchant>> By_User_Id(
		int? user_Id = null
		)
		{
			var __data = new List<Model.Merchant>();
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
			__cmd.CommandText = "[dbo].[Merchant__By_User_Id]";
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
			__cmd.CommandText = "[dbo].[Merchant__Delete]";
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
		/// <returns>Task<IList<Model.Merchant>></returns>
		public virtual async Task<IList<Model.Merchant>> List()
		{
			var __data = new List<Model.Merchant>();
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
			__cmd.CommandText = "[dbo].[Merchant__List]";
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
		/// <returns>Task<Model.Merchant></returns>
		public virtual async Task<Model.Merchant> Save(
		Model.Merchant __data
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
			__cmd.CommandText = "[dbo].[Merchant__Save]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Id",__data.Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_Id_Stamp",__data.User_Id_Stamp);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@MID",__data.Mid);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Merchant_Name",__data.Merchant_Name);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Short_Name",__data.Short_Name);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@State_Orginization",__data.State_Orginization);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Other_Number",__data.Other_Number);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Address",__data.Address);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Address2",__data.Address2);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@City",__data.City);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@State",__data.State);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Zip",__data.Zip);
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
		protected Model.Merchant Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Merchant __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				Time_Stamp = __reader["Time_Stamp"] != DBNull.Value ? (DateTime?)__reader["Time_Stamp"] : null,
				User_Id_Stamp = __reader["User_Id_Stamp"] != DBNull.Value ? (int?)__reader["User_Id_Stamp"] : null,
				Mid = __reader["MID"] != DBNull.Value ? (string?)__reader["MID"] : null,
				Merchant_Name = __reader["Merchant_Name"] != DBNull.Value ? (string?)__reader["Merchant_Name"] : null,
				Short_Name = __reader["Short_Name"] != DBNull.Value ? (string?)__reader["Short_Name"] : null,
				State_Orginization = __reader["State_Orginization"] != DBNull.Value ? (string?)__reader["State_Orginization"] : null,
				Other_Number = __reader["Other_Number"] != DBNull.Value ? (string?)__reader["Other_Number"] : null,
				Address = __reader["Address"] != DBNull.Value ? (string?)__reader["Address"] : null,
				Address2 = __reader["Address2"] != DBNull.Value ? (string?)__reader["Address2"] : null,
				City = __reader["City"] != DBNull.Value ? (string?)__reader["City"] : null,
				State = __reader["State"] != DBNull.Value ? (string?)__reader["State"] : null,
				Zip = __reader["Zip"] != DBNull.Value ? (string?)__reader["Zip"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
