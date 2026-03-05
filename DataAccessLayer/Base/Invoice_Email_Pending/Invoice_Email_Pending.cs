using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Invoice_Email_Pending : IInvoice_Email_Pending
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Invoice_Email_Pending(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <returns>Task<IList<Model.Invoice_Email_Pending>></returns>
		public virtual async Task<IList<Model.Invoice_Email_Pending>> Pending()
		{
			var __data = new List<Model.Invoice_Email_Pending>();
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
			__cmd.CommandText = "[dbo].[Invoice_Email_Pending__Pending]";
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
		/// <param name="__data"></param>
		/// <returns>Task<Model.Invoice_Email_Pending></returns>
		public virtual async Task<Model.Invoice_Email_Pending> Save(
		Model.Invoice_Email_Pending __data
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
			__cmd.CommandText = "[dbo].[Invoice_Email_Pending__Save]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Id",__data.Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Invoice_Id",__data.Invoice_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Subject",__data.Subject);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Message",__data.Message);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Date_Added",__data.Date_Added);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Sent",__data.Sent);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Date_Sent",__data.Date_Sent);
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
		protected Model.Invoice_Email_Pending Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Invoice_Email_Pending __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				Invoice_Id = __reader["Invoice_Id"] != DBNull.Value ? (int?)__reader["Invoice_Id"] : null,
				Subject = __reader["Subject"] != DBNull.Value ? (string?)__reader["Subject"] : null,
				Message = __reader["Message"] != DBNull.Value ? (string?)__reader["Message"] : null,
				Date_Added = __reader["Date_Added"] != DBNull.Value ? (DateTime?)__reader["Date_Added"] : null,
				Sent = __reader["Sent"] != DBNull.Value ? (bool?)__reader["Sent"] : null,
				Date_Sent = __reader["Date_Sent"] != DBNull.Value ? (DateTime?)__reader["Date_Sent"] : null,
				Time_Stamp = __reader["Time_Stamp"] != DBNull.Value ? (DateTime?)__reader["Time_Stamp"] : null,
				User_Id_Stamp = __reader["User_Id_Stamp"] != DBNull.Value ? (int?)__reader["User_Id_Stamp"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
