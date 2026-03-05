using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjectLayer.Login
{
    public class Logging : ILogging
    {
        private readonly DataAccessLayer.IUser user; // Dependency for user-related operations
        private readonly IApplication_Message application_Message; // Dependency for application message generation
        private readonly DataAccessLayer.IUser_Login user_Login; // Dependency for user login-related operations
        private readonly IHttpContextAccessor httpContextAccessor; // Accessor for HttpContext
        private readonly IOptions<Model.AuthenticationConfiguration.Authentication> configuration; // Configuration options for authentication

        public Logging(DataAccessLayer.IUser user,
            IApplication_Message application_Message,
            DataAccessLayer.IUser_Login user_Login,
            IHttpContextAccessor httpContextAccessor,
            IOptions<Model.AuthenticationConfiguration.Authentication> configuration)
        {
            this.user = user;
            this.application_Message = application_Message;
            this.user_Login = user_Login;
            this.httpContextAccessor = httpContextAccessor;
            this.configuration = configuration;
        }

        public async Task<Model.Application_Message> Record_Failed_Attempt(Model.User user, string user_Name)
        {
            Model.Application_Message application_Message;

            if (user.ConfigurationSettings?.Account?.FailedAttempts is null)
            {
                user.ConfigurationSettings ??= new Model.UserInstance.Configuration();
                if (user.ConfigurationSettings.Account == null)
                {
                    user.ConfigurationSettings.Account = new Model.UserInstance.Account();
                }
                user.ConfigurationSettings.Account.FailedAttempts = 1; // Set the failed attempts to 1
            }
            else
            {
                user.ConfigurationSettings.Account.FailedAttempts += 1; // Increment the failed attempts
            }
            if (user.ConfigurationSettings.Account.FailedAttempts >= configuration.Value.Forms_Configuration.LockoutAttempts)
            {
                user.User_Status_Id = (int)Model.User_StatusList.Locked_Out;
                application_Message = await this.application_Message.Login_Screen_User_Status_Locked_Out(userName: user_Name); // Generate an application message for Account_Not_Verified status
            }
            else if (user.ConfigurationSettings.Account.FailedAttempts == configuration.Value.Forms_Configuration.LockoutAttempts - 1)
            {
                application_Message = await this.application_Message.Login_Screen_Account_Locked_Next_Attempt(userName: user_Name); // Generate an application message for Account_Locked_Next_Attempt status
            }
            else
            {
                application_Message = await this.application_Message.Login_Screen_Invalid_Password(); // Generate an application message for Invalid_Password status
            }
            user.Serialize();
            await this.user.Save(__data: user); // Save the user object
            return application_Message; // Return the application message
        }

        /// <summary>
        /// Record the user login attempt
        /// </summary>
        /// <param name="valid"></param>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public async Task Record_LogIn_Attempt(bool valid, string? userName, string? password, int? userId)
        {
            Model.User_Login user_Login = new()
            {
                User_Name = userName,
                Logindate = DateTime.Now,
                Correct = valid,
                Password = password,
                Ip = Get_Client_IP_Address(), // Get the client IP address
                User_Id = userId
            }; // User_Login object to hold the login attempt details

            await this.user_Login.Save(__data: user_Login); // Save the user login attempt
        }

        /// <summary>
        /// Get the user ip address if possible
        /// </summary>
        /// <returns></returns>
        private string? Get_Client_IP_Address()
        {
            return httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString(); // Retrieve the client IP address
        }
    }
}