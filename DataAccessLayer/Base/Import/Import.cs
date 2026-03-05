using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace DataAccessLayer
{
	public partial class Import : IImport
	{
		#region injection
		public IConnection __connection;
		#endregion
		

		#region constructor
		public Import(
		IConnection __connection)
		{
		    this.__connection = __connection;
		}
		#endregion


		/// <summary>
		/// Execute the stored procedure and return the results
		/// </summary>
		/// <param name="iotptrans_Id"></param>
		/// <returns>Task<IList<Model.Import>></returns>
		public virtual async Task<IList<Model.Import>> By_Iotptrans_Id(
		string? iotptrans_Id = null
		)
		{
			var __data = new List<Model.Import>();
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
			__cmd.CommandText = "[dbo].[Import__By_Iotptrans_Id]";
			// Add parameter and allow null values
			__cmd.Parameters.AddWithNullableValue("@Iotptrans_Id",iotptrans_Id);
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
		protected Model.Import Read(SqlDataReader __reader)
		{
			// Create a new instance of the model class
			Model.Import __data = new()
			{
			};
			// Return the populated instance
			return __data;
		}

	}
}
