using BusinessObjectLayer.Security;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
    // Partial class implementing IIotp_Brand interface
    public partial class Iotp_Brand : IIotp_Brand
    {
        // Dependencies injected via constructor
        private readonly IUserToken? userToken; // Handles user authentication tokens
        private readonly ILogger<Merchant>? logger; // Logger for error handling and debugging

        /// <summary>
        /// Constructor for dependency injection using ActivatorUtilities
        /// </summary>
        [ActivatorUtilitiesConstructor]
        public Iotp_Brand(DataAccessLayer.IIotp_Brand _iotp_Brand, IUserToken userToken, ILogger<Merchant> logger)
        {
            // Assign the local variable with the reference
            this._iotp_Brand = _iotp_Brand;
            this.userToken = userToken;
            this.logger = logger; // Initialize logger
        }

        /// <summary>
        /// Saves Iotp_Brand data while ensuring user details are logged with each entry
        /// </summary>
        public async Task<Model.Action_Result> Save(
        Model.Iotp_Brand __data
        )
        {
            try
            {
                Model.Action_Result action_Result = new();
                // Ensure user token is available
                if (this.userToken != null)
                {
                    var _user = await this.userToken.GetUser();
                    if (_user != null)
                    {
                        // Attach user ID and timestamp for tracking
                        __data.User_Id_Stamp = _user.Id;
                        __data.Time_Stamp = DateTime.Now;

                        // Save data via the data access layer reference
                        action_Result.Object = await this._iotp_Brand.Save(__data: __data);
                        action_Result.Valid = true;
                    }
                    else
                    {
                        action_Result.Valid = false;
                        action_Result.Exception = "User token is null.";
                    }
                }
                return action_Result;
            }
            catch (Exception ex)
            {
                // Log the exception using the logger.
                logger?.LogError(ex, "An error occurred during the Save operation.");
                return new Model.Action_Result { Valid = false, Exception = ex.Message };
            }
        }
    }
}
