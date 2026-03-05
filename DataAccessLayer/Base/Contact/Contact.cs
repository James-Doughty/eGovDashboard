using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Contact : IContact
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Contact(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="id"></param>
		/// <returns>Task<IList<Model.Contact>></returns>
		public virtual async Task<IList<Model.Contact>> Agency_Admin(
		int? id = null
		)
		{
			var __data = new List<Model.Contact>();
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
			__cmd.CommandText = "[dbo].[Contact__Agency_Admin]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Id",id);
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
		/// <param name="user_Id"></param>
		/// <returns>Task<Model.Contact></returns>
		public virtual async Task<Model.Contact> By_User_Id(
		int? user_Id = null
		)
		{
			Model.Contact __data = new();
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
			__cmd.CommandText = "[dbo].[Contact__By_User_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_Id",user_Id);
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
		/// <returns>Task<Model.Contact></returns>
		public virtual async Task<Model.Contact> Save(
		Model.Contact __data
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
			__cmd.CommandText = "[dbo].[Contact__Save]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Id",__data.Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@First",__data.First);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Last",__data.Last);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Email",__data.Email);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Phone",__data.Phone);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Fax",__data.Fax);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Address",__data.Address);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@City",__data.City);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@State",__data.State);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Zip",__data.Zip);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Contact_Type_Id",__data.Contact_Type_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_Id",__data.User_Id);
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
		protected Model.Contact Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Contact __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				First = __reader["First"] != DBNull.Value ? (string?)__reader["First"] : null,
				Last = __reader["Last"] != DBNull.Value ? (string?)__reader["Last"] : null,
				Email = __reader["Email"] != DBNull.Value ? (string?)__reader["Email"] : null,
				Phone = __reader["Phone"] != DBNull.Value ? (string?)__reader["Phone"] : null,
				Fax = __reader["Fax"] != DBNull.Value ? (string?)__reader["Fax"] : null,
				Address = __reader["Address"] != DBNull.Value ? (string?)__reader["Address"] : null,
				City = __reader["City"] != DBNull.Value ? (string?)__reader["City"] : null,
				State = __reader["State"] != DBNull.Value ? (string?)__reader["State"] : null,
				Zip = __reader["Zip"] != DBNull.Value ? (string?)__reader["Zip"] : null,
				Contact_Type_Id = __reader["Contact_Type_Id"] != DBNull.Value ? (int?)__reader["Contact_Type_Id"] : null,
				User_Id = __reader["User_Id"] != DBNull.Value ? (int?)__reader["User_Id"] : null,
				Time_Stamp = __reader["Time_Stamp"] != DBNull.Value ? (DateTime?)__reader["Time_Stamp"] : null,
				User_Id_Stamp = __reader["User_Id_Stamp"] != DBNull.Value ? (int?)__reader["User_Id_Stamp"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
