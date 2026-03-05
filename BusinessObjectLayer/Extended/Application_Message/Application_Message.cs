using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BusinessObjectLayer
{
    public partial class Application_Message : IApplication_Message
    {
        /// Add a reference to the interface
        private readonly DataAccessLayer.IApplication_Message _application_Message;
        private readonly ILogger<Application_Message>? _logger;

        // Constructor to initialize dependencies with ActivatorUtilitiesConstructor attribute
        [ActivatorUtilitiesConstructor]
        public Application_Message(DataAccessLayer.IApplication_Message _application_Message,
            ILogger<Application_Message> logger)
        {
            _logger = logger;
            this._application_Message = _application_Message;
        }

        public async Task<Model.Application_Message> Login_Screen_Invalid_Password()
        {
            return await GenerateMessage(application: Model.Application_MessageList.Login_Screen___Invalid_Password, data: null);
        }

        public async Task<Model.Application_Message> Login_Screen_Account_Locked_Next_Attempt(string? userName)
        {
            return await GenerateMessage(application: Model.Application_MessageList.Login_Screen___Account_Locked_Next_Attempt, data: $"{{\"userName\":\"{userName}\"}}");
        }

        public async Task<Model.Application_Message> Login_Screen_Account_Not_Verified(string? userName)
        {
            return await GenerateMessage(application: Model.Application_MessageList.Login_Screen___Account_Not_Verified, data: $"{{\"userName\":\"{userName}\"}}");
        }

        public async Task<Model.Application_Message> Login_Screen_User_Status_Disabled(string? userName)
        {
            return await GenerateMessage(application: Model.Application_MessageList.Login_Screen___Disabled, data: $"{{\"userName\":\"{userName}\"}}");
        }

        public async Task<Model.Application_Message> Login_Screen_User_Does_Not_Exists(string? userName)
        {
            return await GenerateMessage(application: Model.Application_MessageList.Login_Screen___User_Does_Not_Exists, data: $"{{\"userName\":\"{userName}\"}}");
        }

        public async Task<Model.Application_Message> Login_Screen_Generic()
        {
            return await GenerateMessage(application: Model.Application_MessageList.Login_Screen___Generic, data: null);
        }

        public async Task<Model.Application_Message> Login_Screen_User_Status_Request_Pending(string? userName)
        {
            return await GenerateMessage(application: Model.Application_MessageList.Forgot_Password___Account_Pending, data: $"{{\"userName\":\"{userName}\"}}");
        }

        public async Task<Model.Application_Message> Login_Screen_User_Status_Inactive(string? userName)
        {
            return await GenerateMessage(application: Model.Application_MessageList.Login_Screen___Inactive, data: $"{{\"userName\":\"{userName}\"}}");
        }

        public async Task<Model.Application_Message> Login_Screen_User_Status_Locked_Out(string? userName)
        {
            return await GenerateMessage(application: Model.Application_MessageList.Login_Screen___Account_Locked, data: $"{{\"userName\":\"{userName}\"}}");
        }

        public async Task<Model.Application_Message> Forgot_Password___Account_Disabled(string? userName)
        {
            return await GenerateMessage(application: Model.Application_MessageList.Forgot_Password___Account_Disabled, data: $"{{\"userName\":\"{userName}\"}}");
        }

        public async Task<Model.Application_Message> Forgot_Password___Not_Account_Found(string? userName)
        {
            return await GenerateMessage(application: Model.Application_MessageList.Forgot_Password___Not_Account_Found, data: $"{{\"userName\":\"{userName}\"}}");
        }

        public async Task<Model.Application_Message> Forgot_Password___Account_Pending(string? userName)
        {
            return await GenerateMessage(application: Model.Application_MessageList.Forgot_Password___Account_Pending, data: $"{{\"userName\":\"{userName}\"}}");
        }

        public async Task<Model.Application_Message> Forgot_Password___Account_Locked_Out(string? userName)
        {
            return await GenerateMessage(application: Model.Application_MessageList.Forgot_Password___Account_Locked_Out, data: $"{{\"userName\":\"{userName}\"}}");
        }

        public async Task<Model.Application_Message> Forgot_Password___Microsoft_Account(string? userName)
        {
            return await GenerateMessage(application: Model.Application_MessageList.Forgot_Password___Microsoft_Account, data: $"{{\"userName\":\"{userName}\"}}");
        }

        public async Task<Model.Application_Message> Forgot_Password___Google_Account(string? userName)
        {
            return await GenerateMessage(application: Model.Application_MessageList.Forgot_Password___Google_Account, data: $"{{\"userName\":\"{userName}\"}}");
        }

        public async Task<Model.Application_Message> Forgot_Password___Email_Sent(string? userName)
        {
            return await GenerateMessage(application: Model.Application_MessageList.Forgot_Password___Email_Sent, data: $"{{\"userName\":\"{userName}\"}}");
        }

        public async Task<Model.Application_Message> Password_Reset___Failure()
        {
            return await GenerateMessage(application: Model.Application_MessageList.Password_Reset___Failure);
        }

        public async Task<Model.Application_Message> Password_Reset___Success()
        {
            return await GenerateMessage(application: Model.Application_MessageList.Password_Reset___Success);
        }

        public async Task<Model.Application_Message> Password_Reset___Invalidate()
        {
            return await GenerateMessage(application: Model.Application_MessageList.Password_Reset___Invalidate);
        }

        public async Task<Model.Application_Message> Password_Reset___Invalidate_Failed()
        {
            return await GenerateMessage(application: Model.Application_MessageList.Password_Reset___Invalidate_Failed);
        }

        public async Task<Model.Application_Message> Password_Reset___Invalid_Token()
        {
            return await GenerateMessage(application: Model.Application_MessageList.Password_Reset___Invalid_Token);
        }

        public async Task<Model.Application_Message> Password_Reset___Invalid_User_Status()
        {
            return await GenerateMessage(application: Model.Application_MessageList.Password_Reset___Invalid_User_Status);
        }

        public async Task<Model.Application_Message> Password_Reset___Pending()
        {
            return await GenerateMessage(application: Model.Application_MessageList.Password_Reset___Pending);
        }

        public async Task<Model.Application_Message> New_User___Generic()
        {
            return await GenerateMessage(application: Model.Application_MessageList.New_User___Generic);
        }

        public async Task<Model.Application_Message> New_User___Invalid_Token()
        {
            return await GenerateMessage(application: Model.Application_MessageList.New_User___Invalid_Token);
        }

        public async Task<Model.Application_Message> New_User___Save()
        {
            return await GenerateMessage(application: Model.Application_MessageList.New_User___Save);
        }

        private async Task<Model.Application_Message> GenerateMessage(Model.Application_MessageList application, string? data)
        {
            try
            {
                // Log the message generation process
                _logger?.LogInformation("Generating message for application: {Application}, with data: {Data}", application, data);
                // Generate an application message based on the provided application list and data
                return await this._application_Message.Generate(id: (int)application, data: data);
            }
            catch (Exception ex)
            {
                // Log the error
                _logger?.LogError(ex, "Error generating message for application: {Application}, with data: {Data}", application, data);
                throw;
            }
        }

        private async Task<Model.Application_Message> GenerateMessage(Model.Application_MessageList application)
        {
            // Generate an application message based on the provided application list without additional data
            return await GenerateMessage(application: application, data: null);
        }

        public async Task<Model.Application_Message> Sign_Up_Account_Created()
        {
            return await GenerateMessage(application: Model.Application_MessageList.Sign_Up___Account_Created);
        }

        public async Task<Model.Application_Message> Sign_Up_Account_Exists()
        {
            return await GenerateMessage(application: Model.Application_MessageList.Sign_Up___Account_Exists);
        }
    }
}