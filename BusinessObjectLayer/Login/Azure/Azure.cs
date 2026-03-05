using BusinessObjectLayer.Security;
using BusinessObjectLayer.Security.JWT;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Model;

namespace BusinessObjectLayer.Login
{
    public class Azure : IAzure
    {
        private readonly DataAccessLayer.IUser user; // Dependency for user-related operations
        private readonly IApplication_Message application_Message; // Dependency for application message generation
        private readonly IHttpContextAccessor httpContextAccessor; // Accessor for HttpContext
        private readonly IUserToken userToken; // JWT handler for token generation
        private readonly ILogging logging;
        private readonly ITokenParser tokenParser;
        private readonly ILogger<Azure> logger; // Add logger

        public Azure(DataAccessLayer.IUser user,
            IApplication_Message application_Message,
            IHttpContextAccessor httpContextAccessor,
            IUserToken userToken,
            ILogging logging,
            ITokenParser tokenParser,
            ILogger<Azure> logger)
        {

            this.user = user;
            this.application_Message = application_Message;
            this.httpContextAccessor = httpContextAccessor;
            this.userToken = userToken;
            this.logging = logging;
            this.tokenParser = tokenParser;
            this.logger = logger;
        }

        /// <summary>
        /// Validate the user credentials
        /// </summary>
        /// <returns>UserToken object indicating the validation result</returns>
        public async Task<Model.UserToken> Validate()
        {
            try
            {
                // Initialize a UserToken object with Valid set to false.
                Model.UserToken userToken = new() { Valid = false };

                // Get the request headers from the HTTP context.
                var requestHeaders = this.httpContextAccessor?.HttpContext?.Request?.Headers;
                if (requestHeaders == null)
                {
                    // Generate a generic login message if the Bearer token is missing.
                    var message = await this.application_Message.Login_Screen_Generic();
                    userToken.Message = message.Message;
                    return userToken;
                }

                // Extract the Bearer token from the Authorization header.
                var bearer = requestHeaders.Authorization.FirstOrDefault(f => f?.StartsWith("Bearer ") == true);
                if (bearer == null)
                {
                    // Generate a generic login message if the Bearer token is missing.
                    var message = await this.application_Message.Login_Screen_Generic();
                    userToken.Message = message.Message;
                    return userToken;
                }

                // Remove "Bearer " prefix from the token.
                string token = bearer["Bearer ".Length..];

                // Log the received Bearer token.
                logger.LogInformation($"Bearer token received {bearer}");
                // Parse the token to get the login information.
                var login = await this.tokenParser.ParseAzure(token);

                // Check if the OID or TID is null or empty.
                if (string.IsNullOrEmpty(login.OID) || string.IsNullOrEmpty(login.TID) || string.IsNullOrEmpty(login.Email))
                {
                    // Generate a message indicating the user does not exist.
                    var message = await this.application_Message.Login_Screen_User_Does_Not_Exists(userName: login.Email);
                    userToken.Message = message.Message;
                }
                else
                {
                    // Get the user by OID, TID, and email.
                    var user = await GetUser(OID: login.OID, TID: login.TID, email: login.Email);
                    if (user != null)
                    {
                        if (user.Id == null)
                        {
                            // Generate a message indicating the user does not exist.
                            var message = await this.application_Message.Login_Screen_User_Does_Not_Exists(userName: login.Email);
                            userToken.Message = message.Message;
                        }
                        else
                        {
                            // Validate the user and set the user token.
                            userToken = await Validate(user: user, email: login.Email, OID: login.OID, TID: login.TID);
                        }
                    }
                    else
                    {
                        // Generate a message indicating the user does not exist.
                        var message = await this.application_Message.Login_Screen_User_Does_Not_Exists(userName: login.Email);
                        userToken.Message = message.Message;
                    }
                }

                // Return the user token.
                return userToken;
            }
            catch (Exception ex)
            {
                // Log any exceptions that occur during validation.
                logger.LogError(ex, "An error occurred while validating user.");
                return new Model.UserToken { Valid = false, Message = "An error occurred while validating user." };
            }
        }

