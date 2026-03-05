using System.Collections.Generic;
using System.Threading.Tasks;
using BusinessObjectLayer;
using DataAccessLayer;
using Microsoft.Extensions.Options;
using Moq;
using NUnit.Framework;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class User_PasswordTests
    {
        private Mock<DataAccessLayer.IUser_Password> mockUserPassword;
        private User_Password userPassword;

        [SetUp]
        public void Setup()
        {
            // Create a mock for the IUser_Password interface
            mockUserPassword = new Mock<DataAccessLayer.IUser_Password>();

            // Inject the mock into the User_Password class
            userPassword = new User_Password(mockUserPassword.Object);
        }

        [Test]
        public async Task By_User_ID_ShouldCallDataAccessLayerBy_User_ID()
        {
            // Arrange
            int userId = 1;

            // Act
            await userPassword.By_User_ID(userId);

            // Assert
            // Verify that the By_User_ID method of IUser_Password is called with the specified userId
            mockUserPassword.Verify(its => its.By_User_ID(userId), Times.Once);
        }

        [Test]
        public async Task Save_ShouldCallDataAccessLayerSave()
        {
            // Arrange
            Model.User_Password userData = new Model.User_Password
            {
                 Dateadded = DateTime.Now,
                  Id = 1,
                   Password = "password",
                    User_Id = 1
            };

            // Act
            await userPassword.Save(userData);

            // Assert
            // Verify that the Save method of IUser_Password is called with the specified userData
            mockUserPassword.Verify(its => its.Save(userData), Times.Once);
        }

        [Test]
        public async Task Uses_By_User_ID_ShouldCallDataAccessLayerUses_By_User_ID()
        {
            // Arrange
            int userId = 1;

            // Act
            await userPassword.Uses_By_User_ID(userId);

            // Assert
            // Verify that the Uses_By_User_ID method of IUser_Password is called with the specified userId
            mockUserPassword.Verify(its => its.Uses_By_User_ID(userId), Times.Once);
        }
    }
}
