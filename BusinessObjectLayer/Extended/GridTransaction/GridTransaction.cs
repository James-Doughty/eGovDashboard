using BusinessObjectLayer.Security;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BusinessObjectLayer
{
    public partial class GridTransaction : IGridTransaction
    {
        private readonly IUserToken? userToken; // Optional user token for authentication
        private readonly ILogger<GridTransaction>? logger; // Logger for logging errors and info

        // Constructor to initialize dependencies with ActivatorUtilitiesConstructor attribute
        [ActivatorUtilitiesConstructor]
        public GridTransaction(DataAccessLayer.IGridTransaction _gridTransaction, IUserToken userToken, ILogger<GridTransaction> logger)
        {
            this._gridTransaction = _gridTransaction;
            this.userToken = userToken;
            this.logger = logger;
        }

        // Method to search for grid transactions
        public async Task<IList<Model.GridTransaction>?> Search(Model.GridTransaction_Search gridTransactionResults_Search)
        {
            try
            {
                // Check if the user token is not null
                if (this.userToken != null)
                {
                    // Get the user from the user token
                    var user = await this.userToken.GetUser();

                    // If the user is valid, proceed with the search
                    if (user != null)
                    {
                        return await this.Search(
                            capture_date_start: gridTransactionResults_Search.Capture_Date_Start,
                            capture_date_end: gridTransactionResults_Search.Capture_Date_End,
                            sort: gridTransactionResults_Search.Sort,
                            page: gridTransactionResults_Search.Page,
                            pagesize: gridTransactionResults_Search.Page_Size,
                            user_id: user.Id,
                            merchant_filter: gridTransactionResults_Search.Merchant_Filter,
                            terminal_filter: gridTransactionResults_Search.Terminal_Filter,
                            data_filter: gridTransactionResults_Search.Data_Filter,
                            from_amount: gridTransactionResults_Search.From_Amount,
                            to_amount: gridTransactionResults_Search.To_Amount,
                            iotp_Transaction_Status_Id: gridTransactionResults_Search.Iotp_Transaction_Status_Id,
                            id: gridTransactionResults_Search.Id
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception using the logger
                logger?.LogError(ex, "An error occurred during the search operation.");
            }

            // Return null if the search was unsuccessful
            return null;
        }

        /*
          public gridColumns(url: string, gridName: string): Array<Preference_Column_Model> | null | undefined {
    var nB = _.find(this.userPayloadService.userPayloadData?.navigationBar, { url: url });
    if (nB != null) {
      
      var preferences = _.find(nB.preferences, { control: gridName });
      return preferences?.columns;
    }
    return null;
  }

         */

    }
}