using BusinessObjectLayer.Security;
using DataAccessLayer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BusinessObjectLayer
{
    public partial class Invoice_Detail : IInvoice_Detail
    {
        // Logger instance for logging information
        private readonly ILogger<Terminal>? logger;
        // User token for obtaining user details
        private readonly IUserToken? userToken;

        /// <summary>
        /// Constructor with dependency injection
        /// </summary>
        /// <param name="__ref">Data access layer reference</param>
        /// <param name="userToken">User token</param>
        /// <param name="logger">Logger</param>
        [ActivatorUtilitiesConstructor]
        public Invoice_Detail(DataAccessLayer.IInvoice_Detail _invoice_Detail,
            IUserToken userToken,
            ILogger<Terminal> logger)
        {
            this._invoice_Detail = _invoice_Detail; // Initialize the DataAccessLayer reference
            this.userToken = userToken; // Initialize the user token
            this.logger = logger; // Initialize the logger
        }

        /// <summary>
        /// Save method to save invoice details
        /// </summary>
        /// <param name="__data">Invoice details</param>
        /// <returns>Action result indicating success or failure</returns>
        public async Task<Model.Action_Result> Save(Model.Invoice_Detail? __data)
        {
            try
            {
                // Check if user token is not null
                if (this.userToken != null)
                {
                    // Get user details from the token
                    var _user = await this.userToken.GetUser();

                    // If user details and data are available, save the invoice details
                    if (_user != null && __data != null)
                    {
                        Model.Action_Result action_Result = new();

                        // Update timestamp and user ID stamp
                        __data.Time_Stamp = DateTime.Now;
                        __data.User_Id_Stamp = _user.Id;

                        // Save the invoice details using data access layer
                        __data = await this._invoice_Detail.Save(__data: __data);

                        action_Result.Object = __data;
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
                return new Model.Action_Result { Valid = false, Exception = ex.Message };
            }
        }

        /// <summary>
        /// Delete method to delete invoice details
        /// </summary>
        /// <param name="__data">Invoice details</param>
        /// <returns>Action result indicating success or failure</returns>
        public async Task<Model.Action_Result> Delete(Model.Invoice_Detail? __data)
        {
            try
            {
                // Check if user token is not null
                if (this.userToken != null)
                {
                    // Get user details from the token
                    var _user = await this.userToken.GetUser();

                    // If user details and data are available, delete the invoice details
                    if (_user != null && __data != null)
                    {
                        Model.Action_Result action_Result = new();

                        // Delete the invoice details using data access layer
                        var results = await this._invoice_Detail.Delete(id: __data.Id, user_Id_Stamp: _user.Id);

                        action_Result.Valid = results;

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
                logger?.LogError(ex, "An error occurred during the Delete operation.");
                return new Model.Action_Result { Valid = false, Exception = ex.Message };
            }
        }
    }
}
