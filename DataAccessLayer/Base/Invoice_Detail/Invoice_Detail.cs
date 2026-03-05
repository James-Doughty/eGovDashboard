using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Invoice_Detail : IInvoice_Detail
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Invoice_Detail(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="invoice_Id"></param>
		/// <returns>Task<IList<Model.Invoice_Detail>></returns>
		public virtual async Task<IList<Model.Invoice_Detail>> Additional_Charges_By_Invoice_Id(
		int? invoice_Id = null
		)
		{
			var __data = new List<Model.Invoice_Detail>();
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
			__cmd.CommandText = "[dbo].[Invoice_Detail__Additional_Charges_By_Invoice_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Invoice_Id",invoice_Id);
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
		/// <param name="invoice_Id"></param>
		/// <returns>Task<IList<Model.Invoice_Detail>></returns>
		public virtual async Task<IList<Model.Invoice_Detail>> By_Invoice_Id(
		int? invoice_Id = null
		)
		{
			var __data = new List<Model.Invoice_Detail>();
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
			__cmd.CommandText = "[dbo].[Invoice_Detail__By_Invoice_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Invoice_Id",invoice_Id);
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
			__cmd.CommandText = "[dbo].[Invoice_Detail__Delete]";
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
		/// <returns>Task<Model.Invoice_Detail></returns>
		public virtual async Task<Model.Invoice_Detail> Save(
		Model.Invoice_Detail __data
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
			__cmd.CommandText = "[dbo].[Invoice_Detail__Save]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Id",__data.Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Invoice_Id",__data.Invoice_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Invoice_Activity_Type_Id",__data.Invoice_Activity_Type_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Transactions_Processed",__data.Transactions_Processed);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Total_Revenue",__data.Total_Revenue);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Cost_Per_Transaction",__data.Cost_Per_Transaction);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Discount_Fee",__data.Discount_Fee);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Amount_Due",__data.Amount_Due);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Convience_Fee_Collected",__data.Convience_Fee_Collected);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Amount_Owed",__data.Amount_Owed);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Description",__data.Description);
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
		protected Model.Invoice_Detail Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Invoice_Detail __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				Invoice_Id = __reader["Invoice_Id"] != DBNull.Value ? (int?)__reader["Invoice_Id"] : null,
				Invoice_Activity_Type_Id = __reader["Invoice_Activity_Type_Id"] != DBNull.Value ? (int?)__reader["Invoice_Activity_Type_Id"] : null,
				Transactions_Processed = __reader["Transactions_Processed"] != DBNull.Value ? (int?)__reader["Transactions_Processed"] : null,
				Total_Revenue = __reader["Total_Revenue"] != DBNull.Value ? (decimal?)__reader["Total_Revenue"] : null,
				Cost_Per_Transaction = __reader["Cost_Per_Transaction"] != DBNull.Value ? (decimal?)__reader["Cost_Per_Transaction"] : null,
				Discount_Fee = __reader["Discount_Fee"] != DBNull.Value ? (decimal?)__reader["Discount_Fee"] : null,
				Amount_Due = __reader["Amount_Due"] != DBNull.Value ? (decimal?)__reader["Amount_Due"] : null,
				Convience_Fee_Collected = __reader["Convience_Fee_Collected"] != DBNull.Value ? (decimal?)__reader["Convience_Fee_Collected"] : null,
				Amount_Owed = __reader["Amount_Owed"] != DBNull.Value ? (decimal?)__reader["Amount_Owed"] : null,
				Description = __reader["Description"] != DBNull.Value ? (string?)__reader["Description"] : null,
				Time_Stamp = __reader["Time_Stamp"] != DBNull.Value ? (DateTime?)__reader["Time_Stamp"] : null,
				User_Id_Stamp = __reader["User_Id_Stamp"] != DBNull.Value ? (int?)__reader["User_Id_Stamp"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
