using BusinessObjectLayer.Security;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BusinessObjectLayer
{
    public partial class Dashboard : IDashboard
    {
        /// Add a reference to the interface
        private readonly DataAccessLayer.IDashboard _dashboard;
        private readonly IUserToken? _userToken;
        private readonly ILogger<Dashboard>? _logger; // Add logger
        /// <summary>
        /// Create the constructor with dependency injection
        /// </summary>
        // Constructor to initialize dependencies with ActivatorUtilitiesConstructor attribute
        [ActivatorUtilitiesConstructor]
        public Dashboard(DataAccessLayer.IDashboard _dashboard, IUserToken userToken, ILogger<Dashboard> logger)
        {
            this._dashboard = _dashboard;
            this._userToken = userToken;
            this._logger = logger; // Initialize logger
        }

        /// <summary>
        /// Retrieves the user dashboard information
        /// </summary>
        /// <returns>Dashboard information for the user, or null if an error occurs</returns>
        public async Task<Model.Dashboard?> User()
        {
            _logger?.LogInformation("Starting User method to retrieve dashboard information.");
            try
            {
                _logger?.LogInformation("Fetching user information from user token.");
                // Check if user token is not null
                // Get user information
                if (_userToken != null)
                {
                    var _user = await _userToken.GetUser();
                    if (_user != null)
                    {
                        _logger?.LogInformation("User found with ID: {UserId}. Retrieving dashboard information.", _user.Id);
                        return await _dashboard.User(user_id: _user.Id);
                    }
                }
                _logger?.LogWarning("User information is null.");
            }
            catch (Exception ex)
            {
                // Log the exception using the logger
                _logger?.LogError(ex, "An error occurred while retrieving the user dashboard information.");
            }
            return null; // Return null if an error occurs
        }
    }
}
