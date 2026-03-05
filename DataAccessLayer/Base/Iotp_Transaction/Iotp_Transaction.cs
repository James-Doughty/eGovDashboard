using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Iotp_Transaction : IIotp_Transaction
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Iotp_Transaction(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="iotptrans_Id"></param>
		/// <returns>Task<IList<Model.Iotp_Transaction>></returns>
		public virtual async Task<IList<Model.Iotp_Transaction>> By_Iotptrans_Id(
		string? iotptrans_Id = null
		)
		{
			var __data = new List<Model.Iotp_Transaction>();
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
			__cmd.CommandText = "[dbo].[Iotp_Transaction__By_Iotptrans_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotptrans_Id",iotptrans_Id);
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
		/// <returns>Task<Model.Iotp_Transaction></returns>
		public virtual async Task<Model.Iotp_Transaction> Save(
		Model.Iotp_Transaction __data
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
			__cmd.CommandText = "[dbo].[Iotp_Transaction__Save]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Id",__data.Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotp_Transaction_Status_Id",__data.Iotp_Transaction_Status_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotp_Brand_Id",__data.Iotp_Brand_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotptrans_Id",__data.Iotptrans_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotp_Transaction_Type_Id",__data.Iotp_Transaction_Type_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotp_Customer_Id",__data.Iotp_Customer_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Amount",__data.Amount);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Currency",__data.Currency);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Capture_Date",__data.Capture_Date);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Settle_Date",__data.Settle_Date);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Refund_Date",__data.Refund_Date);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Void_Date",__data.Void_Date);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotp_Result_Id",__data.Iotp_Result_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_Id_Stamp",__data.User_Id_Stamp);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotp_Transaction_Id",__data.Iotp_Transaction_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@UPDATE_USERID",__data.Update_Userid);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Payment_Type_Id",__data.Payment_Type_Id);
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
		protected Model.Iotp_Transaction Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Iotp_Transaction __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				Iotp_Transaction_Status_Id = __reader["Iotp_Transaction_Status_Id"] != DBNull.Value ? (int?)__reader["Iotp_Transaction_Status_Id"] : null,
				Iotp_Brand_Id = __reader["Iotp_Brand_Id"] != DBNull.Value ? (int?)__reader["Iotp_Brand_Id"] : null,
				Iotptrans_Id = __reader["Iotptrans_Id"] != DBNull.Value ? (string?)__reader["Iotptrans_Id"] : null,
				Iotp_Transaction_Type_Id = __reader["Iotp_Transaction_Type_Id"] != DBNull.Value ? (int?)__reader["Iotp_Transaction_Type_Id"] : null,
				Iotp_Customer_Id = __reader["Iotp_Customer_Id"] != DBNull.Value ? (int?)__reader["Iotp_Customer_Id"] : null,
				Amount = __reader["Amount"] != DBNull.Value ? (decimal?)__reader["Amount"] : null,
				Currency = __reader["Currency"] != DBNull.Value ? (string?)__reader["Currency"] : null,
				Capture_Date = __reader["Capture_Date"] != DBNull.Value ? (DateTime?)__reader["Capture_Date"] : null,
				Settle_Date = __reader["Settle_Date"] != DBNull.Value ? (DateTime?)__reader["Settle_Date"] : null,
				Refund_Date = __reader["Refund_Date"] != DBNull.Value ? (DateTime?)__reader["Refund_Date"] : null,
				Void_Date = __reader["Void_Date"] != DBNull.Value ? (DateTime?)__reader["Void_Date"] : null,
				Iotp_Result_Id = __reader["Iotp_Result_Id"] != DBNull.Value ? (int?)__reader["Iotp_Result_Id"] : null,
				Time_Stamp = __reader["Time_Stamp"] != DBNull.Value ? (DateTime?)__reader["Time_Stamp"] : null,
				User_Id_Stamp = __reader["User_Id_Stamp"] != DBNull.Value ? (int?)__reader["User_Id_Stamp"] : null,
				Iotp_Transaction_Id = __reader["Iotp_Transaction_Id"] != DBNull.Value ? (int?)__reader["Iotp_Transaction_Id"] : null,
				Update_Userid = __reader["UPDATE_USERID"] != DBNull.Value ? (string?)__reader["UPDATE_USERID"] : null,
				Payment_Type_Id = __reader["Payment_Type_Id"] != DBNull.Value ? (int?)__reader["Payment_Type_Id"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
