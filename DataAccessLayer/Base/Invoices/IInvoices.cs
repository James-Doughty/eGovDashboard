using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IInvoices
	{
		Task<IList<Model.Invoices>> By_Year_Month(
		int? billing_Year = null,
		int? billing_Month = null
		);
	}
}
