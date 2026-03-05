using BusinessObjectLayer.Login;
using BusinessObjectLayer.Security;
using BusinessObjectLayer.UserAccount;
using DataAccessLayer;
using Microsoft.Extensions.Logging;
using Model;

namespace BusinessObjectLayer.UserManagement
{
    public class User_Account(IUserToken userToken,
        DataAccessLayer.IUser_Password_Reset user_Password_Reset,
        DataAccessLayer.IUser user,
        DataAccessLayer.IContact contact,
        DataAccessLayer.IConfiguration configuration,
        DataAccessLayer.IApplication_Email application_Email,
        IEmailSender emailSender,
        DataAccessLayer.IUser_Merchant user_Merchant,
        IUser_Terminal user_Terminal,
        IPasswordReset passwordReset,
        DataAccessLayer.IPassword_Expiration password_Expiration,
        DataAccessLayer.IUser_Password user_Password,
        IUser_Payload user_Payload,
        ILogger<User_Account> logger,
        IApplication_Message application_Message) : IUser_Account
    {
        private readonly DataAccessLayer.IUser user = user;
        private readonly DataAccessLayer.IContact contact = contact;
        private readonly IUserToken userToken = userToken; // Dependency for JWT token generation and validation
        private readonly DataAccessLayer.IApplication_Email application_Email = application_Email; // Dependency for application email-related operations
        private readonly DataAccessLayer.IConfiguration configuration = configuration;
        private readonly IEmailSender emailSender = emailSender; // Dependency for sending emails
        private readonly DataAccessLayer.IUser_Merchant user_Merchant = user_Merchant;
        private readonly IUser_Terminal user_Terminal = user_Terminal;
        private readonly DataAccessLayer.IUser_Password_Reset user_Password_Reset = user_Password_Reset;
        private readonly IPasswordReset passwordReset = passwordReset;
        private readonly DataAccessLayer.IPassword_Expiration password_Expiration = password_Expiration;
        private readonly DataAccessLayer.IUser_Password user_Password = user_Password;
        private readonly IUser_Payload user_Payload = user_Payload;
        private readonly ILogger<User_Account> logger = logger; // Add logger
        private readonly IApplication_Message application_Message = application_Message;

        /// <summary>
        /// Retrieves the current user account based on the token.
        /// </summary>
        /// <returns>The current user account or null if the user is not authenticated.</returns>
        public async Task<Model.User_Account?> Current()
        {
            try
            {
                // Retrieve the user based on the token
                var currentUser = await this.userToken.GetUser();

                // Check if the user is not authenticated
                if (currentUser == null)
                {
                    // User is not authenticated, log and return null
                    logger.LogInformation("Current user is not authenticated.");
                    return null;
                }

                // User is authenticated, retrieve the user account by ID
                return await RetrieveUserAccount(currentUser.Id);
            }
            catch (Exception ex)
            {
                // Log the exception
                logger.LogError(ex, "An error occurred while retrieving the current user account.");

                // Handle and rethrow the exception if necessary
                throw;
            }
        }

        /// <summary>
        /// Sign Up a new user for the system
        /// </summary>
        /// <param name="user_Account"></param>
        /// <returns></returns>
        public async Task<Model.Action_Result> Sign_Up(Model.User_Account user_Account)
        {
            // Initialize the action result
            Model.Action_Result action_Result = new();

            try
            {
                //See if the user currently exists in the system
                if (await Does_User_Exists(user_Account))
                {
                    action_Result.Valid = false;
                    //Display a error message
                    var message = await this.application_Message.Sign_Up_Account_Exists();
                    action_Result.Message = message.Message;
                    return action_Result;
                }

                logger.LogInformation("Starting user account save process.");
                //Get the default role
                var default_role = await this.configuration.Default_Role();

                // Check if the current user is valid and the user account email is provided
                if (user_Account.Email != null && default_role.Value != null)
                {
                    // Set default user status if not provided
                    user_Account.User_Status_Id ??= (int)User_StatusList.Request_Pending;
                    //Set the default role
                    user_Account.RoleId = int.Parse(default_role.Value);

                    // Save user details and retrieve the updated user
                    var user = await Save_User(user_Account: user_Account, user: null);

                    // Log user save
                    if (user.Id != null)
                    {
                        logger.LogInformation($"User details saved successfully. User ID: {user.Id}");
                    }
                    else
                    {
                        logger.LogError("Failed to save user details.");
                        action_Result.Valid = false;
                        action_Result.Message = "Failed to save user details.";
                        return action_Result;
                    }

                    // Update the user account ID with the saved user ID
                    user_Account.Id = user.Id;

                    // Log user account update
                    logger.LogInformation($"User account ID updated with the saved user ID: {user_Account.Id}");

                    // Update the action result with the saved user account
                    action_Result.Object = user_Account;

                    // Save contact details
                    await Save_Contact(user_Account: user_Account, user: user);

                    // Save merchant access details
                    await Save_Merchant(user_Account: user_Account, user: user);
                    //Email the admin
                    await Send_SignUp_Email(user_Account: user_Account);
                    //Set to valid
                    action_Result.Valid = true;
                    //Get the display message
                    var message = await this.application_Message.Sign_Up_Account_Created();
                    //Set the message to return 
                    action_Result.Message = message.Message;
                }
            }
            catch (Exception ex)
            {
                // Log exceptions and update the action result accordingly
                logger.LogError(ex, "An error occurred during the user account save process.");

                action_Result.Valid = false;
                action_Result.Message = ex.Message;
            }

            // Log the completion of the save process
            logger.LogInformation("User account save process completed.");

            // Return the action result
            return action_Result;
        }

        /// <summary>
        /// Get the user account by id
        /// </summary>
        /// <param name="user_Account"></param>
        /// <returns></returns>
        public async Task<Model.User_Account?> By_Id(Model.User_Account user_Account)
        {
            try
            {
                // Check if the user account ID is provided
                if (user_Account?.Id != null)
                {
                    // Retrieve and populate user details
                    await RetrieveUserDetails(user_Account);

                    // Retrieve and populate contact details
                    await RetrieveContactDetails(user_Account);

                    // Retrieve and populate user payload (merchant and terminal access details)
                    await RetrieveUserPayload(user_Account);
                }
                else
                {
                    // Log that user account ID is not provided
                    logger.LogWarning($"User account ID is not provided for retrieval.");
                }

                // Return the populated user account
                return user_Account;
            }
            catch (Exception ex)
            {
                // Log the exception
                logger.LogError(ex, $"An error occurred while retrieving and populating user details for user ID: {user_Account?.Id}");

                // Handle and rethrow the exception if necessary
                throw;
            }
        }


        /// <summary>
        /// Retrieves the user account by ID.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>The user account or null if retrieval fails.</returns>
        private async Task<Model.User_Account?> RetrieveUserAccount(int? userId)
        {
            try
            {
                // Retrieve and return the user account by ID
                return await this.By_Id(new Model.User_Account { Id = userId });
            }
            catch (Exception ex)
            {
                // Log the exception
                logger.LogError(ex, $"An error occurred while retrieving the user account for ID: {userId}");

                // Return null in case of failure
                return null;
            }
        }

        /// <summary>
        /// Method to retrieve and populate user details
        /// </summary>
        /// <param name="user_Account"></param>
        /// <returns></returns>
        private async Task RetrieveUserDetails(Model.User_Account user_Account)
        {
            logger.LogInformation($"Retrieving user details for user ID: {user_Account.Id}");

            // Retrieve user details by ID
            Model.User user_model = await this.user.By_Id(user_Account.Id);

            // Log user details retrieval
            if (user_model != null)
            {
                logger.LogInformation($"User details retrieved successfully for user ID: {user_Account.Id}");
            }
            else
            {
                logger.LogWarning($"User details not found for user ID: {user_Account.Id}");
            }

            // Populate user account details if user details are available
            if (user_model != null)
            {
                //Set the user status
                user_Account.User_Status_Id = user_model.User_Status_Id;
                //Set the user role
                user_Account.RoleId = user_model.Role_Id;
                //Set the user id
                user_Account.Id = user_model.Id;
                //Set the forms auth
                user_Account.Forms = user_model.ConfigurationSettings?.Account?.Forms;

                // Clear password for security reasons
                if (user_Account.Forms != null)
                {
                    user_Account.Forms.Password = "";
                }
                //Set the google auth
                user_Account.Google = user_model.ConfigurationSettings?.Account?.Google;
                //Set the Microsoft auth
                user_Account.Microsoft = user_model.ConfigurationSettings?.Account?.Microsoft;
            }
        }

        /// <summary>
        /// Method to retrieve and populate contact details
        /// </summary>
        /// <param name="user_Account"></param>
        /// <returns></returns>
        private async Task RetrieveContactDetails(Model.User_Account user_Account)
        {
            logger.LogInformation($"Retrieving contact details for user ID: {user_Account.Id}");

            // Retrieve contact details by user ID
            Model.Contact contact_model = await this.contact.By_User_Id(user_Account.Id);

            // Log contact details retrieval
            if (contact_model != null)
            {
                logger.LogInformation($"Contact details retrieved successfully for user ID: {user_Account.Id}");
            }
            else
            {
                logger.LogWarning($"Contact details not found for user ID: {user_Account.Id}");
            }

            // Populate contact details if available
            if (contact_model != null)
            {
                //Set the email
                user_Account.Email = contact_model.Email;
                //Set the last name
                user_Account.LastName = contact_model.Last;
                //Set the first name
                user_Account.FirstName = contact_model.First;
                //Set the contact type
                user_Account.ContactTypeId = contact_model.Contact_Type_Id;
                //Set the phone
                user_Account.Phone = contact_model.Phone;
            }
        }

        /// <summary>
        /// Method to retrieve and populate user payload (merchant and terminal access details)
        /// </summary>
        /// <param name="user_Account"></param>
        /// <returns></returns>
        private async Task RetrieveUserPayload(Model.User_Account user_Account)
        {
            logger.LogInformation($"Retrieving user payload for user ID: {user_Account.Id}");

            if (user_Account.Id != null)
            {
                // Retrieve user payload for additional details
                var user_Payload = await this.user_Payload.GetUser((int)user_Account.Id);

                // Log user payload retrieval
                if (user_Payload != null)
                {
                    logger.LogInformation($"User payload retrieved successfully for user ID: {user_Account.Id}");
                }
                else
                {
                    logger.LogWarning($"User payload not found for user ID: {user_Account.Id}");
                }

                // Populate merchant and terminal access details if user payload is available
                if (user_Payload != null)
                {
                    user_Account.Merchant_Terminal_Access = user_Payload.Merchant_Terminal_Access;
                }
            }
        }

        /// <summary>
        /// See if the user exists
        /// </summary>
        /// <param name="user_Account"></param>
        /// <returns></returns>
        private async Task<bool> Does_User_Exists(Model.User_Account user_Account)
        {
            //See if authenticating by google
            if (user_Account?.Google?.UserId != null && user_Account?.Google?.Email != null)
            {
                //See if the account exists
                var _user = await this.user.By_UserId_Email(user_Account.Google.UserId, user_Account?.Google?.Email);
                if (_user.Id != null)
                {
                    return true;
                }
            }
            //See if authenticating by Microsoft
            if (user_Account?.Microsoft?.Email != null && user_Account?.Microsoft?.TID != null && user_Account?.Microsoft?.OID != null)
            {
                //See if the account exists
                var _user = await this.user.By_OID_TID_Email(user_Account?.Microsoft?.OID, user_Account?.Microsoft?.TID, user_Account?.Microsoft?.Email);
                if (_user.Id != null)
                {
                    return true;
                }
            }
            //See if authenticating by forms
            if (user_Account?.Forms?.UserName != null)
            {
                //See if the account exists
                var _user = await this.user.By_UserName(user_Account?.Forms.UserName);
                if (_user.Id != null)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Update the users password
        /// </summary>
        /// <param name="password"></param>
        /// <returns></returns>
        public async Task<Model.Action_Result> Update_Password(string password)
        {
            var user_Account = await this.Current();
            if (user_Account?.Forms?.UserName != null)
            {
                user_Account.Forms.Password = password;
                return await this.Save(user_Account);
            }
            else
            {
                // Initialize the action result
                Model.Action_Result action_Result = new()
                {
                    Valid = false,
                    Message = "Failed to update user password."
                };

                return action_Result;
            }
        }

        /// <summary>
        /// Saves a user account, updates related information, and optionally sends an email notification.
        /// </summary>
        /// <param name="user_Account">The user account to be saved.</param>
        /// <returns>An action result indicating the success or failure of the operation.</returns>
        public async Task<Model.Action_Result> Save(Model.User_Account user_Account)
        {
            // Initialize the action result
            Model.Action_Result action_Result = new();

            try
            {
                logger.LogInformation("Starting user account save process.");

                // Determine whether to send an email based on whether the user account is new
                bool sendEmail = user_Account.Id == null;

                // Retrieve the current user from the token
                var _user = await this.userToken.GetUser();

                // Log user retrieval
                if (_user != null)
                {
                    logger.LogInformation($"User retrieved successfully for saving user account. User ID: {_user.Id}");
                }
                else
                {
                    logger.LogWarning("Unable to retrieve the current user for saving user account.");
                }

                if (user_Account.Id == null)
                {
                    //See if the user currently exists in the system
                    if (await Does_User_Exists(user_Account))
                    {
                        action_Result.Valid = false;
                        //Display a error message
                        var message = await this.application_Message.Sign_Up_Account_Exists();
                        action_Result.Message = message.Message;
                        return action_Result;
                    }
                }

                // Check if the current user is valid and the user account email is provided
                if (_user != null && user_Account.Email != null)
                {
                    // Set default user status if not provided
                    user_Account.User_Status_Id ??= (int)User_StatusList.Request_Pending;

                    // Save user details and retrieve the updated user
                    var user = await Save_User(user_Account: user_Account, user: _user);

                    // Log user save
                    if (user != null)
                    {
                        logger.LogInformation($"User details saved successfully. User ID: {user.Id}");
                    }
                    else
                    {
                        logger.LogError("Failed to save user details.");
                        throw new Exception("Failed to save user details.");
                    }

                    // Update the user account ID with the saved user ID
                    user_Account.Id = user.Id;

                    // Log user account update
                    logger.LogInformation($"User account ID updated with the saved user ID: {user_Account.Id}");

                    // Save contact details
                    await Save_Contact(user_Account: user_Account, user: _user);

                    // Save merchant and terminal access details
                    await Save_Merchant(user_Account: user_Account, user: _user);
                    await Save_Terminal(user_Account: user_Account, user: _user);

                    // Send email notification for new user accounts
                    if (sendEmail)
                    {
                        await Send_User_Email(user: user, email: user_Account.Email);
                    }
                    // Update the action result with the saved user account
                    action_Result.Object = user_Account;
                    action_Result.Valid = true;
                }
                else
                {
                    throw new Exception("Failed to save user details.");
                }
            }
            catch (Exception ex)
            {
                // Log exceptions and update the action result accordingly
                logger.LogError(ex, "An error occurred during the user account save process.");

                action_Result.Valid = false;
                action_Result.Message = ex.Message;
            }

            // Log the completion of the save process
            logger.LogInformation("User account save process completed.");

            // Return the action result
            return action_Result;
        }

        /// <summary>
        /// Resets the password for a user account and sends an email notification.
        /// </summary>
        /// <param name="user_Account">The password reset information.</param>
        /// <returns>An action result indicating the success or failure of the password reset operation.</returns>
        public async Task<Model.Action_Result> Reset_Password(Model.Password_Reset user_Account)
        {
            // Initialize the action result
            Model.Action_Result action_Result = new();

            try
            {
                logger.LogInformation("Starting password reset process.");

                // Retrieve the current user from the token
                var _user = await this.userToken.GetUser();

                // Log user retrieval
                if (_user != null)
                {
                    logger.LogInformation($"User retrieved successfully for password reset. User ID: {_user.Id}");
                }
                else
                {
                    logger.LogWarning("Unable to retrieve the current user for password reset.");
                }

                // Check if the current user is valid and the user account ID is provided
                if (_user != null && user_Account.Id != null)
                {
                    // Retrieve user details by ID
                    var user = await this.user.By_Id(user_Account.Id);

                    // Log user details retrieval
                    if (user != null)
                    {
                        logger.LogInformation($"User details retrieved successfully for password reset. User ID: {user.Id}");
                    }
                    else
                    {
                        logger.LogError("Failed to retrieve user details for password reset.");
                        throw new Exception("Failed to retrieve user details for password reset.");
                    }

                    // Retrieve contact details by user ID
                    var contact = await this.contact.By_User_Id(user.Id);

                    // Log contact details retrieval
                    if (contact != null)
                    {
                        logger.LogInformation($"Contact details retrieved successfully for password reset. User ID: {user.Id}");
                    }
                    else
                    {
                        logger.LogError("Failed to retrieve contact details for password reset.");
                        throw new Exception("Failed to retrieve contact details for password reset.");
                    }

                    // Check if the contact email is available
                    if (contact.Email != null)
                    {
                        // Send email notification for password reset
                        await Send_User_Email(user: user, email: contact.Email);

                        // Log email notification
                        logger.LogInformation($"Email notification sent successfully for password reset. User ID: {user.Id}, Email: {contact.Email}");
                    }

                    // Update the action result indicating a successful password reset
                    action_Result.Valid = true;
                }
            }
            catch (Exception ex)
            {
                // Log exceptions and update the action result accordingly
                logger.LogError(ex, "An error occurred during the password reset process.");

                action_Result.Valid = false;
                action_Result.Message = ex.Message;
            }

            // Log the completion of the password reset process
            logger.LogInformation("Password reset process completed.");

            // Return the action result
            return action_Result;
        }

        /// <summary>
        /// Save or update the user details based on the provided user account information.
        /// </summary>
        /// <param name="user_Account">The user account information to be saved.</param>
        /// <param name="user">The current user making the changes.</param>
        /// <returns>The saved or updated user details.</returns>
        private async Task<Model.User> Save_User(Model.User_Account user_Account, Model.User? user)
        {
            // Create a new user model or retrieve an existing one by ID
            var user_model = new Model.User();
            if (user_Account.Id != null)
            {
                user_model = await this.user.By_Id(user_Account.Id);
            }

            // Log the start of the user details saving process
            logger.LogInformation("Starting user details saving process.");

            try
            {
                // Ensure configuration settings are initialized
                user_model.ConfigurationSettings ??= new Model.UserInstance.Configuration();

                // Ensure account settings are initialized
                if (user_model.ConfigurationSettings.Account == null)
                {
                    user_model.ConfigurationSettings.Account = new Model.UserInstance.Account
                    {
                        FailedAttempts = 0
                    };
                }

                // Ensure forms settings are initialized
                if (user_model.ConfigurationSettings.Account.Forms == null)
                {
                    user_model.ConfigurationSettings.Account.Forms = new Model.UserInstance.Forms();
                }

                // Ensure Google settings are initialized
                if (user_model.ConfigurationSettings.Account.Google == null)
                {
                    user_model.ConfigurationSettings.Account.Google = new Model.UserInstance.Google();
                }

                // Ensure Microsoft settings are initialized
                if (user_model.ConfigurationSettings.Account.Microsoft == null)
                {
                    user_model.ConfigurationSettings.Account.Microsoft = new Model.UserInstance.Microsoft();
                }

                // Process user forms settings if available
                if (user_Account.Forms != null)
                {
                    // Set default username if not provided
                    if (user_Account.Forms.UserName == "" || user_Account.Forms.UserName == null)
                    {
                        user_model.ConfigurationSettings.Account.Forms.UserName = user_Account.Email;
                    }
                    else
                    {
                        user_model.ConfigurationSettings.Account.Forms.UserName = user_Account.Forms.UserName;
                    }

                    // Process password changes if provided
                    if (user_Account.Forms.Password != "" && user_Account.Forms.Password != null)
                    {
                        // Update password with the hashed new password
                        user_model.ConfigurationSettings.Account.Forms.Password = BCrypt.Net.BCrypt.HashPassword(user_Account.Forms.Password);

                        // Reset password expiration details
                        user_model.ConfigurationSettings.Account.Forms.PasswordExpired = false;
                        var password_expiration = await this.password_Expiration.Generate();
                        user_model.ConfigurationSettings.Account.Forms.PasswordExpiration = password_expiration.Expiration;
                    }
                    user_model.ConfigurationSettings.Account.Forms.Two_Factor_Authentication = user_Account.Forms.Two_Factor_Authentication;
                    user_model.ConfigurationSettings.Account.Forms.AccountVerified = user_Account.Forms.AccountVerified;
                }
                if (user_Account.Microsoft != null && user_Account.Microsoft.TID != null && user_Account.Microsoft.OID != null && user_Account.Microsoft.Email != null)
                {
                    user_model.ConfigurationSettings.Account.Microsoft.TID = user_Account.Microsoft.TID;
                    user_model.ConfigurationSettings.Account.Microsoft.OID = user_Account.Microsoft.OID;
                    user_model.ConfigurationSettings.Account.Microsoft.EmailVerified = user_Account.Microsoft.EmailVerified;
                    user_model.ConfigurationSettings.Account.Microsoft.Email = user_Account.Microsoft.Email;
                }
                else
                {
                    user_model.ConfigurationSettings.Account.Microsoft.TID = null;
                    user_model.ConfigurationSettings.Account.Microsoft.OID = null;
                    user_model.ConfigurationSettings.Account.Microsoft.EmailVerified = false;
                    user_model.ConfigurationSettings.Account.Microsoft.Email = null;
                }

                if (user_Account.Google != null)
                {
                    user_model.ConfigurationSettings.Account.Google.EmailVerified = user_Account.Google.EmailVerified;
                    user_model.ConfigurationSettings.Account.Google.UserId = user_Account.Google.UserId;
                    user_model.ConfigurationSettings.Account.Google.Email = user_Account.Google.Email;
                }
                else
                {
                    user_model.ConfigurationSettings.Account.Google.EmailVerified = false;
                    user_model.ConfigurationSettings.Account.Google.UserId = null;
                    user_model.ConfigurationSettings.Account.Google.Email = null;
                }

                // Update user details with user account information
                user_model.User_Status_Id = user_Account.User_Status_Id;
                user_model.Role_Id = user_Account.RoleId;
                if (user != null)
                {
                    user_model.User_Id_Stamp = user.Id;
                }

                if (user_model.ConfigurationSettings.Account.FailedAttempts == null)
                {
                    user_model.ConfigurationSettings.Account.FailedAttempts = 0;
                }

                if (user_model.ConfigurationSettings.Account.Forms.AccountVerified == null)
                {
                    user_model.ConfigurationSettings.Account.Forms.AccountVerified = false;
                }

                if (user_model.ConfigurationSettings.Account.Google.EmailVerified == null)
                {
                    user_model.ConfigurationSettings.Account.Google.EmailVerified = false;
                }

                if (user_model.ConfigurationSettings.Account.Microsoft.EmailVerified == null)
                {
                    user_model.ConfigurationSettings.Account.Microsoft.EmailVerified = false;
                }

                user_model.Serialize();

                // Save or update the user details in the data store
                var savedUser = await this.user.Save(__data: user_model);
                user_model.Id = savedUser.Id;

                // Process password changes if provided
                if (user_Account?.Forms?.Password != "" && user_Account?.Forms?.Password != null)
                {
                    // Save the current password for history tracking
                    Model.User_Password user_Password = new()
                    {
                        User_Id = user_model.Id,
                        Password = user_model.ConfigurationSettings.Account.Forms.Password,
                        Dateadded = DateTime.Now
                    };
                    await this.user_Password.Save(user_Password);
                }

                // Log the successful completion of the user details saving process
                logger.LogInformation($"User details saved successfully. User ID: {savedUser.Id}");

                // Return the saved or updated user details
                return savedUser;
            }
            catch (Exception ex)
            {
                // Log exceptions and throw
                logger.LogError(ex, "An error occurred during the user details saving process.");
                throw;
            }
            finally
            {
                // Log the completion of the user details saving process
                logger.LogInformation("User details saving process completed.");
            }
        }


        /// <summary>
        /// Save or update the contact details based on the provided user account information.
        /// </summary>
        /// <param name="user_Account">The user account information containing contact details.</param>
        /// <param name="user">The current user making the changes.</param>
        /// <returns>The saved or updated contact details.</returns>
        private async Task<Model.Contact> Save_Contact(Model.User_Account user_Account, Model.User user)
        {
            // Log the start of the contact details saving process
            logger.LogInformation("Starting contact details saving process.");

            try
            {
                // Retrieve the existing contact details by user ID
                Model.Contact contact = await this.contact.By_User_Id(user_Id: user_Account.Id);

                // Create a new contact if not found
                contact ??= new Model.Contact();

                // Update contact details with user account information
                contact.Email = user_Account.Email;
                contact.Contact_Type_Id = user_Account.ContactTypeId;
                contact.First = user_Account.FirstName;
                contact.Last = user_Account.LastName;
                contact.Phone = user_Account.Phone;
                contact.User_Id = user_Account.Id;
                contact.User_Id_Stamp = user.Id;

                // Save or update the contact details in the data store
                var savedContact = await this.contact.Save(__data: contact);

                // Log the successful completion of the contact details saving process
                logger.LogInformation($"Contact details saved successfully. User ID: {user_Account.Id}");

                // Return the saved or updated contact details
                return savedContact;
            }
            catch (Exception ex)
            {
                // Log exceptions and throw
                logger.LogError(ex, "An error occurred during the contact details saving process.");
                throw;
            }
            finally
            {
                // Log the completion of the contact details saving process
                logger.LogInformation("Contact details saving process completed.");
            }
        }

        /// <summary>
        /// Save the merchants for the user
        /// </summary>
        /// <param name="user_Account"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        private async Task Save_Merchant(Model.User_Account user_Account, Model.User user)
        {
            try
            {
                // Check if merchant and terminal access information is provided
                if (user_Account.Merchant_Terminal_Access != null)
                {
                    // Log: Start processing merchant and terminal access information
                    logger.LogInformation("Start processing merchant and terminal access information for user ID: {UserId}", user_Account.Id);

                    // Get the current merchant records for the user
                    var currentMerchants = await this.user_Merchant.By_User_ID(user_ID: user_Account.Id);

                    // Filter the new merchants to add, excluding those already present
                    var merchantsToAdd = user_Account.Merchant_Terminal_Access
                        .Where(access => currentMerchants.All(cm => cm.Merchant_Id != access.Id))
                        .ToList();

                    // Add new merchants
                    foreach (var merchant in merchantsToAdd)
                    {
                        await this.user_Merchant.Save(new Model.User_Merchant()
                        {
                            Merchant_Id = merchant.Id,
                            User_Id = user_Account.Id,
                            Time_Stamp = DateTime.Now,
                            User_Id_Stamp = user.Id,
                        });

                        // Log: Added new merchant with ID {merchant.Id}
                        logger.LogInformation("Added new merchant with ID {MerchantId} for user ID: {UserId}", merchant.Id, user_Account.Id);
                    }

                    // Delete obsolete merchants based on the current and provided information
                    foreach (var merchant in currentMerchants)
                    {
                        // Find the corresponding merchant in the provided information
                        var merchToDelete = user_Account.Merchant_Terminal_Access.FirstOrDefault(merch => merch.Id == merchant.Merchant_Id);

                        if (merchToDelete != null)
                        {
                            if (merchToDelete.Merchant_Level_Access != null)
                            {
                                // Check if the merchant should be deleted
                                if (merchToDelete != null &&
                                    !(bool)merchToDelete.Merchant_Level_Access &&
                                    (merchToDelete.Terminals == null ||
                                    !merchToDelete.Terminals.Any(t => t.Terminal_Level_Access != null && (bool)t.Terminal_Level_Access)))
                                {
                                    await this.user_Merchant.Delete(merchant.Merchant_Id, user_Account.Id, user.Id);

                                    // Log: Deleted obsolete merchant with ID {merchant.Merchant_Id}
                                    logger.LogInformation("Deleted obsolete merchant with ID {MerchantId} for user ID: {UserId}", merchant.Merchant_Id, user_Account.Id);
                                }
                            }
                        }
                    }

                    // Log: Completed processing merchant and terminal access information
                    logger.LogInformation("Completed processing merchant and terminal access information for user ID: {UserId}", user_Account.Id);
                }
            }
            catch (Exception ex)
            {
                // Log: Exception occurred during merchant and terminal access processing
                logger.LogError(ex, "Exception occurred during merchant and terminal access processing for user ID: {UserId}", user_Account.Id);
                throw; // Re-throw the exception after logging
            }
        }

        /// <summary>
        /// Save or update the terminal access records based on the provided user account information.
        /// </summary>
        /// <param name="user_Account">The user account information containing terminal access details.</param>
        /// <param name="user">The current user making the changes.</param>
        private async Task Save_Terminal(Model.User_Account user_Account, Model.User user)
        {
            try
            {
                // Check if merchant and terminal access information is provided
                if (user_Account.Merchant_Terminal_Access != null)
                {
                    // Log: Start processing terminal access information
                    logger.LogInformation("Start processing terminal access information for user ID: {UserId}", user_Account.Id);

                    // Get the current terminal records for the user
                    var currentTerminals = await this.user_Terminal.By_User_ID(user_ID: user_Account.Id);

                    // Extract terminals from the provided merchant and terminal access information
                    var terminals = user_Account.Merchant_Terminal_Access
                        .Where(access => access.Terminals != null && (!access.Merchant_Level_Access.HasValue || !access.Merchant_Level_Access.Value))
                        .SelectMany(access => access.Terminals ?? []);

                    // Add new terminals
                    foreach (var terminal in terminals)
                    {
                        // Check if the terminal is not already present
                        if (!currentTerminals.Any(t => t.Terminal_Id == terminal.Id))
                        {
                            await this.user_Terminal.Save(new Model.User_Terminal()
                            {
                                Terminal_Id = terminal.Id,
                                User_Id = user_Account.Id,
                                Time_Stamp = DateTime.Now,
                                User_Id_Stamp = user.Id,
                            });

                            // Log: Added new terminal with ID {terminal.Id}
                            logger.LogInformation("Added new terminal with ID {TerminalId} for user ID: {UserId}", terminal.Id, user_Account.Id);
                        }
                    }

                    // Delete obsolete terminals based on the current and provided information
                    foreach (var term in currentTerminals)
                    {
                        // Check if the terminal is not present in the provided information
                        if (!terminals.Any(m => term.Terminal_Id == m.Id))
                        {
                            await this.user_Terminal.Delete(term.Terminal_Id, user_Account.Id, user.Id);

                            // Log: Deleted obsolete terminal with ID {term.Terminal_Id}
                            logger.LogInformation("Deleted obsolete terminal with ID {TerminalId} for user ID: {UserId}", term.Terminal_Id, user_Account.Id);
                        }
                    }

                    // Log: Completed processing terminal access information
                    logger.LogInformation("Completed processing terminal access information for user ID: {UserId}", user_Account.Id);
                }
            }
            catch (Exception ex)
            {
                // Log: Exception occurred during terminal access processing
                logger.LogError(ex, "Exception occurred during terminal access processing for user ID: {UserId}", user_Account.Id);
                throw; // Re-throw the exception after logging
            }
        }

        /// <summary>
        /// Save a user password reset entry in the database.
        /// </summary>
        /// <param name="userId">The ID of the user for whom the password is being reset.</param>
        /// <param name="token">The unique token associated with the password reset.</param>
        private async Task Save_User_Password_Reset(int? userId, string token)
        {
            try
            {
                // Log: Start saving user password reset entry
                logger.LogInformation("Start saving user password reset entry for user ID: {UserId}", userId);

                // Create a new user password reset entry
                Model.User_Password_Reset user_Password_Reset = new()
                {
                    Reset_Uid = token,
                    User_Id = userId,
                    Active = true,
                    Date_Added = DateTime.Now,
                    Date_Changed = null
                };

                // Save the user password reset entry to the database
                await this.user_Password_Reset.Save(user_Password_Reset);

                // Log: Completed saving user password reset entry
                logger.LogInformation("Completed saving user password reset entry for user ID: {UserId}", userId);
            }
            catch (Exception ex)
            {
                // Log: Exception occurred during user password reset entry saving
                logger.LogError(ex, "Exception occurred during user password reset entry saving for user ID: {UserId}", userId);
                throw; // Re-throw the exception after logging
            }
        }

        /// <summary>
        /// Send an email to the user based on their status and provided information.
        /// </summary>
        /// <param name="user">The user for whom the email is being sent.</param>
        /// <param name="email">The email address of the user.</param>
        private async Task Send_User_Email(Model.User? user, string email)
        {
            try
            {
                // Log: Start sending email to user ID: {UserId}, email: {Email}
                logger.LogInformation("Start sending email to user ID: {UserId}, email: {Email}", user?.Id, email);

                if (user?.Id != null)
                {
                    Model.Application_Message application_Message = new();

                    var _configuration = await this.configuration.By_Id((int)Model.ConfigurationList.New_Account_Lifetime);

                    if (_configuration.Value != null)
                    {
                        var token = await this.userToken.GenerateToken((int)user.Id, int.Parse(_configuration.Value));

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

                            await Save_User_Password_Reset(user.Id, token.token);

                            if (user.User_Status_Id != null)
                            {
                                if ((Model.User_StatusList)user.User_Status_Id == Model.User_StatusList.Request_Pending)
                                {
                                    var message = await this.application_Email.Generate((int)Application_EmailList.New_User_Account, Newtonsoft.Json.JsonConvert.SerializeObject(data));

                                    if (message != null && message.Subject != null && message.Message != null)
                                    {
                                        var contact = await this.contact.By_User_Id(user.Id);
                                        if (contact != null)
                                        {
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
                                                logger.LogInformation("Email sent successfully to user ID: {UserId}, email: {Email}", user.Id, email);
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    await this.passwordReset.Reset(email);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log: Exception occurred during email sending for user ID: {UserId}, email: {Email}
                logger.LogError(ex, "Exception occurred during email sending for user ID: {UserId}, email: {Email}", user?.Id, email);
                throw; // Re-throw the exception after logging
            }
        }

        /// <summary>
        /// Send an email to the user based on their status and provided information.
        /// </summary>
        /// <param name="user">The user for whom the email is being sent.</param>
        /// <param name="email">The email address of the user.</param>
        private async Task Send_SignUp_Email(Model.User_Account user_Account)
        {
            try
            {
                var message = await this.application_Email.Generate((int)Application_EmailList.Sign_Up, Newtonsoft.Json.JsonConvert.SerializeObject(user_Account));

                if (message != null && message.Subject != null && message.Message != null)
                {
                    var admin_emails = await this.contact.Agency_Admin(user_Account.Id);
                    IList<EmailAddress> to = [];

                    foreach (var admin_email in admin_emails)
                    {
                        to.Add(new EmailAddress()
                        {
                            Email = admin_email.Email,
                            Name = admin_email.First + " " + admin_email.Last
                        });
                    }

                    var contact = await this.contact.By_User_Id(user_Account.Id);
                    if (contact != null)
                    {
                        IList<EmailAddress> cc =
                        [
                            new EmailAddress()
                            {
                                Email = contact.Email,
                                Name = contact.First + " " + contact.Last
                            },
                        ];
                        if (await this.emailSender.SendEmail(to, message.Subject, message.Message, cc, user_Account.Id))
                        {
                            logger.LogInformation("Email sent successfully to user ID: {UserId}, email: {Email}", Newtonsoft.Json.JsonConvert.SerializeObject(user_Account), Newtonsoft.Json.JsonConvert.SerializeObject(to));
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                // Log: Exception occurred during email sending for user ID: {UserId}, email: {Email}
                logger.LogError(ex, "Exception occurred during email sending for user ID: {UserId}, email: {Email}", user_Account.Id, user_Account.Email);
                throw; // Re-throw the exception after logging
            }
        }
    }
}