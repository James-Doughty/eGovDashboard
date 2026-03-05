using BusinessObjectLayer.Security;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Model;
using System.Xml.Linq;

namespace BusinessObjectLayer
{
    public partial class Invoice_Group_Detail : IInvoice_Group_Detail
    {
        // Logger instance for logging information
        private readonly ILogger<Invoice_Group_Detail>? logger;
        // User token for obtaining user details
        private readonly IUserToken? userToken;
        // Data access layer references for invoice group and terminals
        private readonly DataAccessLayer.IInvoice_Group? invoice_Group;
        private readonly DataAccessLayer.IInvoice_Group_Terminal? invoice_GroupTerminal;

        /// <summary>
        /// Constructor with dependency injection
        /// </summary>
        /// <param name="__ref">Data access layer reference</param>
        /// <param name="userToken">User token</param>
        /// <param name="invoice_Group">Invoice group reference</param>
        /// <param name="invoice_GroupTerminal">Invoice group terminal reference</param>
        /// <param name="logger">Logger</param>
        [ActivatorUtilitiesConstructor]
        public Invoice_Group_Detail(DataAccessLayer.IInvoice_Group_Detail _invoice_Group_Detail,
            IUserToken userToken,
            DataAccessLayer.IInvoice_Group invoice_Group,
            DataAccessLayer.IInvoice_Group_Terminal invoice_GroupTerminal,
            ILogger<Invoice_Group_Detail> logger)
        {
            this._invoice_Group_Detail = _invoice_Group_Detail; // Initialize the DataAccessLayer reference
            this.userToken = userToken; // Initialize the user token
            this.logger = logger; // Initialize the logger
            this.invoice_Group = invoice_Group; // Initialize the invoice group reference
            this.invoice_GroupTerminal = invoice_GroupTerminal; // Initialize the invoice group terminal reference
        }

        /// <summary>
        /// Save method to save invoice group details
        /// </summary>
        /// <param name="__data">Invoice group details</param>
        /// <returns>Action result indicating success or failure</returns>
        public async Task<Model.Action_Result> Save(Model.Invoice_Group_Detail __data)
        {
            try
            {
                // Check if user token is not null
                if (this.userToken != null)
                {
                    // Get user details from the token
                    var _user = await this.userToken.GetUser();

                    // If user details and data are available, save the invoice group details
                    if (_user != null && __data != null && invoice_Group != null)
                    {
                        Model.Action_Result action_Result = new();

                        // Save the invoice group details
                        var _invoice_Group = await this.invoice_Group.Save(new Model.Invoice_Group()
                        {
                            Email_Address = __data.Email_Address,
                            Group_Name = __data.Group_Name,
                            Id = __data.Id,
                            Time_Stamp = DateTime.Now,
                            User_Id_Stamp = _user.Id
                        });

                        // Save the terminals associated with the invoice group
                        if (__data.Terminals != null)
                        {
                            await Save_Group_Terminals(_invoice_Group.Id, _user.Id, __data.Terminals);
                        }

                        action_Result.Object = await this.By_Group_Id(_invoice_Group.Id);
                        action_Result.Valid = true;

                        return action_Result;
                    }
                    else
                    {
                        throw new ArgumentException("Missing Data or User");
                    }
                }
                else
                {
                    throw new ArgumentException("Missing Data or User");
                }
            }
            catch (Exception ex)
            {
                // Log the exception using the logger
                logger?.LogError(ex, "An error occurred during the Save operation.");
                return new Model.Action_Result
                {
                    Valid = false,
                    Exception = ex.Message
                };
            }
        }

        /// <summary>
        /// Save method to save invoice group terminals
        /// </summary>
        /// <param name="invoice_Group_Id">Invoice group ID</param>
        /// <param name="userIdStamp">User ID stamp</param>
        /// <param name="invoice_Group_Detail_Terminals">List of invoice group terminals</param>
        /// <returns>Task representing the asynchronous operation</returns>
        private async Task Save_Group_Terminals(int? invoice_Group_Id, int? userIdStamp, IList<Invoice_Group_Detail_Terminal> invoice_Group_Detail_Terminals)
        {
            try
            {
                // Check if required parameters are not null
                if (invoice_Group_Id != null && userIdStamp != null)
                {
                    // Get existing terminals for the invoice group
                    var existingTerminals = await this.invoice_GroupTerminal!.By_Invoice_Group_Id(invoice_Group_Id);

                    // Identify terminals to add
                    var terminalsToAdd = invoice_Group_Detail_Terminals.Where(newTerminal => !existingTerminals.Any(et => et.Terminal_Id == newTerminal.Terminal_Id)).ToList();

                    // Identify terminals to remove
                    var terminalsToRemove = existingTerminals.Where(et => !invoice_Group_Detail_Terminals.Any(nt => nt.Terminal_Id == et.Terminal_Id)).ToList();

                    // Add new terminals
                    foreach (var terminal in terminalsToAdd)
                    {
                        await this.invoice_GroupTerminal.Save(new Model.Invoice_Group_Terminal
                        {
                            Invoice_Group_Id = invoice_Group_Id,
                            Terminal_Id = terminal.Terminal_Id,
                            Time_Stamp = DateTime.Now,
                            User_Id_Stamp = userIdStamp
                        });
                    }

                    // Remove unwanted terminals
                    foreach (var terminal in terminalsToRemove)
                    {
                        await this.invoice_GroupTerminal.Delete(terminal.Terminal_Id, terminal.Invoice_Group_Id, userIdStamp);
                    }
                }
                else
                {
                    throw new ArgumentException("Missing Data or User");
                }
            }
            catch (Exception ex)
            {
                // Log the exception using the logger
                logger?.LogError(ex, "An error occurred during the Save_Group_Terminals operation.");
                throw; // Re-throw the exception to indicate failure
            }
        }
    }
}
