using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class Invoice_Detail: IInvoice_Detail
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.IInvoice_Detail _invoice_Detail;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public Invoice_Detail(DataAccessLayer.IInvoice_Detail _invoice_Detail)
		{
			// Assign the local variable with the reference
			this._invoice_Detail = _invoice_Detail;
		}

		public async Task<IList<Model.Invoice_Detail>> Additional_Charges_By_Invoice_Id(
		int? invoice_Id
		)
		{
			return await this._invoice_Detail.Additional_Charges_By_Invoice_Id(
			invoice_Id:invoice_Id
			);
		}
		public async Task<IList<Model.Invoice_Detail>> By_Invoice_Id(
		int? invoice_Id
		)
		{
			return await this._invoice_Detail.By_Invoice_Id(
			invoice_Id:invoice_Id
			);
		}
		public async Task<bool> Delete(
		int? id,
		int? user_Id_Stamp
		)
		{
			return await this._invoice_Detail.Delete(
			id:id,
			user_Id_Stamp:user_Id_Stamp
			);
		}
	}
}
