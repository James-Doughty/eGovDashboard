using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IIotp_Country
	{
		Task<IList<Model.Iotp_Country>> By_Alpha2Code(
		string? alpha2Code = null
		);
		Task<Model.Iotp_Country> By_Id(
		int? id = null
		);
		Task<IList<Model.Iotp_Country>> List();
	}
}
