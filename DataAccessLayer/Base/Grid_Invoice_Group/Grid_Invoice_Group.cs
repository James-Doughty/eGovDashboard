using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Grid_Invoice_Group : IGrid_Invoice_Group
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Grid_Invoice_Group(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="name"></param>
		/// <param name="invoice_Group_Id"></param>
		/// <returns>Task<IList<Model.Grid_Invoice_Group>></returns>
		public virtual async Task<IList<Model.Grid_Invoice_Group>> grid_Invoice_Group(
		string? name = null,
		int? invoice_Group_Id = null
		)
		{
			var __data = new List<Model.Grid_Invoice_Group>();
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
			__cmd.CommandText = "[dbo].[Grid_Invoice_Group]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Name",name);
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
		/// Read the data from the database and populate a model object.
		/// </summary>
		/// <param name="rdr">The SqlDataReader instance.</param>
		/// <returns>An instance of the model populated with data from the database.</returns>
		protected Model.Grid_Invoice_Group Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Grid_Invoice_Group __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				Group_Name = __reader["Group_Name"] != DBNull.Value ? (string?)__reader["Group_Name"] : null,
				Terminals_Json = __reader["Terminals_Json"] != DBNull.Value ? (string?)__reader["Terminals_Json"] : null,
				Email_Address = __reader["eMail_Address"] != DBNull.Value ? (string?)__reader["eMail_Address"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
