using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Invoices : IInvoices
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Invoices(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="billing_Year"></param>
		/// <param name="billing_Month"></param>
		/// <returns>Task<IList<Model.Invoices>></returns>
		public virtual async Task<IList<Model.Invoices>> By_Year_Month(
		int? billing_Year = null,
		int? billing_Month = null
		)
		{
			var __data = new List<Model.Invoices>();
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
			__cmd.CommandText = "[dbo].[Invoices__By_Year_Month]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Billing_Year",billing_Year);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Billing_Month",billing_Month);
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
		protected Model.Invoices Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Invoices __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				Invoice_Number = __reader["Invoice_Number"] != DBNull.Value ? (string?)__reader["Invoice_Number"] : null,
				Name = __reader["Name"] != DBNull.Value ? (string?)__reader["Name"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
