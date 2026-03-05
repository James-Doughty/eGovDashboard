using System.Threading.Tasks;
using BusinessObjectLayer;
using DataAccessLayer;
using Microsoft.Extensions.Options;
using Moq;
using NUnit.Framework;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class User_LoginTests
    {
        private Mock<DataAccessLayer.IUser_Login> mockUserLogin;
        private User_Login userLogin;

        [SetUp]
        public void Setup()
        {
            // Create a mock for the IUser_Login interface
            mockUserLogin = new Mock<DataAccessLayer.IUser_Login>();

            // Inject the mock into the User_Login class
            userLogin = new User_Login(mockUserLogin.Object);
        }

        [Test]
        public async Task By_Id_ShouldCallDataAccessLayerBy_Id()
        {
            // Arrange
            int userId = 1;

            // Act
            await userLogin.By_Id(userId);

            // Assert
            // Verify that the By_Id method of IUser_Login is called with the specified userId
            mockUserLogin.Verify(its => its.By_Id(userId), Times.Once);
        }

        [Test]
        public async Task Delete_ShouldCallDataAccessLayerDelete()
        {
            // Arrange
            int userId = 1;

            // Act
            await userLogin.Delete(userId);

            // Assert
            // Verify that the Delete method of IUser_Login is called with the specified userId
            mockUserLogin.Verify(its => its.Delete(userId), Times.Once);
        }

        [Test]
        public async Task Save_ShouldCallDataAccessLayerSave()
        {
            // Arrange
            Model.User_Login userData = new Model.User_Login
            {
                 Correct = true,
                  Id = 1,
                   Ip = "127.0.0.1",
                    Logindate= DateTime.Now,
                     Password="",
                      User_Name="abc@1234"
            };

            // Act
            await userLogin.Save(userData);

            // Assert
            // Verify that the Save method of IUser_Login is called with the specified userData
            mockUserLogin.Verify(its => its.Save(userData), Times.Once);
        }
    }
}
