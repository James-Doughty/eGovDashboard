using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class GridTerminal : IGridTerminal
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public GridTerminal(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="sortColumn"></param>
		/// <param name="sortOrder"></param>
		/// <param name="tid"></param>
		/// <param name="terminal_Name"></param>
		/// <param name="accounting_Template"></param>
		/// <param name="merchant_Id"></param>
		/// <returns>Task<IList<Model.GridTerminal>></returns>
		public virtual async Task<IList<Model.GridTerminal>> Search(
		string? sortColumn = null,
		string? sortOrder = null,
		string? tid = null,
		string? terminal_Name = null,
		string? accounting_Template = null,
		int? merchant_Id = null
		)
		{
			var __data = new List<Model.GridTerminal>();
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
			__cmd.CommandText = "[dbo].[GridTerminal__Search]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@SortColumn",sortColumn);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@SortOrder",sortOrder);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@TID",tid);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Terminal_Name",terminal_Name);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Accounting_Template",accounting_Template);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Merchant_Id",merchant_Id);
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
		protected Model.GridTerminal Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.GridTerminal __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				Merchant_Id = __reader["Merchant_Id"] != DBNull.Value ? (int?)__reader["Merchant_Id"] : null,
				Tid = __reader["TID"] != DBNull.Value ? (string?)__reader["TID"] : null,
				Account_Type_Id = __reader["Account_Type_Id"] != DBNull.Value ? (int?)__reader["Account_Type_Id"] : null,
				Terminal_Name = __reader["Terminal_Name"] != DBNull.Value ? (string?)__reader["Terminal_Name"] : null,
				Deposit_Type = __reader["Deposit_Type"] != DBNull.Value ? (bool?)__reader["Deposit_Type"] : null,
				Lock_Cc = __reader["Lock_CC"] != DBNull.Value ? (bool?)__reader["Lock_CC"] : null,
				Lock_Ach = __reader["Lock_Ach"] != DBNull.Value ? (bool?)__reader["Lock_Ach"] : null,
				Fund = __reader["Fund"] != DBNull.Value ? (string?)__reader["Fund"] : null,
				Org = __reader["Org"] != DBNull.Value ? (string?)__reader["Org"] : null,
				Activity = __reader["Activity"] != DBNull.Value ? (string?)__reader["Activity"] : null,
				Source = __reader["Source"] != DBNull.Value ? (string?)__reader["Source"] : null,
				Project = __reader["Project"] != DBNull.Value ? (string?)__reader["Project"] : null,
				Grant_Id = __reader["Grant_Id"] != DBNull.Value ? (string?)__reader["Grant_Id"] : null,
				Serial = __reader["Serial"] != DBNull.Value ? (string?)__reader["Serial"] : null,
				Accounting_Template = __reader["Accounting_Template"] != DBNull.Value ? (string?)__reader["Accounting_Template"] : null,
				Time_Stamp = __reader["Time_Stamp"] != DBNull.Value ? (DateTime?)__reader["Time_Stamp"] : null,
				User_Id_Stamp = __reader["User_Id_Stamp"] != DBNull.Value ? (int?)__reader["User_Id_Stamp"] : null,
				Service_Fee = __reader["Service_Fee"] != DBNull.Value ? (bool?)__reader["Service_Fee"] : null,
				Name = __reader["Name"] != DBNull.Value ? (string?)__reader["Name"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
