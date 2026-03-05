using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IInvoice_Detail
	{
		Task<IList<Model.Invoice_Detail>> Additional_Charges_By_Invoice_Id(
		int? invoice_Id = null
		);
		Task<IList<Model.Invoice_Detail>> By_Invoice_Id(
		int? invoice_Id = null
		);
		Task<bool> Delete(
		int? id = null,
		int? user_Id_Stamp = null
		);
		Task<Model.Invoice_Detail> Save(
		Model.Invoice_Detail __data
		);
	}
}
