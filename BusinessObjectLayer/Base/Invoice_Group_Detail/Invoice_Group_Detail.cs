using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class Invoice_Group_Detail: IInvoice_Group_Detail
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.IInvoice_Group_Detail _invoice_Group_Detail;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public Invoice_Group_Detail(DataAccessLayer.IInvoice_Group_Detail _invoice_Group_Detail)
		{
			// Assign the local variable with the reference
			this._invoice_Group_Detail = _invoice_Group_Detail;
		}

		public async Task<Model.Invoice_Group_Detail> By_Group_Id(
		int? invoice_Group_Id
		)
		{
			return await this._invoice_Group_Detail.By_Group_Id(
			invoice_Group_Id:invoice_Group_Id
			);
		}
	}
}
