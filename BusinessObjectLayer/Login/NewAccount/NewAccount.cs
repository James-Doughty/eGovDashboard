using BusinessObjectLayer.Security;
using BusinessObjectLayer.UserManagement;
using Microsoft.AspNetCore.Http;
using System.Linq;


namespace BusinessObjectLayer
{
    public class NewAccount : INewAccount
    {
        private readonly DataAccessLayer.IUser user; // Dependency for user-related operations
        private readonly IApplication_Message application_Message; // Dependency for application message-related operations
        private readonly IUserToken userToken; // Dependency for JWT token generation and validation
        private readonly DataAccessLayer.IUser_Password_Reset user_Password_Reset; // Dependency for user password reset operations
        private readonly IHttpContextAccessor httpContextAccessor; // Dependency for accessing the current HTTP context
        private readonly IUser_Account user_Account;
        private readonly DataAccessLayer.IContact contact;

        public NewAccount(
            IHttpContextAccessor httpContextAccessor,
            DataAccessLayer.IUser user,
            IUserToken userToken,
            IApplication_Message application_Message,
            DataAccessLayer.IUser_Password_Reset user_Password_Reset,
            IUser_Account user_Account,
            DataAccessLayer.IContact contact
        )
        {
            this.user = user;
            this.userToken = userToken;
            this.application_Message = application_Message;
            this.user_Password_Reset = user_Password_Reset;
            this.httpContextAccessor = httpContextAccessor;
            this.user_Account = user_Account;
            this.contact = contact;
        }

