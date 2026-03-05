using BusinessObjectLayer.Security;
using DataAccessLayer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BusinessObjectLayer
{
    // Partial class implementing IInvoices_Email interface
    public partial class Invoices_Email : IInvoices_Email
    {
        // Dependencies injected via constructor
        private readonly IUserToken? userToken; // For handling user authentication tokens
        private readonly ILogger<Invoices_Email>? logger; // Logger for error handling and debugging
        private readonly IInvoice_Email_Pending? invoice_Email_Pending; // Handles pending invoice email entries

        // Constructor for dependency injection via ActivatorUtilities
        [ActivatorUtilitiesConstructor]
        public Invoices_Email(DataAccessLayer.IInvoices_Email _invoices_Email,
            IUserToken userToken,
            ILogger<Invoices_Email> logger,
            IInvoice_Email_Pending invoice_Email_Pending)
        {
            this._invoices_Email = _invoices_Email; // Reference to data access layer interface for invoices
            this.userToken = userToken;
            this.logger = logger;
            this.invoice_Email_Pending = invoice_Email_Pending;
        }

        // Save method to process and store invoice emails
        public async Task<IList<Model.Invoices_Email>> Save(
            IList<Model.Invoices_Email> invoices_Emails)
        {
            try
            {
                // Retrieve the current user from the token
                var _user = await this.userToken!.GetUser();
                if (_user != null)
                {
                    // Iterate through invoices marked for sending
                    foreach (var invoice in invoices_Emails.Where((i) => i.Send))
                    {
                        // Save pending invoice email details to the database
                        await this.invoice_Email_Pending!.Save(new Model.Invoice_Email_Pending()
                        {
                            Date_Added = DateTime.Now,
                            Invoice_Id = invoice.Id,
                            Message = invoice.Message,
                            Subject = invoice.Subject,
                            User_Id_Stamp = _user.Id,
                            Time_Stamp = DateTime.Now,
                            Sent = false // Mark as unsent
                        });
                        invoice.Send = false; // Mark invoice as processed
                    }
                }
                return invoices_Emails; // Return the processed invoice list
            }
            catch (Exception ex)
            {
                // Log the exception with detailed information
                logger?.LogError(ex, "An error occurred while saving invoices emails.");
                // Rethrow the exception to ensure error handling is managed at a higher level
                throw;
            }
        }
    }
}
