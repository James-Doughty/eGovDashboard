using BusinessObjectLayer.Security;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BusinessObjectLayer
{
    // Class implementing IIotp_Transaction_Detail_Result interface
    public class Iotp_Transaction_Detail_Result : IIotp_Transaction_Detail_Result
    {
        // Dependencies injected via constructor
        private readonly IIotp_Transaction_Detail iotp_Transaction_Detail; // Handles transaction details
        private readonly IUserToken userToken; // For user authentication
        private readonly ILogger<Iotp_Transaction_Detail_Result> logger; // Logger for error handling

        /// <summary>
        /// Constructor for dependency injection using ActivatorUtilities
        /// </summary>
        [ActivatorUtilitiesConstructor]
        public Iotp_Transaction_Detail_Result(IIotp_Transaction_Detail iotp_Transaction_Detail, IUserToken userToken, ILogger<Iotp_Transaction_Detail_Result> logger)
        {
            this.iotp_Transaction_Detail = iotp_Transaction_Detail;
            this.userToken = userToken;
            this.logger = logger; // Initialize logger
        }

        /// <summary>
        /// Retrieves transaction details by ID and ensures user identity is verified
        /// </summary>
        public async Task<Model.Iotp_Transaction_Detail_Result?> By_Id(Model.Iotp_Transaction_Detail_Result_Search iotp_Transaction_Detail_Result_Search)
        {
            try
            {
                // Retrieve the current user
                var _user = await this.userToken.GetUser();
                if (_user != null)
                {
                    // Fetch transaction details with user ID validation
                    return new Model.Iotp_Transaction_Detail_Result(await this.iotp_Transaction_Detail.By_Id(
                        user_id: _user.Id,
                        iotp_Transaction_Id: iotp_Transaction_Detail_Result_Search.Id));
                }
            }
            catch (Exception ex)
            {
                // Log the exception using the logger.
                logger.LogError(ex, "An error occurred during the By_Id operation.");
            }
            return null; // Return null if an error occurs or user is not found
        }
    }
}
