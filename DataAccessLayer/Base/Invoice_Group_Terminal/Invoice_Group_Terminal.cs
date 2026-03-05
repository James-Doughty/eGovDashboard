using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Invoice_Group_Terminal : IInvoice_Group_Terminal
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Invoice_Group_Terminal(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="invoice_Group_Id"></param>
		/// <returns>Task<IList<Model.Invoice_Group_Terminal>></returns>
		public virtual async Task<IList<Model.Invoice_Group_Terminal>> By_Invoice_Group_Id(
		int? invoice_Group_Id = null
		)
		{
			var __data = new List<Model.Invoice_Group_Terminal>();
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
			__cmd.CommandText = "[dbo].[Invoice_Group_Terminal__By_Invoice_Group_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Invoice_Group_Id",invoice_Group_Id);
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
		/// <param name="terminal_Id"></param>
		/// <param name="invoice_Group_Id"></param>
		/// <param name="user_Id_Stamp"></param>
		/// <returns>Task<bool></returns>
		public virtual async Task<bool> Delete(
		int? terminal_Id = null,
		int? invoice_Group_Id = null,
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
			__cmd.CommandText = "[dbo].[Invoice_Group_Terminal__Delete]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Terminal_Id",terminal_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Invoice_Group_Id",invoice_Group_Id);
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
		/// <returns>Task<Model.Invoice_Group_Terminal></returns>
		public virtual async Task<Model.Invoice_Group_Terminal> Save(
		Model.Invoice_Group_Terminal __data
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
			__cmd.CommandText = "[dbo].[Invoice_Group_Terminal__Save]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Terminal_Id",__data.Terminal_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Invoice_Group_Id",__data.Invoice_Group_Id);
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
		protected Model.Invoice_Group_Terminal Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Invoice_Group_Terminal __data = new()
			{
				Terminal_Id = __reader["Terminal_Id"] != DBNull.Value ? (int?)__reader["Terminal_Id"] : null,
				Invoice_Group_Id = __reader["Invoice_Group_Id"] != DBNull.Value ? (int?)__reader["Invoice_Group_Id"] : null,
				Time_Stamp = __reader["Time_Stamp"] != DBNull.Value ? (DateTime?)__reader["Time_Stamp"] : null,
				User_Id_Stamp = __reader["User_Id_Stamp"] != DBNull.Value ? (int?)__reader["User_Id_Stamp"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
