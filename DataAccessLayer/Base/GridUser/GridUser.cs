using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class GridUser : IGridUser
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public GridUser(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="user_Id"></param>
		/// <param name="pageNumber"></param>
		/// <param name="pageSize"></param>
		/// <param name="sortColumn"></param>
		/// <param name="sortDirection"></param>
		/// <param name="filterFirst"></param>
		/// <param name="filterLast"></param>
		/// <param name="filterEmail"></param>
		/// <param name="filterRole"></param>
		/// <param name="filterStatus"></param>
		/// <param name="filterMerchant"></param>
		/// <param name="userId"></param>
		/// <returns>Task<IList<Model.GridUser>></returns>
		public virtual async Task<IList<Model.GridUser>> Search(
		int? user_Id = null,
		int? pageNumber = null,
		int? pageSize = null,
		string? sortColumn = null,
		string? sortDirection = null,
		string? filterFirst = null,
		string? filterLast = null,
		string? filterEmail = null,
		int? filterRole = null,
		int? filterStatus = null,
		int? filterMerchant = null,
		int? userId = null
		)
		{
			var __data = new List<Model.GridUser>();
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
			__cmd.CommandText = "[dbo].[GridUser__Search]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_Id",user_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@PageNumber",pageNumber);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@PageSize",pageSize);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@SortColumn",sortColumn);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@SortDirection",sortDirection);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@FilterFirst",filterFirst);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@FilterLast",filterLast);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@FilterEmail",filterEmail);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@FilterRole",filterRole);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@FilterStatus",filterStatus);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@FilterMerchant",filterMerchant);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@UserId",userId);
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
		protected Model.GridUser Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.GridUser __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				First = __reader["First"] != DBNull.Value ? (string?)__reader["First"] : null,
				Last = __reader["Last"] != DBNull.Value ? (string?)__reader["Last"] : null,
				Email = __reader["Email"] != DBNull.Value ? (string?)__reader["Email"] : null,
				Status = __reader["Status"] != DBNull.Value ? (string?)__reader["Status"] : null,
				Role = __reader["Role"] != DBNull.Value ? (string?)__reader["Role"] : null,
				Last_Login = __reader["Last_Login"] != DBNull.Value ? (DateTime?)__reader["Last_Login"] : null,
				Totalrecords = __reader["TotalRecords"] != DBNull.Value ? (int?)__reader["TotalRecords"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
