using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Notification_Terminals : INotification_Terminals
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Notification_Terminals(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="id"></param>
		/// <returns>Task<Model.Notification_Terminals></returns>
		public virtual async Task<Model.Notification_Terminals> By_Id(
		int? id = null
		)
		{
			Model.Notification_Terminals __data = new();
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
			__cmd.CommandText = "[dbo].[Notification_Terminals__By_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Id",id);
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
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="user_Id"></param>
		/// <returns>Task<IList<Model.Notification_Terminals>></returns>
		public virtual async Task<IList<Model.Notification_Terminals>> By_User_Id(
		int? user_Id = null
		)
		{
			var __data = new List<Model.Notification_Terminals>();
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
			__cmd.CommandText = "[dbo].[Notification_Terminals__By_User_Id]";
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
		protected Model.Notification_Terminals Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Notification_Terminals __data = new()
			{
				Notification_Id = __reader["Notification_Id"] != DBNull.Value ? (int?)__reader["Notification_Id"] : null,
				Configuration = __reader["Configuration"] != DBNull.Value ? (string?)__reader["Configuration"] : null,
				Notification_Type_Id = __reader["Notification_Type_Id"] != DBNull.Value ? (int?)__reader["Notification_Type_Id"] : null,
				Terminals_Json = __reader["Terminals_Json"] != DBNull.Value ? (string?)__reader["Terminals_Json"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
