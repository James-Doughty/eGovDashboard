using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Grid_Notications : IGrid_Notications
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Grid_Notications(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="user_Id"></param>
		/// <returns>Task<IList<Model.Grid_Notications>></returns>
		public virtual async Task<IList<Model.Grid_Notications>> grid_Notications(
		int? user_Id = null
		)
		{
			var __data = new List<Model.Grid_Notications>();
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
			__cmd.CommandText = "[dbo].[Grid_Notications]";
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
		protected Model.Grid_Notications Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Grid_Notications __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				Notification_Type_Id = __reader["Notification_Type_Id"] != DBNull.Value ? (int?)__reader["Notification_Type_Id"] : null,
				Configuration = __reader["Configuration"] != DBNull.Value ? (string?)__reader["Configuration"] : null,
				Time_Stamp = __reader["Time_Stamp"] != DBNull.Value ? (DateTime?)__reader["Time_Stamp"] : null,
				User_Id_Stamp = __reader["User_Id_Stamp"] != DBNull.Value ? (int?)__reader["User_Id_Stamp"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
