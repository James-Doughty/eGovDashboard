using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class ePay : IePay
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public ePay(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="returnPage"></param>
		/// <param name="page"></param>
		/// <param name="profileId"></param>
		/// <returns>Task<Model.ePay></returns>
		public virtual async Task<Model.ePay> Generate(
		string? returnPage = null,
		string? page = null,
		string? profileId = null
		)
		{
			Model.ePay __data = new();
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
			__cmd.CommandText = "[dbo].[ePay__Generate]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@ReturnPage",returnPage);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Page",page);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@ProfileId",profileId);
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
		protected Model.ePay Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.ePay __data = new()
			{
				Epay_Document = __reader["ePay_Document"] != DBNull.Value ? (string?)__reader["ePay_Document"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
