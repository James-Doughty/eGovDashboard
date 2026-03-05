using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IIotp_Brand
	{
		Task<IList<Model.Iotp_Brand>> By_BrandId(
		string? brandId = null
		);
		Task<Model.Iotp_Brand> By_Id(
		int? id = null
		);
		Task<bool> Delete(
		int? id = null,
		int? user_Id_Stamp = null
		);
		Task<IList<Model.Iotp_Brand>> List();
		Task<Model.Iotp_Brand> Save(
		Model.Iotp_Brand __data
		);
	}
}
