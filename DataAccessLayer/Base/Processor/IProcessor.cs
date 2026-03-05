using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IProcessor
	{
		Task<Model.Processor> By_Id(
		int? id = null
		);
		Task<IList<Model.Processor>> List();
	}
}
