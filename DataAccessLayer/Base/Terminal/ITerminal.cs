using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface ITerminal
	{
		Task<Model.Terminal> By_Id(
		int? id = null
		);
		Task<IList<Model.Terminal>> By_Merchant_Id(
		int? merchant_Id = null
		);
		Task<Model.Terminal> By_TID(
		string? tid = null
		);
		Task<IList<Model.Terminal>> List();
		Task<Model.Terminal> Save(
		Model.Terminal __data
		);
	}
}
