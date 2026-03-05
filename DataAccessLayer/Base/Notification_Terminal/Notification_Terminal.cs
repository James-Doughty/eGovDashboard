using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Notification_Terminal : INotification_Terminal
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Notification_Terminal(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="notification_Id"></param>
		/// <returns>Task<IList<Model.Notification_Terminal>></returns>
		public virtual async Task<IList<Model.Notification_Terminal>> By_Notification_Id(
		int? notification_Id = null
		)
		{
			var __data = new List<Model.Notification_Terminal>();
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
			__cmd.CommandText = "[dbo].[Notification_Terminal__By_Notification_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Notification_Id",notification_Id);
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
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="notification_Id"></param>
		/// <param name="terminal_Id"></param>
		/// <param name="user_Id_Stamp"></param>
		/// <returns>Task<bool></returns>
		public virtual async Task<bool> Delete(
		int? notification_Id = null,
		int? terminal_Id = null,
		int? user_Id_Stamp = null
		)
		{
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
			__cmd.CommandText = "[dbo].[Notification_Terminal__Delete]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Notification_Id",notification_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Terminal_Id",terminal_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_Id_Stamp",user_Id_Stamp);
			// Open the connection
			await this.__connection.OpenAsync();
			// Execute the command
			var __reader = await __cmd.ExecuteNonQueryAsync();
			// Return the results
			return __reader > 0;
		}
		
		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="__data"></param>
		/// <returns>Task<Model.Notification_Terminal></returns>
		public virtual async Task<Model.Notification_Terminal> Save(
		Model.Notification_Terminal __data
		)
		{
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
			__cmd.CommandText = "[dbo].[Notification_Terminal__Save]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Notification_Id",__data.Notification_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Terminal_Id",__data.Terminal_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_Id_Stamp",__data.User_Id_Stamp);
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
		protected Model.Notification_Terminal Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Notification_Terminal __data = new()
			{
				Notification_Id = __reader["Notification_Id"] != DBNull.Value ? (int?)__reader["Notification_Id"] : null,
				Terminal_Id = __reader["Terminal_Id"] != DBNull.Value ? (int?)__reader["Terminal_Id"] : null,
				Time_Stamp = __reader["Time_Stamp"] != DBNull.Value ? (DateTime?)__reader["Time_Stamp"] : null,
				User_Id_Stamp = __reader["User_Id_Stamp"] != DBNull.Value ? (int?)__reader["User_Id_Stamp"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
