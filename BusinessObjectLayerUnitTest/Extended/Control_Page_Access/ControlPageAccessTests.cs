using NUnit.Framework;
using Moq;
using Microsoft.Extensions.Logging;
using BusinessObjectLayer;
using DataAccessLayer;
using Model;
using System.Collections.Generic;
using System.Threading.Tasks;
using BusinessObjectLayer.Security;

namespace BusinessObjectLayerUnitTest.Extended.Control_Page_Access
{

    [TestFixture]
    public class ControlPageAccessTests
    {
        private Mock<DataAccessLayer.IControl_Page_Access> mockControlPageAccess;
        private Mock<DataAccessLayer.IRole_Page_Access> mockRolePageAccess;
        private Mock<DataAccessLayer.IRole_Control> mockRoleControl;
        private Mock<DataAccessLayer.IRole> mockRole;
        private Mock<DataAccessLayer.IReport_Role> mockReportRole;
        private Mock<IUserToken> mockUserToken;
        private Mock<ILogger<BusinessObjectLayer.Control_Page_Access>> mockLogger;

        private BusinessObjectLayer.Control_Page_Access service;

        [SetUp]
        public void Setup()
        {
            mockControlPageAccess = new Mock<DataAccessLayer.IControl_Page_Access>();
            mockRolePageAccess = new Mock<DataAccessLayer.IRole_Page_Access>();
            mockRoleControl = new Mock<DataAccessLayer.IRole_Control>();
            mockRole = new Mock<DataAccessLayer.IRole>();
            mockReportRole = new Mock<IReport_Role>();
            mockUserToken = new Mock<IUserToken>();
            mockLogger = new Mock<ILogger<BusinessObjectLayer.Control_Page_Access>>();

            service = new BusinessObjectLayer.Control_Page_Access(
                mockControlPageAccess.Object,
                mockRolePageAccess.Object,
                mockRoleControl.Object,
                mockRole.Object,
                mockReportRole.Object,
                mockUserToken.Object,
                mockLogger.Object
            );
        }

        [Test]
        public async Task By_Role_Id_ShouldReturnAccess_WhenRoleExists()
        {
            // Arrange
            int roleId = 1;
            var expectedAccess = new List<Model.Control_Page_Access> { new Model.Control_Page_Access { Id = 1, Access = true } };
            var expectedRole = new Model.Role { Id = roleId, role = "Admin" };

            mockControlPageAccess.Setup(x => x.By_Role_Id(roleId)).ReturnsAsync(expectedAccess);
            mockRole.Setup(x => x.By_Id(roleId)).ReturnsAsync(expectedRole);

            // Act
            var result = await service.By_Role_Id(roleId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Control_Page_Access, Is.EqualTo(expectedAccess));
            Assert.That(result.Role, Is.EqualTo(expectedRole));
        }

        [Test]
        public async Task Save_ShouldReturnValidResult_WhenDataIsCorrect()
        {
            // Arrange
            var role = new Model.Role { Id = 1 };
            var user = new Model.User { Id = 99 };
            var controlAccess = new List<Model.Control_Page_Access>
        {
            new Model.Control_Page_Access
            {
                Id = 1,
                Access = true,
                Control = new List<Control_Page_Access_Control>
                {
                    new Control_Page_Access_Control { Id = 10, Access = true }
                },
                Report = new List<Report_Page_Access_Control>
                {
                    new Report_Page_Access_Control { Id = 20, Access = true }
                }
            }
        };

            var data = new Role_Control_Page_Access
            {
                Role = role,
                Control_Page_Access = controlAccess
            };

            mockRole.Setup(x => x.Save(role)).ReturnsAsync(role);
            mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(user);
            mockRolePageAccess.Setup(x => x.By_Role_Id(role.Id)).ReturnsAsync(new List<Model.Role_Page_Access>());
            mockRoleControl.Setup(x => x.By_Role_Id(role.Id)).ReturnsAsync(new List<Model.Role_Control>());
            mockReportRole.Setup(x => x.By_Role_Id(role.Id)).ReturnsAsync(new List<Model.Report_Role>());
            mockControlPageAccess.Setup(x => x.By_Role_Id(role.Id)).ReturnsAsync(controlAccess);

            // Act
            var result = await service.Save(data);

            // Assert
            Assert.That(result.Valid, Is.True);
            Assert.That(result.Object, Is.Not.Null);
        }

        [Test]
        public async Task Save_ShouldReturnInvalid_WhenUserTokenIsMissing()
        {
            // Arrange
            var role = new Model.Role { Id = 1 };
            var data = new Role_Control_Page_Access
            {
                Role = role,
                Control_Page_Access = new List<Model.Control_Page_Access>()
            };

            mockRole.Setup(x => x.Save(role)).ReturnsAsync(role);
            mockUserToken.Setup(x => x.GetUser()).ReturnsAsync((Model.User)null);

            // Act
            var result = await service.Save(data);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Exception, Is.EqualTo("Missing User Token"));
        }

        [Test]
        public async Task Save_ShouldReturnInvalid_WhenControlPageAccessIsNull()
        {
            // Arrange
            var role = new Model.Role { Id = 1 };
            var user = new Model.User { Id = 99 };
            var data = new Role_Control_Page_Access
            {
                Role = role,
                Control_Page_Access = null
            };

            mockRole.Setup(x => x.Save(role)).ReturnsAsync(role);
            mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(user);

            // Act
            var result = await service.Save(data);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Exception, Is.EqualTo("Missing Controll Page Access"));
        }

        [Test]
        public async Task Save_ShouldCatchException_AndReturnError()
        {
            // Arrange
            var role = new Model.Role { Id = 1 };
            var data = new Role_Control_Page_Access
            {
                Role = role,
                Control_Page_Access = new List<Model.Control_Page_Access>()
            };

            mockRole.Setup(x => x.Save(role)).ThrowsAsync(new Exception("DB error"));

            // Act
            var result = await service.Save(data);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Exception, Is.EqualTo("DB error"));
        }
    }
}
