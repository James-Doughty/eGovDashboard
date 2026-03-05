using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Grid_Profile : IGrid_Profile
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Grid_Profile(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="first_Name"></param>
		/// <param name="last_Name"></param>
		/// <param name="profileId"></param>
		/// <param name="user_Id"></param>
		/// <returns>Task<IList<Model.Grid_Profile>></returns>
		public virtual async Task<IList<Model.Grid_Profile>> Search(
		string? first_Name = null,
		string? last_Name = null,
		string? profileId = null,
		int? user_Id = null
		)
		{
			var __data = new List<Model.Grid_Profile>();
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
			__cmd.CommandText = "[dbo].[Grid_Profile__Search]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@First_Name",first_Name);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Last_Name",last_Name);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@ProfileId",profileId);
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
		protected Model.Grid_Profile Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Grid_Profile __data = new()
			{
				Customerjson = __reader["CustomerJson"] != DBNull.Value ? (string?)__reader["CustomerJson"] : null,
				Number = __reader["Number"] != DBNull.Value ? (string?)__reader["Number"] : null,
				Profileid = __reader["ProfileId"] != DBNull.Value ? (string?)__reader["ProfileId"] : null,
				Default_Account = __reader["Default_Account"] != DBNull.Value ? (bool?)__reader["Default_Account"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
