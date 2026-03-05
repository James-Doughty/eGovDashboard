using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class GridMerchantTerminal : IGridMerchantTerminal
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public GridMerchantTerminal(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="pageNumber"></param>
		/// <param name="pageSize"></param>
		/// <param name="sortColumn"></param>
		/// <param name="sortOrder"></param>
		/// <param name="mid"></param>
		/// <param name="merchant_Name"></param>
		/// <param name="shortName"></param>
		/// <param name="stateOrg"></param>
		/// <param name="merchant_Id"></param>
		/// <returns>Task<IList<Model.GridMerchantTerminal>></returns>
		public virtual async Task<IList<Model.GridMerchantTerminal>> Search(
		int? pageNumber = null,
		int? pageSize = null,
		string? sortColumn = null,
		string? sortOrder = null,
		string? mid = null,
		string? merchant_Name = null,
		string? shortName = null,
		string? stateOrg = null,
		int? merchant_Id = null
		)
		{
			var __data = new List<Model.GridMerchantTerminal>();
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
			__cmd.CommandText = "[dbo].[GridMerchantTerminal__Search]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@PageNumber",pageNumber);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@PageSize",pageSize);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@SortColumn",sortColumn);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@SortOrder",sortOrder);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@MID",mid);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Merchant_Name",merchant_Name);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@ShortName",shortName);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@StateOrg",stateOrg);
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
		protected Model.GridMerchantTerminal Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.GridMerchantTerminal __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				Mid = __reader["MID"] != DBNull.Value ? (string?)__reader["MID"] : null,
				Merchant_Name = __reader["Merchant_Name"] != DBNull.Value ? (string?)__reader["Merchant_Name"] : null,
				Short_Name = __reader["Short_Name"] != DBNull.Value ? (string?)__reader["Short_Name"] : null,
				State_Orginization = __reader["State_Orginization"] != DBNull.Value ? (string?)__reader["State_Orginization"] : null,
				Rownum = __reader["RowNum"] != DBNull.Value ? (long?)__reader["RowNum"] : null,
				Totalcount = __reader["TotalCount"] != DBNull.Value ? (int?)__reader["TotalCount"] : null,
				Terminals_Json = __reader["Terminals_JSON"] != DBNull.Value ? (string?)__reader["Terminals_JSON"] : null,
				Other_Number = __reader["Other_Number"] != DBNull.Value ? (string?)__reader["Other_Number"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
