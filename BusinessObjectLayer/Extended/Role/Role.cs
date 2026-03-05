using BusinessObjectLayer.Security;
using Microsoft.Extensions.Logging; // Add this namespace for logging

namespace BusinessObjectLayer
{
    // Partial class implementing IRole interface
    public partial class Role : IRole
    {
        // Dependencies injected via constructor
        private readonly IUserToken? userToken; // Holds user authentication token details
        private readonly ILogger<Role>? logger; // Logger for error handling and debugging
        /// Add a reference to the interface
        private readonly DataAccessLayer.IRole _role;

        /// <summary>
        /// Constructor to initialize dependencies using Dependency Injection
        /// </summary>
        public Role(DataAccessLayer.IRole __ref, IUserToken userToken, ILogger<Role> logger)
        {
            this._role = __ref;
            this.userToken = userToken;
            this.logger = logger; // Initialize logger for error handling
        }

        /// <summary>
        /// Retrieves a list of roles based on the current user's ID
        /// </summary>
        /// <returns>
        /// A list of roles if the user token is valid; otherwise, returns null.
        /// </returns>
        public async Task<IList<Model.Role>?> By_User_Id()
        {
            try
            {
                if (this.userToken != null) // Check if the user token is available
                {
                    var _user = await this.userToken.GetUser(); // Retrieve the user details from the token
                    if (_user != null) // Proceed only if the user is valid
                    {
                        // If the user token and user are valid, proceed with the search.
                        return await this._role.By_User_Id(user_Id: _user.Id);
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception using the logger for troubleshooting purposes
                logger?.LogError(ex, "An error occurred during the By_User_Id operation.");
            }

            // Return null if token retrieval fails or an error occurs
            return null;
        }

        /// <summary>
        /// Retrieves a list of roles based on the current user's ID
        /// </summary>
        /// <returns>
        /// A list of roles if the user token is valid; otherwise, returns null.
        /// </returns>
        public async Task<bool> Delete(Model.Role? role)
        {
            try
            {
                if (this.userToken != null && role != null) // Check if the user token is available
                {
                    var _user = await this.userToken.GetUser(); // Retrieve the user details from the token
                    if (_user != null) // Proceed only if the user is valid
                    {
                        // If the user token and user are valid, proceed with the search.
                        return await this._role.Delete(id: role.Id, user_Id_Stamp: _user.Id);
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception using the logger for troubleshooting purposes
                logger?.LogError(ex, "An error occurred during the By_User_Id operation.");
            }

            // Return null if token retrieval fails or an error occurs
            return false;
        }
    }
}
