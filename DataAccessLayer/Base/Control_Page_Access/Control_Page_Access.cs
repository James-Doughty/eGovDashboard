using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Control_Page_Access : IControl_Page_Access
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Control_Page_Access(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="role_Id"></param>
		/// <returns>Task<IList<Model.Control_Page_Access>></returns>
		public virtual async Task<IList<Model.Control_Page_Access>> By_Role_Id(
		int? role_Id = null
		)
		{
			var __data = new List<Model.Control_Page_Access>();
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
			__cmd.CommandText = "[dbo].[Control_Page_Access__By_Role_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Role_Id",role_Id);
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
		protected Model.Control_Page_Access Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Control_Page_Access __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				Friendly_Name = __reader["Friendly_Name"] != DBNull.Value ? (string?)__reader["Friendly_Name"] : null,
				Controljson = __reader["ControlJson"] != DBNull.Value ? (string?)__reader["ControlJson"] : null,
				Reportjson = __reader["ReportJson"] != DBNull.Value ? (string?)__reader["ReportJson"] : null,
				Access = __reader["Access"] != DBNull.Value ? (bool?)__reader["Access"] : null,
				Parent_Id = __reader["Parent_Id"] != DBNull.Value ? (int?)__reader["Parent_Id"] : null,
				Navigatable = __reader["Navigatable"] != DBNull.Value ? (bool?)__reader["Navigatable"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
