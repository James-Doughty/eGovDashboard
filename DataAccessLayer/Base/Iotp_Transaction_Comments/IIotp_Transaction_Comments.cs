using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IIotp_Transaction_Comments
	{
		Task<bool> Delete(
		int? id = null,
		int? user_Id_Stamp = null
		);
		Task<Model.Iotp_Transaction_Comments> Save(
		Model.Iotp_Transaction_Comments __data
		);
	}
}
