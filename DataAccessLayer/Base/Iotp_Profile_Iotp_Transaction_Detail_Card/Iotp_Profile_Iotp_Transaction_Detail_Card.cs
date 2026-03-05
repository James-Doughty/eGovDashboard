using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Iotp_Profile_Iotp_Transaction_Detail_Card : IIotp_Profile_Iotp_Transaction_Detail_Card
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Iotp_Profile_Iotp_Transaction_Detail_Card(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="iotp_Profile_Id"></param>
		/// <returns>Task<IList<Model.Iotp_Profile_Iotp_Transaction_Detail_Card>></returns>
		public virtual async Task<IList<Model.Iotp_Profile_Iotp_Transaction_Detail_Card>> By_Iotp_Profile_Id(
		int? iotp_Profile_Id = null
		)
		{
			var __data = new List<Model.Iotp_Profile_Iotp_Transaction_Detail_Card>();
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
			__cmd.CommandText = "[dbo].[Iotp_Profile_Iotp_Transaction_Detail_Card__By_Iotp_Profile_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotp_Profile_Id",iotp_Profile_Id);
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
		/// <param name="iotp_Profile_Id"></param>
		/// <param name="iotp_Transaction_Detail_Card_Id"></param>
		/// <param name="user_Id_Stamp"></param>
		/// <returns>Task<bool></returns>
		public virtual async Task<bool> Delete(
		int? iotp_Profile_Id = null,
		int? iotp_Transaction_Detail_Card_Id = null,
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
			__cmd.CommandText = "[dbo].[Iotp_Profile_Iotp_Transaction_Detail_Card__Delete]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotp_Profile_Id",iotp_Profile_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotp_Transaction_Detail_Card_Id",iotp_Transaction_Detail_Card_Id);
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
		/// <param name="int? iotp_Profile_Id = null"></param>
		/// <returns>Task<Model.Iotp_Profile_Iotp_Transaction_Detail_Card></returns>
		public virtual async Task<Model.Iotp_Profile_Iotp_Transaction_Detail_Card> Save(
		Model.Iotp_Profile_Iotp_Transaction_Detail_Card __data,
		int? iotp_Profile_Id = null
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
			__cmd.CommandText = "[dbo].[Iotp_Profile_Iotp_Transaction_Detail_Card__Save]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotp_Profile_Id",iotp_Profile_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotp_Transaction_Detail_Card_Id",__data.Iotp_Transaction_Detail_Card_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Active",__data.Active);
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
		protected Model.Iotp_Profile_Iotp_Transaction_Detail_Card Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Iotp_Profile_Iotp_Transaction_Detail_Card __data = new()
			{
				Iotp_Profile_Id = __reader["Iotp_Profile_Id"] != DBNull.Value ? (int?)__reader["Iotp_Profile_Id"] : null,
				Iotp_Transaction_Detail_Card_Id = __reader["Iotp_Transaction_Detail_Card_Id"] != DBNull.Value ? (int?)__reader["Iotp_Transaction_Detail_Card_Id"] : null,
				Active = __reader["Active"] != DBNull.Value ? (bool?)__reader["Active"] : null,
				Time_Stamp = __reader["Time_Stamp"] != DBNull.Value ? (DateTime?)__reader["Time_Stamp"] : null,
				User_Id_Stamp = __reader["User_Id_Stamp"] != DBNull.Value ? (int?)__reader["User_Id_Stamp"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