        /// <summary>
        /// Validates a password reset token.
        /// </summary>
        /// <param name="token">The password reset token.</param>
        /// <returns>A UserToken object indicating the validity of the token.</returns>
        public async Task<Model.UserToken> ValidateToken(string? token)
        {
            Model.UserToken userToken = new() { Valid = false };
            Model.Application_Message application_Message = new();
            if (token != null)
            {
                token = System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(token));

                if (await this.userToken.ValidateToken(token))
                {
                    var userId = await this.userToken.GetUser(token);

                    if (userId != null)
                    {
                        var userPasswordReset = await this.user_Password_Reset.By_User_ID_Active(user_ID: userId.Id);

                        if (userPasswordReset != null)
                        {
                            if (userPasswordReset.Active != null && (bool)userPasswordReset.Active)
                            {
                                var user = await this.user.By_Id(id: userId.Id);
                                if (user.User_Status_Id != null)
                                {
                                    switch ((Model.User_StatusList)user.User_Status_Id)
                                    {
                                        case Model.User_StatusList.Request_Pending:
                                            var user_token = await this.userToken.GenerateToken(user);
                                            userToken.Expiration = user_token.expiration;
                                            // Add the token to the response headers.
                                            var responseHeaders = this.httpContextAccessor?.HttpContext?.Response?.Headers;
                                            if (responseHeaders != null)
                                            {
                                                responseHeaders.Authorization = $"Bearer {user_token.token}";
                                            }

                                            userToken.Valid = true;
                                            break;

                                        default:
                                            application_Message = await this.application_Message.Password_Reset___Invalid_User_Status();
                                            userToken.Valid = false;
                                            userToken.Message = application_Message.Message;
                                            break;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            userToken.Message = application_Message.Message;
            return userToken;
        }

        /// <summary>
        /// Retrieves a pending user account by ID.
        /// </summary>
        public async Task<Model.New_User_Account?> Get_User()
        {
            Model.New_User_Account? newUserAccount = null;
            //Get the current user
            var _user = await this.userToken.GetUser();
            if (_user != null)
            {
                if (_user.Id != null)
                {
                    var userAccount = new Model.User_Account
                    {
                        Id = _user.Id
                    };
                    userAccount = await this.user_Account.By_Id(userAccount);
                    if (userAccount?.User_Status_Id != null)
                    {
                        //See if the request is pending
                        if ((Model.User_StatusList)userAccount.User_Status_Id == Model.User_StatusList.Request_Pending)
                        {
                            var contact = await this.contact.By_User_Id(_user.Id);
                            newUserAccount = new Model.New_User_Account
                            {
                                Id = _user.Id,
                                LastName = contact.Last,
                                FirstName = contact.First
                            };
                        }
                    }
                }
            }
            return newUserAccount;
        }

        /// <summary>
        /// Activate the new account, send a password reset to the new account
        /// </summary>
        /// <param name="newUserAccount"></param>
        /// <returns></returns>
        public async Task<Model.Action_Result> Save(Model.New_User_Account newUserAccount)
        {
            //Create a password reset for the account
            var userPasswordReset = await this.user_Password_Reset.By_User_ID_Active(user_ID: newUserAccount.Id);
            Model.Application_Message? application_Message = null;
            Model.Action_Result new_User_Account_Result = new() { Valid = false };

            if (userPasswordReset?.Active != null && (bool)userPasswordReset.Active)
            {
                //Get the new use
                var user = await this.user.By_Id(newUserAccount.Id);
                if (user != null)
                {
                    //Init the user settings
                    user.ConfigurationSettings ??= new Model.UserInstance.Configuration();
                    if (user.ConfigurationSettings.Account is null)
                    {
                        user.ConfigurationSettings.Account = new Model.UserInstance.Account();
                    }
                    if (user.ConfigurationSettings.Account.Google is null)
                    {
                        user.ConfigurationSettings.Account.Google = new Model.UserInstance.Google();
                    }
                    if (user.ConfigurationSettings.Account.Microsoft is null)
                    {
                        user.ConfigurationSettings.Account.Microsoft = new Model.UserInstance.Microsoft();
                    }
                    if (user.ConfigurationSettings.Account.Forms is null)
                    {
                        user.ConfigurationSettings.Account.Forms = new Model.UserInstance.Forms();
                    }


                    user.ConfigurationSettings.Account.FailedAttempts = 0;
                    user.ConfigurationSettings.Account.Google.EmailVerified = false;

                    if (newUserAccount.UserId != null)
                    {
                        if (newUserAccount.UserId.Length > 0)
                        {
                            user.ConfigurationSettings.Account.Google.EmailVerified = true;
                            user.ConfigurationSettings.Account.Google.Email = newUserAccount.Email;
                            user.ConfigurationSettings.Account.Google.UserId = newUserAccount.UserId;
                        }
                    }
                    user.ConfigurationSettings.Account.Microsoft.EmailVerified = false;
                    if (newUserAccount.TID != null && newUserAccount.OID != null)
                    {
                        if (newUserAccount.TID.Length > 0 && newUserAccount.OID.Length > 0)
                        {
                            user.ConfigurationSettings.Account.Microsoft.TID = newUserAccount.TID;
                            user.ConfigurationSettings.Account.Microsoft.OID = newUserAccount.OID;
                            user.ConfigurationSettings.Account.Microsoft.EmailVerified = true;
                        }
                    }

                    user.ConfigurationSettings.Account.Forms.AccountVerified = false;
                    if (newUserAccount.Password != null)
                    {
                        if (newUserAccount.Password.Length > 0)
                        {
                            user.ConfigurationSettings.Account.Forms.AccountVerified = true;
                            user.ConfigurationSettings.Account.Forms.PasswordExpired = false;
                            user.ConfigurationSettings.Account.Forms.Password = BCrypt.Net.BCrypt.HashPassword(newUserAccount.Password);
                        }
                    }
                    //Set the user status
                    user.User_Status_Id = (int)Model.User_StatusList.Active;
                    user.Serialize();
                    new_User_Account_Result.Object = await this.user.Save(user);
                    
                    userPasswordReset.Active = false;
                    await user_Password_Reset.Save(userPasswordReset);

                    application_Message = await this.application_Message.New_User___Save();                        
                    new_User_Account_Result.Valid = true;
                }
            }
            application_Message ??= await this.application_Message.New_User___Generic();

            new_User_Account_Result.Message = application_Message.Message;

            return new_User_Account_Result;
        }

    }
}
