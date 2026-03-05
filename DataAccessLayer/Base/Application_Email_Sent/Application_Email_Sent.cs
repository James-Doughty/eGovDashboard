using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Application_Email_Sent : IApplication_Email_Sent
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Application_Email_Sent(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="__data"></param>
		/// <returns>Task<Model.Application_Email_Sent></returns>
		public virtual async Task<Model.Application_Email_Sent> Save(
		Model.Application_Email_Sent __data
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
			__cmd.CommandText = "[dbo].[Application_Email_Sent__Save]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Id",__data.Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@From",__data.From);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@To",__data.To);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Subject",__data.Subject);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Message",__data.Message);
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
		protected Model.Application_Email_Sent Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Application_Email_Sent __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				From = __reader["From"] != DBNull.Value ? (string?)__reader["From"] : null,
				To = __reader["To"] != DBNull.Value ? (string?)__reader["To"] : null,
				Subject = __reader["Subject"] != DBNull.Value ? (string?)__reader["Subject"] : null,
				Message = __reader["Message"] != DBNull.Value ? (string?)__reader["Message"] : null,
				Time_Stamp = __reader["Time_Stamp"] != DBNull.Value ? (DateTime?)__reader["Time_Stamp"] : null,
				User_Id_Stamp = __reader["User_Id_Stamp"] != DBNull.Value ? (int?)__reader["User_Id_Stamp"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
