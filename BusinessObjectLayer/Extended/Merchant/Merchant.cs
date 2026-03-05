using BusinessObjectLayer.Security;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BusinessObjectLayer
{
    // Partial class implementing IMerchant interface
    public partial class Merchant : IMerchant
    {
        // Dependencies injected via constructor
        private readonly IUserToken? userToken; // Handles user authentication tokens
        private readonly ILogger<Merchant>? logger; // Logger for error handling and debugging

        /// <summary>
        /// Constructor for dependency injection using ActivatorUtilities
        /// </summary>
        [ActivatorUtilitiesConstructor]
        public Merchant(DataAccessLayer.IMerchant _merchant, IUserToken userToken, ILogger<Merchant> logger)
        {
            this._merchant = _merchant;
            this.userToken = userToken;
            this.logger = logger; // Initialize logger
        }

        /// <summary>
        /// Saves Merchant data while ensuring user details are logged with each entry
        /// </summary>
        public async Task<Model.Action_Result> Save(Model.Merchant __data)
        {
            try
            {
                Model.Action_Result action_Result = new();
                if (this.userToken != null)
                {
                    var _user = await this.userToken.GetUser();
                    if (_user != null)
                    {
                        __data.User_Id_Stamp = _user.Id;
                        __data.Time_Stamp = DateTime.Now;

                        action_Result.Object = await this._merchant.Save(__data: __data);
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
                logger?.LogError(ex, "An error occurred during the Save operation.");
                return new Model.Action_Result { Valid = false, Exception = ex.Message };
            }
        }

        /// <summary>
        /// Saves Merchant data while ensuring user details are logged with each entry
        /// </summary>
        public async Task<bool> Delete(Model.Merchant __data)
        {
            try
            {
                if (this.userToken != null)
                {
                    var _user = await this.userToken.GetUser();
                    if (_user != null)
                    {
                        return await this._merchant.Delete(__data.Id, _user.Id);
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                logger?.LogError(ex, "An error occurred during the Save operation.");
                return false;
            }
        }

        /// <summary>
        /// Retrieves a list of Merchants associated with the current user
        /// </summary>
        public async Task<IList<Model.Merchant>?> By_User_Id()
        {
            try
            {
                if (this.userToken != null)
                {
                    var _user = await this.userToken.GetUser();
                    if (_user != null)
                    {
                        return await this._merchant.By_User_Id(user_Id: _user.Id);
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                logger?.LogError(ex, "An error occurred during the By_User_Id operation.");
                return null;
            }
        }
    }
}