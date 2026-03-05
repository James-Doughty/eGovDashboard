using BusinessObjectLayer.Security;
using Model;

namespace BusinessObjectLayer.UserAccount
{
    public class User_Payload : IUser_Payload
    {
        private readonly IUserToken userToken; // Dependency for JWT token generation and validation
        private readonly DataAccessLayer.IUserAccess_Payload userAccess_Payload;
        private readonly DataAccessLayer.IUser_Preferences user_Preferences;

        public User_Payload(IUserToken userToken,
            DataAccessLayer.IUser_Preferences user_Preferences,
            DataAccessLayer.IUserAccess_Payload userAccess_Payload)
        {
            this.userToken = userToken;
            this.userAccess_Payload = userAccess_Payload;
            this.user_Preferences = user_Preferences;
        }

        /// <summary>
        /// Get the user dashboard and settings based on the user from the token
        /// </summary>
        /// <returns></returns>
        public async Task<Model.UserAccess_Payload> GetUser()
        {
            var _user = await this.userToken.GetUser();
            if (_user != null)
            {
                var userId = _user.Id;
                if (userId != null)
                {
                    return await GetUser((int)userId);
                }
            }

            return new();
        }

        /// <summary>
        /// Get the user dashboard and settings
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<Model.UserAccess_Payload> GetUser(int userId)
        {
            return await this.userAccess_Payload.userAccess_Payload(userId);
        }

        public async Task<Model.Action_Result> Save(Model.UserNavigationBar? userNavigationBar)
        {
            var _user = await this.userToken.GetUser();
            if (_user != null)
            {
                var userId = _user.Id;
                if (userId != null)
                {
                    if (userNavigationBar != null)
                    {
                        var user_Preferences = await this.user_Preferences.By_User_Id_Page_Access_ID((int)userId, userNavigationBar.Id);
                        if (user_Preferences == null)
                        {
                            user_Preferences = new Model.User_Preferences();
                        }
                        user_Preferences.User_Id = userId;
                        user_Preferences.Page_Access_Id = userNavigationBar.Id;
                        user_Preferences.Preferences = Newtonsoft.Json.JsonConvert.SerializeObject(userNavigationBar.Preferences);
                        await this.user_Preferences.Save(user_Preferences);
                    }
                    var user = await GetUser((int)userId);
                    return new Model.Action_Result()
                    {
                        Valid = true,
                        Object = user,
                    };
                }
            }
            return new Model.Action_Result() { 
                Message = "Could not save preferences",
                Valid = false
            };
        }

    }
}
