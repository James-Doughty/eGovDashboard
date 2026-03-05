using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Iotp_Transaction_Detail : IIotp_Transaction_Detail
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Iotp_Transaction_Detail(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="user_id"></param>
		/// <param name="iotp_Transaction_Id"></param>
		/// <returns>Task<Model.Iotp_Transaction_Detail></returns>
		public virtual async Task<Model.Iotp_Transaction_Detail> By_Id(
		int? user_id = null,
		int? iotp_Transaction_Id = null
		)
		{
			Model.Iotp_Transaction_Detail __data = new();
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
			__cmd.CommandText = "[dbo].[Iotp_Transaction_Detail__By_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@user_id",user_id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotp_Transaction_Id",iotp_Transaction_Id);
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
		/// <param name="user_id"></param>
		/// <param name="iotptrans_Id"></param>
		/// <returns>Task<Model.Iotp_Transaction_Detail></returns>
		public virtual async Task<Model.Iotp_Transaction_Detail> By_IotpTrans_Id(
		int? user_id = null,
		string? iotptrans_Id = null
		)
		{
			Model.Iotp_Transaction_Detail __data = new();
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
			__cmd.CommandText = "[dbo].[Iotp_Transaction_Detail__By_IotpTrans_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@user_id",user_id);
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
		protected Model.Iotp_Transaction_Detail Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Iotp_Transaction_Detail __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				Iotp_Transaction = __reader["Iotp_Transaction"] != DBNull.Value ? (string?)__reader["Iotp_Transaction"] : null,
				Iotp_Transaction_Detail_Card = __reader["Iotp_Transaction_Detail_Card"] != DBNull.Value ? (string?)__reader["Iotp_Transaction_Detail_Card"] : null,
				Iotp_Transaction_Detail_Ach = __reader["Iotp_Transaction_Detail_Ach"] != DBNull.Value ? (string?)__reader["Iotp_Transaction_Detail_Ach"] : null,
				Iotp_Customer = __reader["Iotp_Customer"] != DBNull.Value ? (string?)__reader["Iotp_Customer"] : null,
				Iotp_Trans_History = __reader["Iotp_Trans_History"] != DBNull.Value ? (string?)__reader["Iotp_Trans_History"] : null,
				Iotp_Trans_Refund = __reader["IOTP_Trans_Refund"] != DBNull.Value ? (string?)__reader["IOTP_Trans_Refund"] : null,
				Merchant_Terminal_Split = __reader["Merchant_Terminal_Split"] != DBNull.Value ? (string?)__reader["Merchant_Terminal_Split"] : null,
				Oasis = __reader["Oasis"] != DBNull.Value ? (string?)__reader["Oasis"] : null,
				Comments = __reader["Comments"] != DBNull.Value ? (string?)__reader["Comments"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