        /// <summary>
        /// Validate the user in the database for Microsoft account with the corresponding
        /// username, OID and TID
        /// </summary>
        /// <param name="user">User object</param>
        /// <param name="email">User email</param>
        /// <param name="OID">Object ID</param>
        /// <param name="TID">Tenant ID</param>
        /// <returns>UserToken object indicating the validation result</returns>
        private async Task<Model.UserToken> Validate(Model.User user, string? email, string OID, string TID)
        {
            try
            {
                // Initialize UserToken and Application_Message objects.
                Model.UserToken userToken = new();
                Model.Application_Message application_Message = new() { Message = "" };

                // Check if the user's configuration settings and account are not null.
                if (user.ConfigurationSettings?.Account != null && user.User_Status_Id != null && email != null)
                {
                    // Validate user status and generate appropriate messages.
                    switch ((Model.User_StatusList)user.User_Status_Id)
                    {
                        case User_StatusList.Active:
                            userToken = await ValidateUser(user: user, email: email, OID: OID, TID: TID);
                            break;
                        case User_StatusList.Disabled:
                            application_Message = await this.application_Message.Login_Screen_User_Status_Disabled(userName: email);
                            break;
                        case User_StatusList.Inactive:
                            application_Message = await this.application_Message.Login_Screen_User_Status_Inactive(userName: email);
                            break;
                        case User_StatusList.Locked_Out:
                            application_Message = await this.application_Message.Login_Screen_User_Status_Locked_Out(userName: email);
                            break;
                        case Model.User_StatusList.Request_Pending:
                            application_Message = await this.application_Message.Login_Screen_User_Status_Request_Pending(userName: email);
                            break;
                        default:
                            application_Message = await this.application_Message.Login_Screen_Generic();
                            break;
                    }
                }

                // If user token is invalid and no message was set, generate a generic message.
                if (!userToken.Valid && string.IsNullOrEmpty(application_Message.Message))
                {
                    application_Message = await this.application_Message.Login_Screen_Generic();
                }

                // Set the message in the user token and return it.
                userToken.Message = application_Message.Message;
                return userToken;
            }
            catch (Exception ex)
            {
                // Log any exceptions that occur during validation.
                logger.LogError(ex, "An error occurred while validating user.");
                return new Model.UserToken { Valid = false, Message = "An error occurred while validating user." };
            }
        }

        /// <summary>
        /// Get the user by the OID, TID and email
        /// </summary>
        /// <param name="OID">Object ID</param>
        /// <param name="TID">Tenant ID</param>
        /// <param name="email">User email</param>
        /// <returns>User object if found, null otherwise</returns>
        private async Task<Model.User?> GetUser(string OID, string TID, string email)
        {
            try
            {
                // Retrieve and return the user by OID, TID, and email.
                return await this.user.By_OID_TID_Email(oid: OID, tid: TID, email: email);
            }
            catch (Exception ex)
            {
                // Log any exceptions that occur while getting the user.
                logger.LogError(ex, "An error occurred while getting user.");
                return null;
            }
        }

        /// <summary>
        /// Validate the user
        /// </summary>
        /// <param name="user">User object</param>
        /// <param name="email">User email</param>
        /// <param name="OID">Object ID</param>
        /// <param name="TID">Tenant ID</param>
        /// <returns>UserToken object indicating the validation result</returns>
        private async Task<Model.UserToken> ValidateUser(Model.User user, string? email, string OID, string TID)
        {
            try
            {
                // Initialize UserToken and Application_Message objects.
                Model.UserToken userToken = new();
                Model.Application_Message application_Message = new();

                // Check if the user's status is Active.
                if (user?.User_Status_Id != null && (Model.User_StatusList)user.User_Status_Id == User_StatusList.Active)
                {
                    // Validate the user's Microsoft account settings.
                    if (user.ConfigurationSettings != null && user.ConfigurationSettings.Account != null && user.ConfigurationSettings.Account.Microsoft != null && user.ConfigurationSettings.Account.Microsoft.Email != null && user.ConfigurationSettings.Account.Microsoft.Email == email)
                    {
                        var isValid = (user.ConfigurationSettings.Account.Microsoft.OID == OID && user.ConfigurationSettings.Account.Microsoft.TID == TID);
                        userToken.Valid = isValid;

                        if (isValid)
                        {
                            // Reset failed attempts if any.
                            if (user.ConfigurationSettings.Account.FailedAttempts > 0)
                            {
                                user.ConfigurationSettings.Account.FailedAttempts = 0;
                                user.Serialize();
                                await this.user.Save(__data: user);
                            }

                            // Generate a JWT token for the user.
                            var token = await this.userToken.GenerateToken(user: user);
                            userToken.Expiration = token.expiration;

                            // Add the token to the response headers.
                            var responseHeaders = this.httpContextAccessor?.HttpContext?.Response?.Headers;
                            if (responseHeaders != null)
                            {
                                responseHeaders.Authorization = $"Bearer {token.token}";
                            }
                        }
                        else
                        {
                            // Record a failed login attempt.
                            application_Message = await this.logging.Record_Failed_Attempt(user: user, email: user.ConfigurationSettings.Account.Microsoft.Email);
                        }

                        // Record the login attempt.
                        await this.logging.Record_LogIn_Attempt(valid: isValid, userName: email, password: $"OID {OID} TID {TID}", user.Id);
                    }
                }

                // Set the message in the user token and return it.
                userToken.Message = application_Message.Message;
                return userToken;
            }
            catch (Exception ex)
            {
                // Log any exceptions that occur during user validation.
                logger.LogError(ex, "An error occurred while validating user.");
                return new Model.UserToken { Valid = false, Message = "An error occurred while validating user." };
            }
        }
    }
}