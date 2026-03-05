using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Grid_Devices : IGrid_Devices
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Grid_Devices(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="hsn"></param>
		/// <param name="referenceName"></param>
		/// <param name="accountTypeId"></param>
		/// <param name="user_Id"></param>
		/// <returns>Task<IList<Model.Grid_Devices>></returns>
		public virtual async Task<IList<Model.Grid_Devices>> grid_Devices(
		string? hsn = null,
		string? referenceName = null,
		int? accountTypeId = null,
		int? user_Id = null
		)
		{
			var __data = new List<Model.Grid_Devices>();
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
			__cmd.CommandText = "[dbo].[Grid_Devices]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@HSN",hsn);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@ReferenceName",referenceName);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@AccountTypeId",accountTypeId);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_Id",user_Id);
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
		protected Model.Grid_Devices Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Grid_Devices __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				Name = __reader["Name"] != DBNull.Value ? (string?)__reader["Name"] : null,
				Hsn = __reader["HSN"] != DBNull.Value ? (string?)__reader["HSN"] : null,
				Reference_Name = __reader["Reference Name"] != DBNull.Value ? (string?)__reader["Reference Name"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
