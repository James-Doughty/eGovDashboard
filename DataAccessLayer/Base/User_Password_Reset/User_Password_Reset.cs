using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class User_Password_Reset : IUser_Password_Reset
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public User_Password_Reset(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="user_ID"></param>
		/// <returns>Task<Model.User_Password_Reset></returns>
		public virtual async Task<Model.User_Password_Reset> By_User_ID_Active(
		int? user_ID = null
		)
		{
			Model.User_Password_Reset __data = new();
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
			__cmd.CommandText = "[dbo].[User_Password_Reset__By_User_ID_Active]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_ID",user_ID);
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
		/// <param name="__data"></param>
		/// <returns>Task<Model.User_Password_Reset></returns>
		public virtual async Task<Model.User_Password_Reset> Save(
		Model.User_Password_Reset __data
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
			__cmd.CommandText = "[dbo].[User_Password_Reset__Save]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Id",__data.Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_ID",__data.User_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Date_Added",__data.Date_Added);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Reset_UID",__data.Reset_Uid);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Active",__data.Active);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Date_Changed",__data.Date_Changed);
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
		protected Model.User_Password_Reset Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.User_Password_Reset __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				User_Id = __reader["User_ID"] != DBNull.Value ? (int?)__reader["User_ID"] : null,
				Date_Added = __reader["Date_Added"] != DBNull.Value ? (DateTime?)__reader["Date_Added"] : null,
				Reset_Uid = __reader["Reset_UID"] != DBNull.Value ? (string?)__reader["Reset_UID"] : null,
				Active = __reader["Active"] != DBNull.Value ? (bool?)__reader["Active"] : null,
				Date_Changed = __reader["Date_Changed"] != DBNull.Value ? (DateTime?)__reader["Date_Changed"] : null,
				Date_Expired = __reader["Date_Expired"] != DBNull.Value ? (DateTime?)__reader["Date_Expired"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
