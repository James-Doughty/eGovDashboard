using BusinessObjectLayer.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Model;
using System.Text;

namespace BusinessObjectLayer.Login
{
    public class Forms(DataAccessLayer.IUser user,
        IApplication_Message application_Message,
        ILogging logging,
        IHttpContextAccessor httpContextAccessor,
        IUserToken userToken,
        DataAccessLayer.IContact contact,
        ILogger<Forms> logger) : IForms
    {
        private readonly DataAccessLayer.IUser user = user; // Dependency for user-related operations
        private readonly IApplication_Message application_Message = application_Message; // Dependency for application message generation
        private readonly ILogging logging = logging; // Dependency for user login-related operations
        private readonly IHttpContextAccessor httpContextAccessor = httpContextAccessor; // Accessor for HttpContext
        private readonly IUserToken userToken = userToken; // JWT handler for token generation
        private readonly DataAccessLayer.IContact contact = contact; // JWT handler for token generation
        private readonly ILogger<Forms> logger = logger; // Add logger

        /// <summary>
        /// Validate the user credentials
        /// </summary>
        /// <param name="login"></param>
        /// <returns></returns>
        public async Task<Model.UserToken> Validate(Model.Forms_Login login)
        {
            try
            {
                Model.UserToken userToken = new();
                Model.Application_Message message;

                if (login != null)
                {
                    if (login.UserName == null || login.Password == null || login.UserName == "" || login.Password == "")
                    {
                        message = await application_Message.Login_Screen_User_Does_Not_Exists(userName: login.UserName);
                        userToken.Message = message.Message;
                    }
                    else
                    {
                        //Get the user
                        var user = await GetUser(userName: login.UserName);
                        //Check if the user is valid
                        if (user != null)
                        {
                            //Check if the user id is valid
                            if (user.Id == null)
                            {
                                message = await application_Message.Login_Screen_User_Does_Not_Exists(userName: login.UserName);
                                userToken.Message = message.Message;
                            }
                            else
                            {
                                //Generate the user token
                                userToken = await Validate(user: user, userName: login.UserName, password: login.Password);
                            }
                        }
                        else
                        {
                            //Get the error message
                            message = await application_Message.Login_Screen_User_Does_Not_Exists(userName: login.UserName);
                            //Set the return message
                            userToken.Message = message.Message;
                        }
                    }
                }
                else
                {
                    //Get the error message
                    message = await application_Message.Login_Screen_Generic();
                    //Set the return message
                    userToken.Message = message.Message;
                }
                //Return the user token
                return userToken;
            }
            catch (Exception ex)
            {
                // Log the exception and return a default UserToken object with an error message
                logger.LogError(ex, "An error occurred while validating user.");
                //Return a error
                return new Model.UserToken { Valid = false, Message = "An error occurred while validating user." };
            }
        }

        /// <summary>
        /// Validate the user credentials
        /// </summary>
        /// <param name="user"></param>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        private async Task<Model.UserToken> Validate(Model.User user, string userName, string password)
        {
            Model.UserToken userToken = new(); // UserToken object to hold the result
            Model.Application_Message application_Message = new()
            {
                Message = ""
            }; // Application message object
            //Make sure user exists
            if (user != null)
            {
                //Make sure user has a configuration
                if (user.ConfigurationSettings != null)
                {
                    //Make sure user has an account
                    if (user.ConfigurationSettings.Account != null)
                    {
                        //Make sure user has a status
                        if (user.User_Status_Id != null)
                        {
                            switch ((Model.User_StatusList)user.User_Status_Id)
                            {
                                case User_StatusList.Active:
                                    // User status is Active, validate the user
                                    userToken = await ValidateUser(user: user, userName: userName, password: password);
                                    application_Message.Message = userToken.Message;
                                    break;
                                case User_StatusList.Disabled:
                                    // User status is Disabled
                                    application_Message = await this.application_Message.Login_Screen_User_Status_Disabled(userName: userName);
                                    break;
                                case User_StatusList.Inactive:
                                    // User status is Inactive
                                    application_Message = await this.application_Message.Login_Screen_User_Status_Inactive(userName: userName);
                                    break;
                                case User_StatusList.Locked_Out:
                                    // User status is Locked_Out
                                    application_Message = await this.application_Message.Login_Screen_User_Status_Locked_Out(userName: userName);
                                    break;
                                case Model.User_StatusList.Request_Pending:
                                    // User status is Request_Pending
                                    application_Message = await this.application_Message.Login_Screen_User_Status_Request_Pending(userName: userName);
                                    break;
                                default:
                                    // User status is not recognized, handle as generic case
                                    application_Message = await this.application_Message.Login_Screen_Generic();
                                    break;
                            }
                        }
                    }
                }
            }
            //Fail safe
            if (!userToken.Valid && application_Message.Message == "")
            {
                // User status is not recognized, handle as generic case
                application_Message = await this.application_Message.Login_Screen_Generic();
            }
            userToken.Message = application_Message.Message; // Set the message in the userToken object

            return userToken; // Return the userToken object
        }

        /// <summary>
        /// Get the user by their username/email
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        private async Task<Model.User?> GetUser(string userName)
        {
            try
            {
                //Get by user name
                var user = await this.user.By_UserName(userName: userName);
                //Get by email if cannot be gotten by user name
                if (user.Id == null)
                {
                    user = await this.user.By_Email(email: userName);
                }
                return user;
            }
            catch (Exception ex)
            {
                // Log the exception and return null
                logger.LogError(ex, "An error occurred while getting user.");
                return null;
            }
        }

        /// <summary>
        /// Validate the user and generate the token
        /// </summary>
        /// <param name="user"></param>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        private async Task<Model.UserToken> ValidateUser(Model.User user, string userName, string password)
        {
            try
            {
                Model.UserToken userToken = new();
                Model.Application_Message application_Message = new();
                //Ensure this is a valid active user
                if (user != null && user.User_Status_Id != null && (Model.User_StatusList)user.User_Status_Id == User_StatusList.Active)
                {
                    //Get the contact info
                    var _contact = await this.contact.By_User_Id(user_Id: user.Id);
                    //ensure the username passed in matches the username/email
                    if (user.ConfigurationSettings != null && user.ConfigurationSettings.Account != null && user.ConfigurationSettings.Account.Forms != null && user.ConfigurationSettings.Account.Forms.UserName != null && (user.ConfigurationSettings.Account.Forms.UserName.Equals(userName, StringComparison.OrdinalIgnoreCase) || (_contact?.Email?.ToLower()!).Equals(userName, StringComparison.CurrentCultureIgnoreCase)))
                    {
                        string? _password;
                        bool valid;

                        try
                        {
                            //See if the passwords match
                            valid = BCrypt.Net.BCrypt.Verify(text: password, hash: user.ConfigurationSettings.Account.Forms.Password);
                        }
                        catch
                        {
                            valid = false;
                        }

                        //See if the password is from the old system
                        //If it matches there the re-encrpty the password with BCrypt
                        if (!valid)
                        {
                            try
                            {
                                // Hash the user input password
                                byte[] hashedPasswordBytes = EncryptData(password);
                                //See if the password match the old password
                                valid = System.Convert.ToBase64String(hashedPasswordBytes) == user.ConfigurationSettings.Account.Forms.Password;
                                if (valid)
                                {
                                    //Re-encrypt the password with the new hash
                                    user.ConfigurationSettings.Account.Forms.Password = BCrypt.Net.BCrypt.HashPassword(inputKey: password);
                                    //Serialize the json
                                    user.Serialize();
                                    //Save the user
                                    await this.user.Save(__data: user);
                                }
                            }
                            catch
                            {
                                valid = false;
                            }
                        }

                        //Set the valid
                        userToken.Valid = valid;
                        if (valid)
                        {
                            //If valid the see if the attempts failed before
                            if (user.ConfigurationSettings.Account.FailedAttempts > 0)
                            {
                                //Reset the failed attempts
                                user.ConfigurationSettings.Account.FailedAttempts = 0;
                                //Serialize the json
                                user.Serialize();
                                //Save the user
                                await this.user.Save(__data: user);
                            }
                            //Get the password
                            _password = user.ConfigurationSettings.Account.Forms.Password;
                            //Generate the token
                            var token = await this.userToken.GenerateToken(user: user);
                            //Get the token expiration
                            userToken.Expiration = token.expiration;
                            // Add the token to the response headers.
                            var responseHeaders = this.httpContextAccessor?.HttpContext?.Response?.Headers;
                            if (responseHeaders != null)
                            {
                                //Set the token in the header
                                responseHeaders.Authorization = $"Bearer {token.token}";
                            }
                        }
                        else
                        {
                            //Record the failed attempt
                            application_Message = await this.logging.Record_Failed_Attempt(user: user, email: userName);
                            //Hash the password the user entered
                            _password = BCrypt.Net.BCrypt.HashPassword(inputKey: password);
                        }
                        //Record the password attempt and the results
                        await this.logging.Record_LogIn_Attempt(valid: valid, userName: userName, password: _password, user.Id);
                    }
                }
                //Set thw user message
                userToken.Message = application_Message.Message;
                //Return the user token
                return userToken;
            }
            catch (Exception ex)
            {
                // Log the exception and return a default UserToken object with an error message
                logger.LogError(ex, "An error occurred while validating user.");
                return new Model.UserToken { Valid = false, Message = "An error occurred while validating user." };
            }
        }

        private static Byte[] EncryptData(string Data)
        {
            //The array of bytes that will contain the encrypted value of strPlainText
            Byte[] hashedDataBytes;
            //'The encoder class used to convert strPlainText to an array of bytes
            UTF8Encoding encoder = new();

            //Create an instance of the MD5CryptoServiceProvider class
            var md5Hasher = new System.Security.Cryptography.MD5CryptoServiceProvider();

            //Call ComputeHash, passing in the plain-text string as an array of bytes
            //The return value is the encrypted value, as an array of bytes
            hashedDataBytes = md5Hasher.ComputeHash(encoder.GetBytes(Data));

            return hashedDataBytes;
        }
    }
}



















