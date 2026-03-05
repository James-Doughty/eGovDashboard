using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjectLayer.UserManagement
{
    public class User_Password_Validator : IUser_Password_Validator
    {
        private readonly DataAccessLayer.IUser_Password user_password;
        private readonly DataAccessLayer.IUser user;

        public User_Password_Validator(DataAccessLayer.IUser_Password user_password, DataAccessLayer.IUser user)
        {
            this.user_password = user_password;
            this.user = user;
        }

        /// <summary>
        /// Go through the old passwords and see if the password matches the hash
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public async Task<bool> Password_Used_Before(int? userId, string? password)
        {
            //Nothing passed in default to true
            if (userId == null || password == null)
            {
                return false;
            }
            else
            {

                //Return false if no match
                return (await Check_Current_Password(userId: userId, password: password) ||
                        await Check_Password_History(userId: userId, password: password));
            }
        }

        /// <summary>
        /// Ensure the password isn't the current password
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        private async Task<bool> Check_Current_Password(int? userId, string? password)
        {
            //Get the old passwords
            var user = await this.user.By_Id(userId);
            //Go through each password
            if(user != null)
            {
                if (user.ConfigurationSettings != null)
                {
                    if (user.ConfigurationSettings.Account != null)
                    {
                        if (user.ConfigurationSettings.Account.Forms != null)
                        {
                            if (user.ConfigurationSettings.Account.Forms.Password != null)
                            {
                                try
                                {
                                    return BCrypt.Net.BCrypt.Verify(text: password, hash: user.ConfigurationSettings.Account.Forms.Password);
                                }
                                catch 
                                {
                                    return false;
                                }
                            }
                        }
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Ensure the password hasn't been used before
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        private async Task<bool> Check_Password_History(int? userId, string? password)
        {
            //Get the old passwords
            var user_passwords = await this.user_password.Uses_By_User_ID(userId);
            //Go through each password
            foreach (var user_password in user_passwords)
            {
                if (user_password.Password != null)
                {
                    try
                    {
                        //See if the password matches
                        bool used = BCrypt.Net.BCrypt.Verify(text: password, hash: user_password.Password);
                        if (used)
                        {
                            //Return true if a password matches
                            return true;
                        }
                    }
                    catch { 
                    }
                }
            }
            return false;
        }

    }
}
