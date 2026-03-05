using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Notification_Type : INotification_Type
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Notification_Type(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <returns>Task<IList<Model.Notification_Type>></returns>
		public virtual async Task<IList<Model.Notification_Type>> List()
		{
			var __data = new List<Model.Notification_Type>();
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
			__cmd.CommandText = "[dbo].[Notification_Type__List]";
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
		protected Model.Notification_Type Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Notification_Type __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				Type = __reader["Type"] != DBNull.Value ? (string?)__reader["Type"] : null,
				Configuration = __reader["Configuration"] != DBNull.Value ? (string?)__reader["Configuration"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
