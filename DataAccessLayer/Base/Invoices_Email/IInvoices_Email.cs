using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IInvoices_Email
	{
		Task<IList<Model.Invoices_Email>> By_Year_Month(
		int? billing_Year = null,
		int? billing_Month = null
		);
	}
}
