using BusinessObjectLayer.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Model;

namespace BusinessObjectLayer.Login
{
    public class PasswordReset : IPasswordReset
    {
        private readonly DataAccessLayer.IUser user; // Dependency for user-related operations
        private readonly DataAccessLayer.IApplication_Email application_Email; // Dependency for application email-related operations
        private readonly IApplication_Message application_Message; // Dependency for application message-related operations
        private readonly IUserToken userToken; // Dependency for JWT token generation and validation
        private readonly IEmailSender emailSender; // Dependency for sending emails
        private readonly DataAccessLayer.IConfiguration configuration; // Dependency for retrieving configuration settings
        private readonly DataAccessLayer.IUser_Password_Reset user_Password_Reset; // Dependency for user password reset operations
        private readonly IHttpContextAccessor httpContextAccessor; // Dependency for accessing the current HTTP context
        private readonly UserManagement.IUser_Password_Validator user_Password_Validator; // Dependency for validating user passwords
        private readonly DataAccessLayer.IUser_Password user_Password; //Dependency for user password
        private readonly DataAccessLayer.IContact contact;
        private readonly ILogger<PasswordReset> logger;

        public PasswordReset(
            IHttpContextAccessor httpContextAccessor,
            DataAccessLayer.IUser user,
            DataAccessLayer.IApplication_Email application_Email,
            IUserToken userToken,
            IEmailSender emailSender,
            DataAccessLayer.IConfiguration configuration,
            IApplication_Message application_Message,
            DataAccessLayer.IUser_Password_Reset user_Password_Reset,
            UserManagement.IUser_Password_Validator user_Password_Validator,
            DataAccessLayer.IUser_Password user_Password,
            DataAccessLayer.IContact contact,
            ILogger<PasswordReset> logger
        )
        {
            this.user = user;
            this.application_Email = application_Email;
            this.userToken = userToken;
            this.emailSender = emailSender;
            this.configuration = configuration;
            this.application_Message = application_Message;
            this.user_Password_Reset = user_Password_Reset;
            this.httpContextAccessor = httpContextAccessor;
            this.user_Password_Validator = user_Password_Validator;
            this.user_Password = user_Password;
            this.contact = contact;
            this.logger = logger;
        }

