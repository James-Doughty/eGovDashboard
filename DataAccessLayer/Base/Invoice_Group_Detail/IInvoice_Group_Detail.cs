using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IInvoice_Group_Detail
	{
		Task<Model.Invoice_Group_Detail> By_Group_Id(
		int? invoice_Group_Id = null
		);
	}
}
