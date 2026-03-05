using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class Invoices: IInvoices
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.IInvoices _invoices;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public Invoices(DataAccessLayer.IInvoices _invoices)
		{
			// Assign the local variable with the reference
			this._invoices = _invoices;
		}

		public async Task<IList<Model.Invoices>> By_Year_Month(
		int? billing_Year,
		int? billing_Month
		)
		{
			return await this._invoices.By_Year_Month(
			billing_Year:billing_Year,
			billing_Month:billing_Month
			);
		}
	}
}
