using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using BusinessObjectLayer;
using Model;
using BusinessObjectLayer.Security;

namespace BusinessObjectLayerUnitTest.Extended.Role_Rights
{
    [TestFixture]
    public class Role_RightsTests
    {
        private Mock<IUserToken> _mockUserToken;
        private Mock<DataAccessLayer.IRole> _mockRole;
        private Mock<DataAccessLayer.IRight> _mockRight;
        private Mock<DataAccessLayer.IRole_Right> _mockRoleRight;
        private Mock<ILogger<BusinessObjectLayer.Role_Rights>> _mockLogger;
        private BusinessObjectLayer.Role_Rights _sut;

        [SetUp]
        public void SetUp()
        {
            _mockUserToken = new Mock<IUserToken>();
            _mockRole = new Mock<DataAccessLayer.IRole>();
            _mockRight = new Mock<DataAccessLayer.IRight>();
            _mockRoleRight = new Mock<DataAccessLayer.IRole_Right>();
            _mockLogger = new Mock<ILogger<BusinessObjectLayer.Role_Rights>>();

            _sut = new BusinessObjectLayer.Role_Rights(
                _mockUserToken.Object,
                _mockRole.Object,
                _mockRight.Object,
                _mockRoleRight.Object,
                _mockLogger.Object
            );
        }

        [Test]
        public async Task By_Role_Id_ReturnsExpectedRights_WhenRoleIdIsValid()
        {
            // Arrange
            var roleId = 1;
            var rights = new List<Model.Right>
            {
                new Model.Right { Id = 1, Description = "View" },
                new Model.Right { Id = 2, Description = "Edit" }
            };
            var roleRights = new List<Model.Role_Right>
            {
                new Model.Role_Right { Right_Id = 1, Role_Id = roleId }
            };
            var role = new Model.Role { Id = roleId, role = "Admin" };

            _mockRight.Setup(x => x.List()).ReturnsAsync(rights);
            _mockRole.Setup(x => x.By_Id(roleId)).ReturnsAsync(role);
            _mockRoleRight.Setup(x => x.By_Role_Id(roleId)).ReturnsAsync(roleRights);

            // Act
            var result = await _sut.By_Role_Id(roleId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Role.Id, Is.EqualTo(roleId));
            Assert.That(result.Role_Right_Access, Has.Count.EqualTo(2));
            Assert.That(result.Role_Right_Access[0].Access, Is.True);
            Assert.That(result.Role_Right_Access[1].Access, Is.False);
        }

        [Test]
        public async Task By_Role_Id_ReturnsAllRightsWithAccessFalse_WhenRoleIdIsNull()
        {
            // Arrange
            var rights = new List<Model.Right>
            {
                new Model.Right { Id = 1, Description = "View" },
                new Model.Right { Id = 2, Description = "Edit" }
            };
            _mockRight.Setup(x => x.List()).ReturnsAsync(rights);

            // Act
            var result = await _sut.By_Role_Id(null);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Role_Right_Access, Has.Count.EqualTo(2));
            Assert.That(result.Role_Right_Access[0].Access, Is.False);
            Assert.That(result.Role_Right_Access[1].Access, Is.False);
        }

        [Test]
        public async Task Save_ReturnsInvalidResult_WhenUserTokenIsNull()
        {
            // Arrange
            var sut = new BusinessObjectLayer.Role_Rights(
                null,
                _mockRole.Object,
                _mockRight.Object,
                _mockRoleRight.Object,
                _mockLogger.Object
            );
            var data = new Model.Role_Rights_Access { Role = new Model.Role { Id = 1 } };

            // Act
            var result = await sut.Save(data);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Exception, Is.EqualTo("UserToken service is not available."));
        }

        [Test]
        public async Task Save_ReturnsInvalidResult_WhenUserIsNull()
        {
            // Arrange
            var data = new Model.Role_Rights_Access { Role = new Model.Role { Id = 1 } };
            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync((Model.User)null);

            // Act
            var result = await _sut.Save(data);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Exception, Is.EqualTo("Invalid user or data."));
        }

        [Test]
        public async Task Save_ReturnsInvalidResult_WhenRoleRightsAccessIsNull()
        {
            // Arrange
            var user = new Model.User { Id = 99 };
            var data = new Model.Role_Rights_Access { Role = new Model.Role { Id = 1 }, Role_Right_Access = null };
            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(user);

            // Act
            var result = await _sut.Save(data);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Exception, Is.EqualTo("No Role Rights Access data provided."));
        }

        [Test]
        public async Task Save_DeletesAndSavesRights_AsExpected()
        {
            // Arrange
            var user = new Model.User { Id = 99 };
            var roleId = 1;
            var rights = new List<Model.Right>
            {
                new Model.Right { Id = 1, Description = "View" },
                new Model.Right { Id = 2, Description = "Edit" }
            };
            var roleRights = new List<Model.Role_Right>
            {
                new Model.Role_Right { Right_Id = 1, Role_Id = roleId }
            };
            var data = new Model.Role_Rights_Access
            {
                Role = new Model.Role { Id = roleId },
                Role_Right_Access = new List<Role_Right_Access>
                {
                    new Model.Role_Right_Access { Id = 1, Access = false }, // Should delete
                    new Model.Role_Right_Access { Id = 2, Access = true }   // Should save
                }
            };

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(user);
            _mockRoleRight.Setup(x => x.By_Role_Id(roleId)).ReturnsAsync(roleRights);
            _mockRoleRight.Setup(x => x.Delete(roleId, 1, user.Id)).ReturnsAsync(true).Verifiable();
            _mockRoleRight.Setup(x => x.Save(It.Is<Model.Role_Right>(r => r.Right_Id == 2 && r.Role_Id == roleId && r.User_Id_Stamp == user.Id)))
                .ReturnsAsync(new Model.Role_Right { Right_Id = 2, Role_Id = roleId, User_Id_Stamp = user.Id }).Verifiable();
            _mockRole.Setup(x => x.By_Id(roleId)).ReturnsAsync(new Model.Role { Id = roleId });
            _mockRight.Setup(x => x.List()).ReturnsAsync(rights);

            // Act
            var result = await _sut.Save(data);

            // Assert
            _mockRoleRight.Verify(x => x.Delete(roleId, 1, user.Id), Times.Once);
            _mockRoleRight.Verify(x => x.Save(It.Is<Model.Role_Right>(r => r.Right_Id == 2 && r.Role_Id == roleId && r.User_Id_Stamp == user.Id)), Times.Once);
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.True);
            Assert.That(result.Object, Is.Not.Null);
        }

        [Test]
        public async Task Save_ReturnsInvalidResult_WhenExceptionThrown()
        {
            // Arrange
            var user = new Model.User { Id = 99 };
            var data = new Model.Role_Rights_Access { Role = new Model.Role { Id = 1 }, Role_Right_Access = new List<Role_Right_Access>() };
            _mockUserToken.Setup(x => x.GetUser()).ThrowsAsync(new Exception("Test exception"));

            // Act
            var result = await _sut.Save(data);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Exception, Is.EqualTo("An error occurred during Save_Role_Right."));
        }
    }
}