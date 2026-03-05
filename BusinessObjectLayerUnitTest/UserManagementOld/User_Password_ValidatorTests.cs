//using NUnit.Framework;
//using BusinessObjectLayer.UserManagement;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using Moq;
//using Model.UserInstance;
//using BusinessObjectLayer.Security;

//namespace BusinessObjectLayer.UserManagement.Tests
//{
//    [TestFixture]
//    public class User_Password_ValidatorTests
//    {
//        private Mock<IUser_Password> userPasswordMock;
//        private Mock<IUser> userMock;

//        [SetUp]
//        public void Setup()
//        {
//            userPasswordMock = new Mock<IUser_Password>();
//            userMock = new Mock<IUser>();
//        }

//        [Test]
//        public async Task Password_Used_Before_NullUserId_ReturnsFalse()
//        {
//            // Arrange
//            int? userId = null;
//            string password = "testPassword";

//            userMock.Setup((u) => u.By_Id(It.IsAny<int?>())).ReturnsAsync(() => null);

//            User_Password_Validator validator = new User_Password_Validator(userPasswordMock.Object, userMock.Object);

//            // Act
//            var result = await validator.Password_Used_Before(userId, password);

//            // Assert
//            Assert.IsFalse(result);
//        }

//        [Test]
//        public async Task Password_Used_Before_NullPassword_ReturnsFalse()
//        {
//            // Arrange
//            int? userId = 1;
//            string? password = null;

//            userMock.Setup((u) => u.By_Id(It.IsAny<int?>())).ReturnsAsync(() => null);
//            User_Password_Validator validator = new User_Password_Validator(userPasswordMock.Object, userMock.Object);

//            // Act
//            var result = await validator.Password_Used_Before(userId, password);

//            // Assert
//            Assert.IsFalse(result);
//        }

//        [Test]
//        public async Task Password_Used_Before_ValidUserIdAndPassword_ReturnsTrue()
//        {
//            // Arrange
//            int userId = 1;
//            string password = "testPassword";
//            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

//            userMock.Setup((u) => u.By_Id(It.IsAny<int?>())).ReturnsAsync(new Model.User
//            {
                
//                ConfigurationSettings = new Model.UserInstance.Configuration()
//                {
//                    Account = new Account
//                    {
//                        Forms = new Forms
//                        {
//                            Password = hashedPassword
//                        }
//                    }
//                }
//            });

//            User_Password_Validator validator = new User_Password_Validator(userPasswordMock.Object, userMock.Object);

//            // Act
//            var result = await validator.Password_Used_Before(userId, password);

//            // Assert
//            Assert.IsTrue(result);
//        }

//        [Test]
//        public async Task Password_Used_Before_PasswordNotFound_ReturnsFalse()
//        {
//            // Arrange
//            int userId = 1;
//            string password = "testPassword";

//            List<Model.User_Password> userPasswords = new List<Model.User_Password>
//            {
//                new Model.User_Password { Password = BCrypt.Net.BCrypt.HashPassword(password) },
//                new Model.User_Password { Password = BCrypt.Net.BCrypt.HashPassword("oldPassword") }
//            };

//            userMock.Setup((u) => u.By_Id(It.IsAny<int?>())).ReturnsAsync(
//                new Model.User()
//                {
//                    ConfigurationSettings = new Model.UserInstance.Configuration()
//                    {
//                        Account = new Account()
//                        {
//                            Forms = new Forms()
//                            {
//                                Password = BCrypt.Net.BCrypt.HashPassword("currentPassword")
//                            }
//                        }
//                    }
//                }
//            );

//            userPasswordMock.Setup(u => u.Uses_By_User_ID(It.IsAny<int?>())).ReturnsAsync(userPasswords);

//            User_Password_Validator validator = new User_Password_Validator(userPasswordMock.Object, userMock.Object);

//            // Act
//            var result = await validator.Password_Used_Before(userId, "newerPassword");

//            // Assert
//            Assert.IsFalse(result);
//        }

//        [Test]
//        public async Task Password_Used_Before_PasswordFoundInHistory_ReturnsTrue()
//        {
//            // Arrange
//            int userId = 1;
//            string password = "testPassword";

//            List<Model.User_Password> userPasswords = new List<Model.User_Password>
//            {
//                new Model.User_Password { Password = BCrypt.Net.BCrypt.HashPassword(password) },
//                new Model.User_Password { Password = BCrypt.Net.BCrypt.HashPassword("oldPassword") }
//            };

//            userMock.Setup((u) => u.By_Id(It.IsAny<int?>())).ReturnsAsync(
//                new Model.User()
//                {
//                    ConfigurationSettings = new Model.UserInstance.Configuration()
//                    {
//                        Account = new Account()
//                        {
//                            Forms = new Forms()
//                            {
//                                Password = BCrypt.Net.BCrypt.HashPassword("currentPassword")
//                            }
//                        }
//                    }
//                }
//            );

//            userPasswordMock.Setup(u => u.Uses_By_User_ID(It.IsAny<int?>())).ReturnsAsync(userPasswords);

//            var validator = new User_Password_Validator(userPasswordMock.Object, userMock.Object);

//            // Act
//            var result = await validator.Password_Used_Before(userId, password);

//            // Assert
//            Assert.IsTrue(result);
//        }
//    }
//}