//try
//{
//    if (!valid) {
//        try
//        {
//            // Hash the user input password
//            byte[] hashedPasswordBytes = EncryptData(password);
//            //See if the password match the old password
//            valid = System.Convert.ToBase64String(hashedPasswordBytes) == user.ConfigurationSettings.Account.Forms.Password;
//            if (valid)
//            {
//                //Re-encrypt the password with the new hash
//                user.ConfigurationSettings.Account.Forms.Password = BCrypt.Net.BCrypt.HashPassword(inputKey: password);
//                //Serialize the json
//                user.Serialize();
//                //Save the user
//                await this.user.Save(__data: user);
//            }
//        }
//        catch
//        {
//            valid = false;
//        }
//    }
//}
//catch
//{
//    try
//    {
//        // Hash the user input password
//        byte[] hashedPasswordBytes = EncryptData(password);
//        //See if the password match the old password
//        valid = System.Convert.ToBase64String(hashedPasswordBytes) == user.ConfigurationSettings.Account.Forms.Password;
//        if (valid)
//        {
//            //Re-encrypt the password with the new hash
//            user.ConfigurationSettings.Account.Forms.Password = BCrypt.Net.BCrypt.HashPassword(inputKey: password);
//            //Serialize the json
//            user.Serialize();
//            //Save the user
//            await this.user.Save(__data: user);
//        }
//    }
//    catch
//    {
//        valid = false;
//    }
//}