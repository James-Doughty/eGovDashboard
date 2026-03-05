using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class Invoices_Email: IInvoices_Email
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.IInvoices_Email _invoices_Email;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public Invoices_Email(DataAccessLayer.IInvoices_Email _invoices_Email)
		{
			// Assign the local variable with the reference
			this._invoices_Email = _invoices_Email;
		}

		public async Task<IList<Model.Invoices_Email>> By_Year_Month(
		int? billing_Year,
		int? billing_Month
		)
		{
			return await this._invoices_Email.By_Year_Month(
			billing_Year:billing_Year,
			billing_Month:billing_Month
			);
		}
	}
}
