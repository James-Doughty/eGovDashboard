using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IInvoice_Group
	{
		Task<Model.Invoice_Group> Save(
		Model.Invoice_Group __data
		);
	}
}
