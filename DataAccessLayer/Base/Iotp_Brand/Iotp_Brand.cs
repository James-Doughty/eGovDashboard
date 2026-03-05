using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Iotp_Brand : IIotp_Brand
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Iotp_Brand(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="brandId"></param>
		/// <returns>Task<IList<Model.Iotp_Brand>></returns>
		public virtual async Task<IList<Model.Iotp_Brand>> By_BrandId(
		string? brandId = null
		)
		{
			var __data = new List<Model.Iotp_Brand>();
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
			__cmd.CommandText = "[dbo].[Iotp_Brand__By_BrandId]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@BrandId",brandId);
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
		/// <returns>Task<Model.Iotp_Brand></returns>
		public virtual async Task<Model.Iotp_Brand> By_Id(
		int? id = null
		)
		{
			Model.Iotp_Brand __data = new();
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
			__cmd.CommandText = "[dbo].[Iotp_Brand__By_Id]";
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
			__cmd.CommandText = "[dbo].[Iotp_Brand__Delete]";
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
		/// <returns>Task<IList<Model.Iotp_Brand>></returns>
		public virtual async Task<IList<Model.Iotp_Brand>> List()
		{
			var __data = new List<Model.Iotp_Brand>();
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
			__cmd.CommandText = "[dbo].[Iotp_Brand__List]";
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
		/// <returns>Task<Model.Iotp_Brand></returns>
		public virtual async Task<Model.Iotp_Brand> Save(
		Model.Iotp_Brand __data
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
			__cmd.CommandText = "[dbo].[Iotp_Brand__Save]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Id",__data.Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Description",__data.Description);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_Id_Stamp",__data.User_Id_Stamp);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Deposit_Location",__data.Deposit_Location);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Ticket_Number",__data.Ticket_Number);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Discount_Fee",__data.Discount_Fee);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Is_Credit_Card",__data.Is_Credit_Card);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@BrandId",__data.Brandid);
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
		protected Model.Iotp_Brand Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Iotp_Brand __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				Description = __reader["Description"] != DBNull.Value ? (string?)__reader["Description"] : null,
				Time_Stamp = __reader["Time_Stamp"] != DBNull.Value ? (DateTime?)__reader["Time_Stamp"] : null,
				User_Id_Stamp = __reader["User_Id_Stamp"] != DBNull.Value ? (int?)__reader["User_Id_Stamp"] : null,
				Deposit_Location = __reader["Deposit_Location"] != DBNull.Value ? (string?)__reader["Deposit_Location"] : null,
				Ticket_Number = __reader["Ticket_Number"] != DBNull.Value ? (string?)__reader["Ticket_Number"] : null,
				Discount_Fee = __reader["Discount_Fee"] != DBNull.Value ? (double?)__reader["Discount_Fee"] : null,
				Is_Credit_Card = __reader["Is_Credit_Card"] != DBNull.Value ? (bool?)__reader["Is_Credit_Card"] : null,
				Brandid = __reader["BrandId"] != DBNull.Value ? (string?)__reader["BrandId"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
