using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class User_Login : IUser_Login
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public User_Login(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="__data"></param>
		/// <returns>Task<Model.User_Login></returns>
		public virtual async Task<Model.User_Login> Save(
		Model.User_Login __data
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
			__cmd.CommandText = "[dbo].[User_Login__Save]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Id",__data.Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_Name",__data.User_Name);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Password",__data.Password);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@LoginDate",__data.Logindate);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@IP",__data.Ip);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Correct",__data.Correct);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_Id",__data.User_Id);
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
		protected Model.User_Login Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.User_Login __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				User_Name = __reader["User_Name"] != DBNull.Value ? (string?)__reader["User_Name"] : null,
				Password = __reader["Password"] != DBNull.Value ? (string?)__reader["Password"] : null,
				Logindate = __reader["LoginDate"] != DBNull.Value ? (DateTime?)__reader["LoginDate"] : null,
				Ip = __reader["IP"] != DBNull.Value ? (string?)__reader["IP"] : null,
				Correct = __reader["Correct"] != DBNull.Value ? (bool?)__reader["Correct"] : null,
				User_Id = __reader["User_Id"] != DBNull.Value ? (int?)__reader["User_Id"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
