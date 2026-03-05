using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Terminal : ITerminal
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Terminal(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="id"></param>
		/// <returns>Task<Model.Terminal></returns>
		public virtual async Task<Model.Terminal> By_Id(
		int? id = null
		)
		{
			Model.Terminal __data = new();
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
			__cmd.CommandText = "[dbo].[Terminal__By_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Id",id);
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
		/// <param name="merchant_Id"></param>
		/// <returns>Task<IList<Model.Terminal>></returns>
		public virtual async Task<IList<Model.Terminal>> By_Merchant_Id(
		int? merchant_Id = null
		)
		{
			var __data = new List<Model.Terminal>();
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
			__cmd.CommandText = "[dbo].[Terminal__By_Merchant_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Merchant_Id",merchant_Id);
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
		/// <param name="tid"></param>
		/// <returns>Task<Model.Terminal></returns>
		public virtual async Task<Model.Terminal> By_TID(
		string? tid = null
		)
		{
			Model.Terminal __data = new();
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
			__cmd.CommandText = "[dbo].[Terminal__By_TID]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@TID",tid);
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
		/// <returns>Task<IList<Model.Terminal>></returns>
		public virtual async Task<IList<Model.Terminal>> List()
		{
			var __data = new List<Model.Terminal>();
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
			__cmd.CommandText = "[dbo].[Terminal__List]";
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
		/// <returns>Task<Model.Terminal></returns>
		public virtual async Task<Model.Terminal> Save(
		Model.Terminal __data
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
			__cmd.CommandText = "[dbo].[Terminal__Save]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Id",__data.Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Merchant_Id",__data.Merchant_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@TID",__data.Tid);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Account_Type_Id",__data.Account_Type_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Terminal_Name",__data.Terminal_Name);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Deposit_Type",__data.Deposit_Type);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Lock_CC",__data.Lock_Cc);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Lock_Ach",__data.Lock_Ach);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Fund",__data.Fund);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Org",__data.Org);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Activity",__data.Activity);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Source",__data.Source);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Project",__data.Project);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Grant_Id",__data.Grant_Id);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Serial",__data.Serial);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Accounting_Template",__data.Accounting_Template);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@User_Id_Stamp",__data.User_Id_Stamp);
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Service_Fee",__data.Service_Fee);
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
		protected Model.Terminal Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Terminal __data = new()
			{
				Id = __reader["Id"] != DBNull.Value ? (int?)__reader["Id"] : null,
				Merchant_Id = __reader["Merchant_Id"] != DBNull.Value ? (int?)__reader["Merchant_Id"] : null,
				Tid = __reader["TID"] != DBNull.Value ? (string?)__reader["TID"] : null,
				Account_Type_Id = __reader["Account_Type_Id"] != DBNull.Value ? (int?)__reader["Account_Type_Id"] : null,
				Terminal_Name = __reader["Terminal_Name"] != DBNull.Value ? (string?)__reader["Terminal_Name"] : null,
				Deposit_Type = __reader["Deposit_Type"] != DBNull.Value ? (bool?)__reader["Deposit_Type"] : null,
				Lock_Cc = __reader["Lock_CC"] != DBNull.Value ? (bool?)__reader["Lock_CC"] : null,
				Lock_Ach = __reader["Lock_Ach"] != DBNull.Value ? (bool?)__reader["Lock_Ach"] : null,
				Fund = __reader["Fund"] != DBNull.Value ? (string?)__reader["Fund"] : null,
				Org = __reader["Org"] != DBNull.Value ? (string?)__reader["Org"] : null,
				Activity = __reader["Activity"] != DBNull.Value ? (string?)__reader["Activity"] : null,
				Source = __reader["Source"] != DBNull.Value ? (string?)__reader["Source"] : null,
				Project = __reader["Project"] != DBNull.Value ? (string?)__reader["Project"] : null,
				Grant_Id = __reader["Grant_Id"] != DBNull.Value ? (string?)__reader["Grant_Id"] : null,
				Serial = __reader["Serial"] != DBNull.Value ? (string?)__reader["Serial"] : null,
				Accounting_Template = __reader["Accounting_Template"] != DBNull.Value ? (string?)__reader["Accounting_Template"] : null,
				Time_Stamp = __reader["Time_Stamp"] != DBNull.Value ? (DateTime?)__reader["Time_Stamp"] : null,
				User_Id_Stamp = __reader["User_Id_Stamp"] != DBNull.Value ? (int?)__reader["User_Id_Stamp"] : null,
				Service_Fee = __reader["Service_Fee"] != DBNull.Value ? (bool?)__reader["Service_Fee"] : null
			};
			// Return the populated instance
			return __data;
		}

	}
}
