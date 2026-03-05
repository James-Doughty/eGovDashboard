using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IDevice
	{
		Task<IList<Model.Device>> By_Account_Type_Id(
		int? account_Type_Id = null
		);
		Task<Model.Device> By_HSN(
		string? hsn = null
		);
		Task<Model.Device> By_Id(
		int? id = null
		);
		Task<IList<Model.Device>> By_Reference_Name(
		string? reference_Name = null
		);
		Task<bool> Delete(
		int? id = null,
		int? user_Id_Stamp = null
		);
		Task<Model.Device> Save(
		Model.Device __data
		);
	}
}
