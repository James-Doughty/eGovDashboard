using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class GridTransaction : IGridTransaction
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public GridTransaction(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="sort"></param>
		/// <param name="page"></param>
		/// <param name="pagesize"></param>
		/// <param name="capture_date_start"></param>
		/// <param name="capture_date_end"></param>
		/// <param name="user_id"></param>
		/// <param name="merchant_filter"></param>
		/// <param name="terminal_filter"></param>
		/// <param name="data_filter"></param>
		/// <param name="from_amount"></param>
		/// <param name="to_amount"></param>
		/// <param name="iotp_Transaction_Status_Id"></param>
		/// <param name="id"></param>
		/// <returns>Task<IList<Model.GridTransaction>></returns>
		public virtual async Task<IList<Model.GridTransaction>> Search(
		DateTime? capture_date_start,
		DateTime? capture_date_end,
		string? sort = null,
		int? page = null,
		int? pagesize = null,
		int? user_id = null,
		string? merchant_filter = null,
		string? terminal_filter = null,
		string? data_filter = null,
		decimal? from_amount = null,
		decimal? to_amount = null,
		string? iotp_Transaction_Status_Id = null,
		int? id = null
		)
		{
			var __data = new List<Model.GridTransaction>();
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
			__cmd.CommandText = "[dbo].[GridTransaction__Search]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@sort",sort);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@page",page);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@pagesize",pagesize);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@capture_date_start",capture_date_start);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@capture_date_end",capture_date_end);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@user_id",user_id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@merchant_filter",merchant_filter);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@terminal_filter",terminal_filter);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@data_filter",data_filter);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@from_amount",from_amount);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@to_amount",to_amount);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotp_Transaction_Status_Id",iotp_Transaction_Status_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Id",id);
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
		/// Read the data from the database and populate a model object.
		/// </summary>
		/// <param name="rdr">The SqlDataReader instance.</param>
		/// <returns>An instance of the model populated with data from the database.</returns>
		protected Model.GridTransaction Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.GridTransaction __data = new()
			{
				Rownum = __reader["RowNum"] != DBNull.Value ? (long?)__reader["RowNum"] : null,
				Totalcount = __reader["TotalCount"] != DBNull.Value ? (int?)__reader["TotalCount"] : null,
				Totalamount = __reader["TotalAmount"] != DBNull.Value ? (decimal?)__reader["TotalAmount"] : null,
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				Iotp_Transaction_Json = __reader["Iotp_Transaction_JSON"] != DBNull.Value ? (string?)__reader["Iotp_Transaction_JSON"] : null,
				Iotp_Transaction_Detail_Card_Json = __reader["Iotp_Transaction_Detail_Card_JSON"] != DBNull.Value ? (string?)__reader["Iotp_Transaction_Detail_Card_JSON"] : null,
				Iotp_Transaction_Detail_Ach_Json = __reader["Iotp_Transaction_Detail_Ach_JSON"] != DBNull.Value ? (string?)__reader["Iotp_Transaction_Detail_Ach_JSON"] : null,
				Iotp_Customer_Json = __reader["Iotp_Customer_JSON"] != DBNull.Value ? (string?)__reader["Iotp_Customer_JSON"] : null,
				Iotp_Trans_History_Json = __reader["Iotp_Trans_History_JSON"] != DBNull.Value ? (string?)__reader["Iotp_Trans_History_JSON"] : null,
				Iotp_Trans_Refund_Json = __reader["IOTP_Trans_Refund_JSON"] != DBNull.Value ? (string?)__reader["IOTP_Trans_Refund_JSON"] : null,
				Iotp_Trans_Void_Json = __reader["IOTP_Trans_Void_JSON"] != DBNull.Value ? (string?)__reader["IOTP_Trans_Void_JSON"] : null,
				Merchant_Terminal_Split_Json = __reader["Merchant_Terminal_Split_JSON"] != DBNull.Value ? (string?)__reader["Merchant_Terminal_Split_JSON"] : null,
				Oasis_Json = __reader["Oasis_JSON"] != DBNull.Value ? (string?)__reader["Oasis_JSON"] : null,
				Comments_Json = __reader["Comments_JSON"] != DBNull.Value ? (string?)__reader["Comments_JSON"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
