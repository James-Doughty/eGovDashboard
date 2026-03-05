using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Dashboard : IDashboard
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Dashboard(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="user_id"></param>
		/// <returns>Task<Model.Dashboard></returns>
		public virtual async Task<Model.Dashboard> User(
		int? user_id = null
		)
		{
			Model.Dashboard __data = new();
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
			__cmd.CommandText = "[dbo].[Dashboard__User]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@user_id",user_id);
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
		protected Model.Dashboard Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Dashboard __data = new()
			{
				Fiscal_Year = __reader["Fiscal_Year"] != DBNull.Value ? (decimal?)__reader["Fiscal_Year"] : null,
				Month = __reader["Month"] != DBNull.Value ? (decimal?)__reader["Month"] : null,
				Todayjson = __reader["TodayJson"] != DBNull.Value ? (string?)__reader["TodayJson"] : null,
				Today_Refunds = __reader["Today_Refunds"] != DBNull.Value ? (decimal?)__reader["Today_Refunds"] : null,
				Today_Voids = __reader["Today_Voids"] != DBNull.Value ? (decimal?)__reader["Today_Voids"] : null,
				Previous_Day_Settlementjson = __reader["Previous_Day_SettlementJson"] != DBNull.Value ? (string?)__reader["Previous_Day_SettlementJson"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
