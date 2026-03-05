using BusinessObjectLayer.Security; // Importing necessary namespaces
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Model;

namespace BusinessObjectLayer.Login
{
    public class Google : IGoogle
    {
        // Dependencies for various operations
        private readonly DataAccessLayer.IUser user; // Dependency for user-related operations
        private readonly IApplication_Message application_Message; // Dependency for application message generation
        private readonly IHttpContextAccessor httpContextAccessor; // Accessor for HttpContext
        private readonly IUserToken userToken; // JWT handler for token generation
        private readonly ILogging logging; // Dependency for logging operations
        private readonly ILogger<Google> logger; // Logger for logging messages and errors

        // Constructor for injecting dependencies
        public Google(DataAccessLayer.IUser user,
            IApplication_Message application_Message,
            IHttpContextAccessor httpContextAccessor,
            IUserToken userToken,
            ILogging logging,
            ILogger<Google> logger)
        {
            this.user = user;
            this.application_Message = application_Message;
            this.httpContextAccessor = httpContextAccessor;
            this.userToken = userToken;
            this.logging = logging;
            this.logger = logger;
        }

        /// <summary>
        /// Validate the user with Google account and return the token in the header
        /// </summary>
        /// <param name="login"></param>
        /// <returns></returns>
        public async Task<Model.UserToken> Validate(Model.Google_Login login)
        {
            try
            {
                Model.UserToken userToken = new(); // Initializing a new UserToken object
                Model.Application_Message message; // Variable to store application messages

                // Check if login credentials are null or empty
                if (login.UserId == null || login.Email == null || login.UserId == "" || login.Email == "")
                {
                    message = await this.application_Message.Login_Screen_User_Does_Not_Exists(userName: login.Email); // Get error message for missing user
                    userToken.Message = message.Message; // Set the error message in userToken
                }
                else
                {
                    var user = await GetUser(userId: login.UserId, email: login.Email); // Retrieve user by UserId and Email
                    if (user != null)
                    {
                        if (user.Id == null)
                        {
                            message = await this.application_Message.Login_Screen_User_Does_Not_Exists(userName: login.Email); // Get error message if user ID is null
                            userToken.Message = message.Message; // Set the error message in userToken
                        }
                        else
                        {
                            userToken = await Validate(user: user, email: login.Email, userId: login.UserId); // Validate the retrieved user
                        }
                    }
                    else
                    {
                        message = await this.application_Message.Login_Screen_User_Does_Not_Exists(userName: login.Email); // Get error message if user is not found
                        userToken.Message = message.Message; // Set the error message in userToken
                    }
                }

                return userToken; // Return the userToken object
            }
            catch (Exception ex)
            {
                // Log the exception and return a default UserToken object with an error message
                logger.LogError(ex, "An error occurred while validating Google user.");
                return new Model.UserToken { Valid = false, Message = "An error occurred while validating Google user." };
            }
        }

        /// <summary>
        /// Validate the user
        /// </summary>
        /// <param name="user"></param>
        /// <param name="email"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        private async Task<Model.UserToken> Validate(Model.User user, string email, string userId)
        {
            try
            {
                Model.UserToken userToken = new(); // Initializing a new UserToken object
                Model.Application_Message application_Message = new() { Message = "" }; // Initializing a new Application_Message object

                // Check if user, configuration settings, account, and user status are not null
                if (user != null)
                {
                    if (user.ConfigurationSettings != null && user.ConfigurationSettings.Account != null && user.User_Status_Id != null)
                    {
                        // Check user status and handle accordingly
                        switch ((Model.User_StatusList)user.User_Status_Id)
                        {
                            case User_StatusList.Active:
                                userToken = await ValidateUser(user: user, userName: email, userId: userId); // Validate active user
                                break;
                            case User_StatusList.Disabled:
                                application_Message = await this.application_Message.Login_Screen_User_Status_Disabled(userName: email); // Get message for disabled status
                                break;
                            case User_StatusList.Inactive:
                                application_Message = await this.application_Message.Login_Screen_User_Status_Inactive(userName: email); // Get message for inactive status
                                break;
                            case User_StatusList.Locked_Out:
                                application_Message = await this.application_Message.Login_Screen_User_Status_Locked_Out(userName: email); // Get message for locked out status
                                break;
                            case Model.User_StatusList.Request_Pending:
                                application_Message = await this.application_Message.Login_Screen_User_Status_Request_Pending(userName: email); // Get message for request pending status
                                break;
                            default:
                                application_Message = await this.application_Message.Login_Screen_Generic(); // Get generic message
                                break;
                        }
                    }
                }

                // Set a generic message if no specific status message is set
                if (!userToken.Valid && application_Message.Message == "")
                {
                    application_Message = await this.application_Message.Login_Screen_Generic();
                }

                userToken.Message = application_Message.Message; // Set the message in userToken

                return userToken; // Return the userToken object
            }
            catch (Exception ex)
            {
                // Log the exception and return a default UserToken object with an error message
                logger.LogError(ex, "An error occurred while validating Google user.");
                return new Model.UserToken { Valid = false, Message = "An error occurred while validating Google user." };
            }
        }

