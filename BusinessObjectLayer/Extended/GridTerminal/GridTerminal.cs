using BusinessObjectLayer.Security;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BusinessObjectLayer
{
    public partial class GridTerminal : IGridTerminal
    {
        // Declare the user token and logger as private readonly fields.
        private readonly IUserToken? userToken;
        private readonly ILogger<GridTerminal>? logger;

        // Constructor that uses dependency injection to initialize the class with required services.
        [ActivatorUtilitiesConstructor]
        public GridTerminal(
            DataAccessLayer.IGridTerminal _gridTerminal, // Reference to the data access layer interface
            IUserToken userToken, // User token service
            ILogger<GridTerminal> logger // Logger service
        )
        {
            this._gridTerminal = _gridTerminal; // Assign the data access layer reference
            this.userToken = userToken; // Assign the user token service
            this.logger = logger; // Assign the logger service
        }

        // Asynchronous method to search for grid terminals based on the given search criteria.
        public async Task<IList<Model.GridTerminal>?> Search(
            Model.GridTerminal_Search gridTerminal_Search // Search criteria
        )
        {
            try
            {
                // Check if the user token is not null.
                if (this.userToken != null)
                {
                    // Get the user associated with the token.
                    var _user = await this.userToken.GetUser();
                    // Check if the user is not null.
                    if (_user != null)
                    {
                        // If the user token and user are valid, proceed with the search.
                        return await this.Search(
                            sortColumn: gridTerminal_Search.Sort, // Sort column
                            sortOrder: gridTerminal_Search.Sort_Order, // Sort order
                            tid: gridTerminal_Search.TID, // Terminal ID
                            terminal_Name: gridTerminal_Search.Terminal_Name, // Terminal name
                            accounting_Template: gridTerminal_Search.Accounting_Template, // Accounting template
                            merchant_Id: gridTerminal_Search.Merchant_Id // Merchant ID
                        );
                    }
                }
                else
                {
                    // Log a warning if the user token is null.
                    logger?.LogWarning("User token is null.");
                }
            }
            catch (Exception ex)
            {
                // Log the exception using the logger.
                logger?.LogError(ex, "An error occurred during the search operation.");
            }

            // Return null if the search fails.
            return null;
        }
    }
}
