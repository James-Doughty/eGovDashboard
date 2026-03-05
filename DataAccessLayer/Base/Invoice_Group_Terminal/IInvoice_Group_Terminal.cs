using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IInvoice_Group_Terminal
	{
		Task<IList<Model.Invoice_Group_Terminal>> By_Invoice_Group_Id(
		int? invoice_Group_Id = null
		);
		Task<bool> Delete(
		int? terminal_Id = null,
		int? invoice_Group_Id = null,
		int? user_Id_Stamp = null
		);
		Task<Model.Invoice_Group_Terminal> Save(
		Model.Invoice_Group_Terminal __data
		);
	}
}
