using NUnit.Framework;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using BusinessObjectLayer.UserManagement;
using Model.UserInstance;
using System.Configuration;

namespace BusinessObjectLayer.Tests.UserManagement
{
    [TestFixture]
    public class User_Password_Validator_Tests
    {
        private Mock<DataAccessLayer.IUser_Password> mockUserPassword;
        private Mock<DataAccessLayer.IUser> mockUser;
        private User_Password_Validator userPasswordValidator;

        [SetUp]
        public void SetUp()
        {
            mockUserPassword = new Mock<DataAccessLayer.IUser_Password>();
            mockUser = new Mock<DataAccessLayer.IUser>();
            userPasswordValidator = new User_Password_Validator(mockUserPassword.Object, mockUser.Object);
        }

        [Test]
        public async Task Password_Used_Before_ShouldReturnFalse_WhenUserIdOrPasswordIsNull()
        {
            var result = await userPasswordValidator.Password_Used_Before(null, null);
            Assert.That(result, Is.False);

            result = await userPasswordValidator.Password_Used_Before(1, null);
            Assert.That(result, Is.False);

            result = await userPasswordValidator.Password_Used_Before(null, "password");
            Assert.That(result, Is.False);
        }

        [Test]
        public async Task Password_Used_Before_ShouldReturnTrue_WhenPasswordMatchesCurrentPassword()
        {
            var userId = 1;
            var password = "password";
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

            mockUser.Setup(u => u.By_Id(userId)).ReturnsAsync(new Model.User
            {
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        Forms = new Forms
                        {
                            Password = hashedPassword
                        }
                    }
                }
            });

            var result = await userPasswordValidator.Password_Used_Before(userId, password);
            Assert.That(result, Is.True);
        }

        [Test]
        public async Task Password_Used_Before_ShouldReturnFalse_PasswordStoredNotBCrypt()
        {
            var userId = 1;
            var password = "password";

            mockUser.Setup(u => u.By_Id(userId)).ReturnsAsync(new Model.User
            {
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        Forms = new Forms
                        {
                            Password = password
                        }
                    }
                }
            });

            mockUserPassword.Setup(up => up.Uses_By_User_ID(userId)).ReturnsAsync(new List<Model.User_Password>
            {
                new Model.User_Password { Password = password }
            });


            var result = await userPasswordValidator.Password_Used_Before(userId, password);
            Assert.That(result, Is.False);
        }

        [Test]
        public async Task Password_Used_Before_ShouldReturnTrue_WhenPasswordMatchesPasswordHistory()
        {
            var userId = 1;
            var password = "password";
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

            mockUserPassword.Setup(up => up.Uses_By_User_ID(userId)).ReturnsAsync(new List<Model.User_Password>
            {
                new Model.User_Password { Password = hashedPassword }
            });

            var result = await userPasswordValidator.Password_Used_Before(userId, password);
            Assert.That(result, Is.True);
        }

        [Test]
        public async Task Password_Used_Before_ShouldReturnFalse_WhenPasswordDoesNotMatchAnyPassword()
        {
            var userId = 1;
            var password = "password";
            var differentPassword = "differentPassword";
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(differentPassword);

            mockUser.Setup(u => u.By_Id(userId)).ReturnsAsync(new Model.User
            {
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        Forms = new Forms
                        {
                            Password = hashedPassword
                        }
                    }
                }
            });

            mockUserPassword.Setup(up => up.Uses_By_User_ID(userId)).ReturnsAsync(new List<Model.User_Password>
            {
                new Model.User_Password { Password = hashedPassword }
            });

            var result = await userPasswordValidator.Password_Used_Before(userId, password);
            Assert.That(result, Is.False);
        }
    }
}