        /// <summary>
        /// Validates a password reset token.
        /// </summary>
        /// <param name="token">The password reset token.</param>
        /// <returns>A UserToken object indicating the validity of the token.</returns>
        public async Task<Model.UserToken> InvalidateToken(string? token)
        {
            Model.UserToken userToken = new() { Valid = false };
            Model.Application_Message application_Message;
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
                                userPasswordReset.Active = false;
                                await user_Password_Reset.Save(userPasswordReset);

                                application_Message = await this.application_Message.Password_Reset___Invalidate();
                                userToken.Valid = true;
                                userToken.Message = application_Message.Message;
                            }
                        }
                    }
                }
            }
            if (!userToken.Valid)
            {
                application_Message = await this.application_Message.Password_Reset___Invalidate_Failed();
                userToken.Message = application_Message.Message;
            }

            return userToken;
        }

        /// <summary>
        /// Validates a password reset token.
        /// </summary>
        /// <param name="token">The password reset token.</param>
        /// <returns>A UserToken object indicating the validity of the token.</returns>
        public async Task<Model.UserToken> ValidateToken(string? token)
        {
            Model.UserToken userToken = new() { Valid = false };
            Model.Application_Message application_Message;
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
                                        case User_StatusList.Request_Pending:
                                        case User_StatusList.Active:
                                        case User_StatusList.Inactive:
                                        case User_StatusList.Locked_Out:
                                            var user_token = await this.userToken.GenerateToken(user);
                                            userToken.Expiration = user_token.expiration;
                                            httpContextAccessor.HttpContext?.Response.Headers.Append("Authorization", $"Bearer {user_token.token}");
                                            // Add the token to the response headers

                                            userToken.Valid = true;

                                            userPasswordReset.Active = false;
                                            await user_Password_Reset.Save(userPasswordReset);
                                            break;

                                        default:
                                            application_Message = await this.application_Message.Password_Reset___Invalid_User_Status();
                                            userToken.Valid = false;
                                            userToken.Message = application_Message.Message;
                                            break;
                                    }
                                }
                                else
                                {
                                    application_Message = await this.application_Message.Password_Reset___Invalid_Token();
                                    userToken.Valid = false;
                                    userToken.Message = application_Message.Message;
                                }
                            }
                            else
                            {
                                application_Message = await this.application_Message.Password_Reset___Invalid_Token();
                                userToken.Valid = false;
                                userToken.Message = application_Message.Message;
                            }
                        }
                        else
                        {
                            application_Message = await this.application_Message.Password_Reset___Invalid_Token();
                            userToken.Valid = false;
                            userToken.Message = application_Message.Message;
                        }
                    }
                    else
                    {
                        application_Message = await this.application_Message.Password_Reset___Invalid_Token();
                        userToken.Valid = false;
                        userToken.Message = application_Message.Message;
                    }

                }
                else
                {
                    application_Message = await this.application_Message.Password_Reset___Invalid_Token();
                    userToken.Valid = false;
                    userToken.Message = application_Message.Message;
                }
            }

            return userToken;
        }

        /// <summary>
        /// Validates whether a password has been used before.
        /// </summary>
        /// <param name="token">The password reset token.</param>
        /// <param name="password">The new password.</param>
        /// <returns>True if the password has not been used before, false otherwise.</returns>
        public async Task<bool> Password_Used_Before(string? password)
        {
            var requestHeaders = this.httpContextAccessor?.HttpContext?.Request?.Headers;
            if (requestHeaders == null)
            {
                return true;
            }
            var bearer = requestHeaders.Authorization.Where((f) => f != null && f.Contains("Bearer")).FirstOrDefault();
            if (bearer == null)
            {
                return true;
            }

            string token = bearer["Bearer ".Length..];

            // Default to true if nothing is passed in
            if (token == null || password == null)
            {
                return true;
            }
            else
            {
                // Validate the token
                if (await this.userToken.ValidateToken(token))
                {
                    // Get the user from the token
                    var user = await this.userToken.GetUser(token);

                    if (user != null)
                    {
                        // Validate whether the password has been used recently
                        return await this.user_Password_Validator.Password_Used_Before(userId: user.Id, password: password);
                    }
                    else
                    {
                        return true;
                    }
                }
                else
                {
                    return true;
                }
            }
        }

        /// <summary>
        /// Initiates the password reset process for a given email address.
        /// </summary>
        /// <param name="account">The email address / user name associated with the user.</param>
        /// <returns>A UserToken object with a message indicating the status of the password reset process.</returns>
        public async Task<Model.UserToken> Reset(string? account)
        {
            //Holds the user token default to invalid
            Model.UserToken user_token = new() { Valid = false };
            //Holds the application message
            Model.Application_Message application_Message = new()
            {
                Message = ""
            };

            try
            {
                if (account != null)
                {
                    //Get the user
                    var user = await GetUser(account);
                    if (user?.Id != null)
                    {
                        //Ensure the account has settings
                        if (user.ConfigurationSettings != null && user.ConfigurationSettings.Account != null && user.User_Status_Id != null)
                        {
                            //Get the users contact information
                            var contact = await this.contact.By_User_Id(user.Id);
                            //Check if the user name or email match what is in the database
                            if (user.ConfigurationSettings.Account.Forms?.UserName?.ToLower() == account || contact?.Email?.ToLower() == account)
                            {
                                // Handle based on the user's status
                                user_token = await HandleUserStatus(user, contact.Email);
                            }
                            else if (user.ConfigurationSettings.Account.Microsoft?.Email == account)
                            {
                                //The user is associated with only a Microsoft account
                                application_Message = await this.application_Message.Forgot_Password___Microsoft_Account(account);
                                //Set the message
                                user_token.Message = application_Message.Message;
                            }
                            else if (user.ConfigurationSettings.Account.Google?.Email == account)
                            {
                                //The user is associated with only a Google account
                                application_Message = await this.application_Message.Forgot_Password___Google_Account(account);
                                //Set the message
                                user_token.Message = application_Message.Message;
                            }
                        }
                        else
                        {
                            logger.LogWarning($"Invalid account configuration or status for user: {user.Id}");
                        }
                    }
                    else
                    {
                        logger.LogWarning($"User not found for account: {account}");
                    }
                }
                else
                {
                    logger.LogWarning("Account information is required.");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred during password reset process for account: {Account}", account);
            }

            //If no message has been generated the generate a generic error message
            if ((application_Message == null || application_Message.Message == "") && !user_token.Valid)
            {
                //Generic message
                application_Message = await this.application_Message.Login_Screen_Generic();
                //Set the message
                user_token.Message = application_Message.Message;
            }
            //Return the results
            return user_token;
        }

        /// <summary>
        /// Handles the user status and generates the appropriate response.
        /// </summary>
        /// <param name="user">The user object.</param>
        /// <param name="email">The user's email address.</param>
        /// <param name="account">The account information.</param>
        /// <returns>A UserToken object with the status of the password reset process.</returns>
        private async Task<Model.UserToken> HandleUserStatus(Model.User user, string? email)
        {
            Model.UserToken user_token = new() { Valid = false };
            Model.Application_Message application_Message = new();

            if (user.User_Status_Id != null)
            {
                //Determine action based on the users status
                switch ((Model.User_StatusList)user.User_Status_Id)
                {
                    case User_StatusList.Active:
                    case User_StatusList.Inactive:
                    case User_StatusList.Locked_Out:
                        //Generate the email
                        application_Message = await GenerateEmail(user.Id, email);
                        //Valid user and password resent
                        user_token.Valid = true;
                        break;

                    case Model.User_StatusList.Request_Pending:
                        // User status is Request_Pending
                        application_Message = await this.application_Message.Password_Reset___Pending();
                        break;

                    default:
                        // User status is not recognized, handle as generic case
                        application_Message = await this.application_Message.Password_Reset___Invalid_User_Status();
                        break;
                }
            }
            user_token.Message = application_Message.Message;
            return user_token;
        }

        public async Task<Model.UserToken> Update_Password(string new_password)
        {
            Model.UserToken user_token = new() { Valid = false };
            Model.Application_Message application_Message = new()
            {
                Message = ""
            };
            // Extract the bearer token
            var requestHeaders = this.httpContextAccessor?.HttpContext?.Request?.Headers;
            var responseHeaders = this.httpContextAccessor?.HttpContext?.Response?.Headers;
            if (requestHeaders == null || responseHeaders == null)
            {
                application_Message = await this.application_Message.Password_Reset___Failure();
                user_token.Message = application_Message.Message;
                return user_token;
            }
            //Get the token
            var bearer = requestHeaders.Authorization.Where((f) => f != null && f.Contains("Bearer")).FirstOrDefault();
            if (bearer == null)
            {
                application_Message = await this.application_Message.Password_Reset___Failure();
                user_token.Message = application_Message.Message;
                return user_token;
            }

            string token = bearer["Bearer ".Length..];

            if (token.Length > 0)
            {
                //Validate the token
                if (await this.userToken.ValidateToken(token))
                {
                    //Get the user
                    var user_token_model = await this.userToken.GetUser(token);
                    if (user_token_model != null)
                    {
                        //Get the user settings
                        var user_model = await this.user.By_Id(user_token_model.Id);
                        user_model.ConfigurationSettings ??= new Model.UserInstance.Configuration();
                        user_model.ConfigurationSettings.Account ??= new Model.UserInstance.Account();
                        user_model.ConfigurationSettings.Account.Forms ??= new Model.UserInstance.Forms();
                        //Update the password
                        user_model.ConfigurationSettings.Account.Forms.Password = BCrypt.Net.BCrypt.HashPassword(new_password);
                        user_model.ConfigurationSettings.Account.Forms.PasswordExpired = false;
                        user_model.ConfigurationSettings.Account.FailedAttempts = 0;
                        user_model.Serialize();
                        await user.Save(user_model);

                        Model.User_Password user_Password = new()
                        {
                            User_Id = user_model.Id,
                            Password = user_model.ConfigurationSettings.Account.Forms.Password,
                            Dateadded = DateTime.Now
                        };
                        //Save the password
                        await this.user_Password.Save(user_Password);
                        //Generate a new token for the user
                        var new_token = await userToken.GenerateToken(user_model);
                        user_token.Expiration = new_token.expiration;
                        responseHeaders.Authorization = $"Bearer {new_token.token}"; // Add the token to the response headers
                        user_token.Valid = true;
                        application_Message = await this.application_Message.Password_Reset___Success();
                    }
                }
            }
            if (!user_token.Valid)
            {
                application_Message = await this.application_Message.Password_Reset___Failure();
            }

            user_token.Message = application_Message.Message;
            return user_token;
        }

        private async Task Save_User_Password_Reset(int? userId, string token)
        {
            Model.User_Password_Reset user_Password_Reset = new()
            {
                Reset_Uid = token,
                User_Id = userId,
                Active = true,
                Date_Added = DateTime.Now,
                Date_Changed = null
            };

            await this.user_Password_Reset.Save(user_Password_Reset);
        }

        /// <summary>
        /// Generate a password reset email
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="email"></param>
        /// <returns></returns>
        private async Task<Model.Application_Message> GenerateEmail(int? userId, string? email)
        {
            Model.Application_Message application_Message = new();

            // Application message object

            var _configuration = await this.configuration.By_Id((int)Model.ConfigurationList.Password_Reset_Lifetime);

            if (_configuration != null && email != null && userId != null)
            {
                if (_configuration.Value != null)
                {
                    //Generate a token
                    var token = await this.userToken.GenerateToken((int)userId, int.Parse(_configuration.Value));

                    if (token.token != null)
                    {
                        var data = new
                        {
                            password = new
                            {
                                email,
                                token = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(token.token))
                            }
                        };
                        //Save the token
                        await Save_User_Password_Reset(userId, token.token);
                        //Generate the message
                        var message = await this.application_Email.Generate((int)Application_EmailList.Forgot_Password_Generate, Newtonsoft.Json.JsonConvert.SerializeObject(data));

                        if (message != null)
                        {
                            if (message.Subject != null && message.Message != null)
                            {
                                //Get the contact info
                                var contact = await this.contact.By_User_Id(userId);
                                if (contact != null)
                                {
                                    //Generate the email and send it
                                    IList<EmailAddress> to =
                                    [
                                        new EmailAddress()
                                        {
                                            Email = email,
                                            Name = contact.First + " " + contact.Last
                                        },
                                    ];
                                    if (await this.emailSender.SendEmail(to, message.Subject, message.Message))
                                    {
                                        application_Message = await this.application_Message.Forgot_Password___Email_Sent(email);
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return application_Message;
        }

        /// <summary>
        /// Get the user by email
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        private async Task<Model.User> GetUser(string? userName)
        {
            return await this.user.By_Email(userName); // Retrieve the user object by email
        }
    }
}