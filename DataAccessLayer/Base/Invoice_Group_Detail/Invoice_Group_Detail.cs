using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Invoice_Group_Detail : IInvoice_Group_Detail
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Invoice_Group_Detail(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="invoice_Group_Id"></param>
		/// <returns>Task<Model.Invoice_Group_Detail></returns>
		public virtual async Task<Model.Invoice_Group_Detail> By_Group_Id(
		int? invoice_Group_Id = null
		)
		{
			Model.Invoice_Group_Detail __data = new();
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
			__cmd.CommandText = "[dbo].[Invoice_Group_Detail__By_Group_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Invoice_Group_Id",invoice_Group_Id);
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
		protected Model.Invoice_Group_Detail Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Invoice_Group_Detail __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				Group_Name = __reader["Group_Name"] != DBNull.Value ? (string?)__reader["Group_Name"] : null,
				Email_Address = __reader["eMail_Address"] != DBNull.Value ? (string?)__reader["eMail_Address"] : null,
				Terminals_Json = __reader["Terminals_Json"] != DBNull.Value ? (string?)__reader["Terminals_Json"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
