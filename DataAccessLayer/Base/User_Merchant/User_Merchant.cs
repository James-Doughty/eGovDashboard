using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class User_Merchant : IUser_Merchant
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public User_Merchant(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="user_ID"></param>
		/// <returns>Task<IList<Model.User_Merchant>></returns>
		public virtual async Task<IList<Model.User_Merchant>> By_User_ID(
		int? user_ID = null
		)
		{
			var __data = new List<Model.User_Merchant>();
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
			__cmd.CommandText = "[dbo].[User_Merchant__By_User_ID]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_ID",user_ID);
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
		/// <param name="merchant_Id"></param>
		/// <param name="user_ID"></param>
		/// <param name="user_Id_Stamp"></param>
		/// <returns>Task<bool></returns>
		public virtual async Task<bool> Delete(
		int? merchant_Id = null,
		int? user_ID = null,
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
			__cmd.CommandText = "[dbo].[User_Merchant__Delete]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Merchant_Id",merchant_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_ID",user_ID);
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
		/// <returns>Task<Model.User_Merchant></returns>
		public virtual async Task<Model.User_Merchant> Save(
		Model.User_Merchant __data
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
			__cmd.CommandText = "[dbo].[User_Merchant__Save]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Merchant_Id",__data.Merchant_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_ID",__data.User_Id);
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
		protected Model.User_Merchant Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.User_Merchant __data = new()
			{
				Merchant_Id = __reader["Merchant_Id"] != DBNull.Value ? (int?)__reader["Merchant_Id"] : null,
				User_Id = __reader["User_ID"] != DBNull.Value ? (int?)__reader["User_ID"] : null,
				Time_Stamp = __reader["Time_Stamp"] != DBNull.Value ? (DateTime?)__reader["Time_Stamp"] : null,
				User_Id_Stamp = __reader["User_Id_Stamp"] != DBNull.Value ? (int?)__reader["User_Id_Stamp"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
