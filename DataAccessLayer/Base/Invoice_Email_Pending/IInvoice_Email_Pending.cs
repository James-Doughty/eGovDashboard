using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IInvoice_Email_Pending
	{
		Task<IList<Model.Invoice_Email_Pending>> Pending();
		Task<Model.Invoice_Email_Pending> Save(
		Model.Invoice_Email_Pending __data
		);
	}
}
