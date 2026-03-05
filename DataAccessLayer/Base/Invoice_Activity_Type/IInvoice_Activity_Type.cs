using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IInvoice_Activity_Type
	{
		Task<IList<Model.Invoice_Activity_Type>> List();
	}
}
