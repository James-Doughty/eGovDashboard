using BusinessObjectLayer.Security;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BusinessObjectLayer
{
    public partial class GridMerchantTerminal : IGridMerchantTerminal
    {
        private readonly IUserToken? userToken;
        private readonly ILogger<GridMerchantTerminal>? logger; // Logger for logging information and errors

        // Constructor to initialize dependencies with ActivatorUtilitiesConstructor attribute
        [ActivatorUtilitiesConstructor]
        public GridMerchantTerminal(
            DataAccessLayer.IGridMerchantTerminal _gridMerchantTerminal,
            IUserToken userToken,
            ILogger<GridMerchantTerminal> logger)
        {
            this._gridMerchantTerminal = _gridMerchantTerminal; // Reference to DataAccessLayer's IGridMerchantTerminal implementation
            this.userToken = userToken; // User token for user authentication
            this.logger = logger; // Logger for logging
        }

        // Asynchronous method to search for grid merchant terminal records
        public async Task<IList<Model.GridMerchantTerminal>?> Search(Model.GridMerchantTerminal_Search gridTransactionResults_Search)
        {
            try
            {
                // Check if userToken is not null
                if (this.userToken != null)
                {
                    // Get the user associated with the userToken
                    var _user = await this.userToken.GetUser();

                    // If the user is valid, proceed with the search
                    if (_user != null)
                    {
                        logger?.LogInformation("Starting search for GridMerchantTerminal records.");

                        // Call the search method with named parameters
                        return await this.Search(
                            pageNumber: gridTransactionResults_Search.Page,
                            pageSize: gridTransactionResults_Search.Page_Size,
                            sortColumn: gridTransactionResults_Search.Sort,
                            sortOrder: gridTransactionResults_Search.Sort_Order,
                            mid: gridTransactionResults_Search.Mid,
                            merchant_Name: gridTransactionResults_Search.Merchant_Name,
                            shortName: gridTransactionResults_Search.Short_Name,
                            stateOrg: gridTransactionResults_Search.State_Orginization,
                            merchant_Id: gridTransactionResults_Search.Id
                        );
                    }
                    else
                    {
                        logger?.LogWarning("User token is valid but user is null.");
                    }
                }
                else
                {
                    logger?.LogWarning("User token is null.");
                }
            }
            catch (Exception ex)
            {
                // Log any exceptions that occur during the search operation
                logger?.LogError(ex, "An error occurred during the search operation.");
            }

            // Return null if the search operation fails
            return null;
        }
    }
}
