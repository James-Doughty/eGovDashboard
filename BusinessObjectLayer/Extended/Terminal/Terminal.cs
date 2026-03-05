using BusinessObjectLayer.Security;          // Namespace for security-related classes like IUserToken
using Microsoft.Extensions.Logging;         // Namespace for logging functionality

namespace BusinessObjectLayer
{
    // Partial class implementing ITerminal interface
    public partial class Terminal : ITerminal
    {
        private readonly IUserToken? userToken;     // Stores user authentication token (nullable)
        private readonly ILogger<Terminal>? logger; // Logger instance for logging events/errors (nullable)

        // Constructor with dependency injection
        public Terminal(
            DataAccessLayer.ITerminal _terminal,       // Data access layer dependency
            IUserToken userToken,                  // User token for authentication
            ILogger<Terminal> logger)              // Logger for this class
        {
            this._terminal = _terminal;                    // Initialize data access reference
            this.userToken = userToken;            // Initialize user token
            this.logger = logger;                  // Initialize logger
        }

        // Asynchronous method to save terminal data
        public async Task<Model.Action_Result> Save(Model.Terminal __data)
        {
            // Create new result object to return operation status
            Model.Action_Result action_Result = new();
            try
            {
                // Check if user token exists
                if (this.userToken != null)
                {
                    // Get user information from token
                    var _user = await this.userToken.GetUser();
                    if (_user != null)
                    {
                        // Stamp the data with user ID and current timestamp
                        __data.User_Id_Stamp = _user.Id;
                        __data.Time_Stamp = DateTime.Now;

                        // Save data through data access layer and store result
                        action_Result.Object = await this._terminal.Save(__data: __data);
                        action_Result.Valid = true;    // Mark operation as successful
                    }
                    else
                    {
                        // Handle case where user couldn't be retrieved
                        action_Result.Valid = false;
                        action_Result.Exception = "User token is null.";
                    }
                }
            }
            catch (Exception ex)
            {
                // Log any exceptions that occur during the save operation
                logger?.LogError(ex, "An error occurred during the Save operation.");
                action_Result.Valid = false;       // Mark operation as failed
                action_Result.Exception = ex.Message; // Store error message
            }
            return action_Result;                  // Return result of operation
        }
    }
}