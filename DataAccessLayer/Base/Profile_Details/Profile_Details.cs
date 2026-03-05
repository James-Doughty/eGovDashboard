using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Profile_Details : IProfile_Details
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Profile_Details(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="profile_Id"></param>
		/// <returns>Task<IList<Model.Profile_Details>></returns>
		public virtual async Task<IList<Model.Profile_Details>> By_Profile_Id(
		string? profile_Id = null
		)
		{
			var __data = new List<Model.Profile_Details>();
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
			__cmd.CommandText = "[dbo].[Profile_Details__By_Profile_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Profile_Id",profile_Id);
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
		protected Model.Profile_Details Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Profile_Details __data = new()
			{
				Customerjson = __reader["CustomerJSON"] != DBNull.Value ? (string?)__reader["CustomerJSON"] : null,
				Cardjson = __reader["CardJSON"] != DBNull.Value ? (string?)__reader["CardJSON"] : null,
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				Profileid = __reader["ProfileId"] != DBNull.Value ? (string?)__reader["ProfileId"] : null,
				Account_Id = __reader["Account_Id"] != DBNull.Value ? (int?)__reader["Account_Id"] : null,
				Default_Account = __reader["Default_Account"] != DBNull.Value ? (bool?)__reader["Default_Account"] : null,
				Brand_Id = __reader["Brand_Id"] != DBNull.Value ? (int?)__reader["Brand_Id"] : null,
				Merchant_Accessjson = __reader["Merchant_AccessJson"] != DBNull.Value ? (string?)__reader["Merchant_AccessJson"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
