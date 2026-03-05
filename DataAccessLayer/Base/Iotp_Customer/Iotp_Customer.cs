using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Iotp_Customer : IIotp_Customer
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Iotp_Customer(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="iotp_Trans_Id"></param>
		/// <returns>Task<Model.Iotp_Customer></returns>
		public virtual async Task<Model.Iotp_Customer> By_Iotp_Trans_Id(
		string? iotp_Trans_Id = null
		)
		{
			Model.Iotp_Customer __data = new();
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
			__cmd.CommandText = "[dbo].[Iotp_Customer__By_Iotp_Trans_Id]";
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
		/// <returns>Task<Model.Iotp_Customer></returns>
		public virtual async Task<Model.Iotp_Customer> By_Profile_Id_Account_Id(
		string? profile_Id = null,
		int? account_Id = null
		)
		{
			Model.Iotp_Customer __data = new();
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
			__cmd.CommandText = "[dbo].[Iotp_Customer__By_Profile_Id_Account_Id]";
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
		/// <returns>Task<Model.Iotp_Customer></returns>
		public virtual async Task<Model.Iotp_Customer> Save(
		Model.Iotp_Customer __data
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
			__cmd.CommandText = "[dbo].[Iotp_Customer__Save]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Id",__data.Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotp_Country_Id",__data.Iotp_Country_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Company",__data.Company);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Prefix",__data.Prefix);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@First_Name",__data.First_Name);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Middle_Name",__data.Middle_Name);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Last_Name",__data.Last_Name);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Suffix",__data.Suffix);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Address_1",__data.Address_1);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Address_2",__data.Address_2);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Address_3",__data.Address_3);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@City",__data.City);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@State",__data.State);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Zip",__data.Zip);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Email",__data.Email);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Phone",__data.Phone);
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
		protected Model.Iotp_Customer Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Iotp_Customer __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				Iotp_Country_Id = __reader["Iotp_Country_Id"] != DBNull.Value ? (int?)__reader["Iotp_Country_Id"] : null,
				Company = __reader["Company"] != DBNull.Value ? (string?)__reader["Company"] : null,
				Prefix = __reader["Prefix"] != DBNull.Value ? (string?)__reader["Prefix"] : null,
				First_Name = __reader["First_Name"] != DBNull.Value ? (string?)__reader["First_Name"] : null,
				Middle_Name = __reader["Middle_Name"] != DBNull.Value ? (string?)__reader["Middle_Name"] : null,
				Last_Name = __reader["Last_Name"] != DBNull.Value ? (string?)__reader["Last_Name"] : null,
				Suffix = __reader["Suffix"] != DBNull.Value ? (string?)__reader["Suffix"] : null,
				Address_1 = __reader["Address_1"] != DBNull.Value ? (string?)__reader["Address_1"] : null,
				Address_2 = __reader["Address_2"] != DBNull.Value ? (string?)__reader["Address_2"] : null,
				Address_3 = __reader["Address_3"] != DBNull.Value ? (string?)__reader["Address_3"] : null,
				City = __reader["City"] != DBNull.Value ? (string?)__reader["City"] : null,
				State = __reader["State"] != DBNull.Value ? (string?)__reader["State"] : null,
				Zip = __reader["Zip"] != DBNull.Value ? (string?)__reader["Zip"] : null,
				Email = __reader["Email"] != DBNull.Value ? (string?)__reader["Email"] : null,
				Phone = __reader["Phone"] != DBNull.Value ? (string?)__reader["Phone"] : null,
				Time_Stamp = __reader["Time_Stamp"] != DBNull.Value ? (DateTime?)__reader["Time_Stamp"] : null,
				User_Id_Stamp = __reader["User_Id_Stamp"] != DBNull.Value ? (int?)__reader["User_Id_Stamp"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
