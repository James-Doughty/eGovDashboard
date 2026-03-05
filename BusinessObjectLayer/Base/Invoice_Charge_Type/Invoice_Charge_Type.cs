using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class Invoice_Charge_Type: IInvoice_Charge_Type
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.IInvoice_Charge_Type _invoice_Charge_Type;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public Invoice_Charge_Type(DataAccessLayer.IInvoice_Charge_Type _invoice_Charge_Type)
		{
			// Assign the local variable with the reference
			this._invoice_Charge_Type = _invoice_Charge_Type;
		}

		public async Task<IList<Model.Invoice_Charge_Type>> List()
		{
			return await this._invoice_Charge_Type.List();
		}
	}
}
