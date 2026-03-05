using System.Threading.Tasks;
using BusinessObjectLayer;
using DataAccessLayer;
using Microsoft.Extensions.Options;
using Moq;
using NUnit.Framework;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class User_Password_ResetTests
    {
        private Mock<DataAccessLayer.IUser_Password_Reset> mockUserPasswordReset;
        private User_Password_Reset userPasswordReset;

        [SetUp]
        public void Setup()
        {
            // Create a mock for the IUser_Password_Reset interface
            mockUserPasswordReset = new Mock<DataAccessLayer.IUser_Password_Reset>();

            // Inject the mock into the User_Password_Reset class
            userPasswordReset = new User_Password_Reset(mockUserPasswordReset.Object);
        }

        [Test]
        public async Task By_User_ID_Active_ShouldCallDataAccessLayerBy_User_ID_Active()
        {
            // Arrange
            int userId = 1;

            // Act
            await userPasswordReset.By_User_ID_Active(userId);

            // Assert
            // Verify that the By_User_ID_Active method of IUser_Password_Reset is called with the specified userId
            mockUserPasswordReset.Verify(its => its.By_User_ID_Active(userId), Times.Once);
        }

        [Test]
        public async Task Generate_ShouldCallDataAccessLayerGenerate()
        {
            // Arrange
            int userId = 1;

            // Act
            await userPasswordReset.Generate(userId);

            // Assert
            // Verify that the Generate method of IUser_Password_Reset is called with the specified userId
            mockUserPasswordReset.Verify(its => its.Generate(userId), Times.Once);
        }

        [Test]
        public async Task Save_ShouldCallDataAccessLayerSave()
        {
            // Arrange
            Model.User_Password_Reset userData = new Model.User_Password_Reset
            {
                 Active = true,
                  Date_Added = DateTime.UtcNow,
                   Date_Changed= DateTime.UtcNow,
                    Id= 1,
                     Reset_Uid= Guid.NewGuid().ToString(),
                      User_Id = 0
            };

            // Act
            await userPasswordReset.Save(userData);

            // Assert
            // Verify that the Save method of IUser_Password_Reset is called with the specified userData
            mockUserPasswordReset.Verify(its => its.Save(userData), Times.Once);
        }
    }
}