        /// <summary>
        /// Get the user
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="email"></param>
        /// <returns></returns>
        private async Task<Model.User?> GetUser(string userId, string email)
        {
            try
            {
                return await this.user.By_UserId_Email(userId: userId, email: email); // Retrieve user by UserId and Email
            }
            catch (Exception ex)
            {
                // Log the exception and return null
                logger.LogError(ex, "An error occurred while getting Google user.");
                return null;
            }
        }

        /// <summary>
        /// Validate the user account
        /// </summary>
        /// <param name="user"></param>
        /// <param name="userName"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        private async Task<Model.UserToken> ValidateUser(Model.User user, string userName, string userId)
        {
            try
            {
                Model.UserToken userToken = new(); // Initializing a new UserToken object
                Model.Application_Message application_Message = new(); // Initializing a new Application_Message object

                // Check if user is active and has valid configuration settings
                if (user != null && user.User_Status_Id != null && (Model.User_StatusList)user.User_Status_Id == User_StatusList.Active)
                {
                    if (user.ConfigurationSettings != null && user.ConfigurationSettings.Account != null && user.ConfigurationSettings.Account.Google != null && user.ConfigurationSettings.Account.Google.Email != null && (user.ConfigurationSettings.Account.Google.Email == userName))
                    {
                        var valid = (user.ConfigurationSettings.Account.Google.Email == userName && user.ConfigurationSettings.Account.Google.UserId == userId); // Validate Google account details
                        userToken.Valid = valid; // Set validity status in userToken
                        if (valid)
                        {
                            // Reset failed attempts if any.
                            if (user.ConfigurationSettings.Account.FailedAttempts > 0)
                            {
                                user.ConfigurationSettings.Account.FailedAttempts = 0;
                                user.Serialize();
                                await this.user.Save(__data: user); // Save user data
                            }

                            // Generate a JWT token for the user.
                            var token = await this.userToken.GenerateToken(user: user);
                            userToken.Expiration = token.expiration; // Set token expiration in userToken

                            // Add the token to the response headers.
                            var responseHeaders = this.httpContextAccessor?.HttpContext?.Response?.Headers;
                            if (responseHeaders != null)
                            {
                                responseHeaders.Authorization = $"Bearer {token.token}"; // Set Authorization header
                            }
                        }
                        else
                        {
                            application_Message = await this.logging.Record_Failed_Attempt(user: user, email: userName); // Log failed attempt
                        }
                        await this.logging.Record_LogIn_Attempt(valid: valid, userName: userName, password: $"Email {userName} UserId {userId}", userId: user.Id); // Log login attempt
                    }
                }
                userToken.Message = application_Message.Message; // Set the message in userToken
                return userToken; // Return the userToken object
            }
            catch (Exception ex)
            {
                // Log the exception and return a default UserToken object with an error message
                logger.LogError(ex, "An error occurred while validating Google user.");
                return new Model.UserToken { Valid = false, Message = "An error occurred while validating Google user." };
            }
        }
    }
}
