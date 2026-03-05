using BusinessObjectLayer.Security;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BusinessObjectLayer
{
    public partial class Account_Type : IAccount_Type
    {
        private readonly IUserToken? _userToken;
        private readonly ILogger<Account_Type>? _logger;

        /// <summary>
        /// Constructor with dependency injection
        /// </summary>
        /// <param name="accountTypeRef">Reference to the DataAccessLayer.IAccount_Type</param>
        /// <param name="userToken">Reference to the BusinessObjectLayer.Security.IUserToken</param>
        /// <param name="logger">Reference to the Microsoft.Extensions.Logging.ILogger</param>
        // Constructor to initialize dependencies with ActivatorUtilitiesConstructor attribute
        [ActivatorUtilitiesConstructor]
        public Account_Type(DataAccessLayer.IAccount_Type _account_Type,
                            IUserToken userToken,
                            ILogger<Account_Type> logger)
        {
            // Assign the local variables with the references
            this._account_Type = _account_Type;
            _userToken = userToken;
            _logger = logger;
        }

        /// <summary>
        /// Save the Account_Type data
        /// </summary>
        /// <param name="data">Model.Account_Type data to save</param>
        /// <returns>Model.Action_Result indicating the result of the operation</returns>
        public async Task<Model.Action_Result> Save(Model.Account_Type data)
        {
            try
            {
                // Get the user token
                var user = await _userToken!.GetUser();
                if (user != null)
                {
                    // Create a new Action_Result object
                    Model.Action_Result actionResult = new();

                    // Set the User_Id_Stamp with the user's ID
                    data.User_Id_Stamp = user.Id;

                    // Save the data using the data access layer reference
                    var result = await _account_Type.Save(__data: data);
                    if(data.Id == null)
                    {
                        if (result.Processor != null)
                        {
                            result.Processor.Account_Type = result.Id;
                            result = await _account_Type.Save(__data: data);
                        }
                    }

                    // Set the result object and validity in the action result
                    actionResult.Object = result;
                    actionResult.Valid = true;

                    return actionResult;
                }
                else
                {
                    _logger?.LogError("Missing User");
                    // Throw an exception if the user is missing
                    return new Model.Action_Result { Valid = false, Exception = "Missing User" };
                }
            }
            catch (Exception ex)
            {
                // Log the exception using the logger
                _logger?.LogError(ex, "An error occurred during the Save operation.");
                return new Model.Action_Result { Valid = false, Exception = ex.Message };
            }
        }
    }
}