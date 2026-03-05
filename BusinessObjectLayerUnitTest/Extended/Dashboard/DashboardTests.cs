using NUnit.Framework;
using Moq;
using System.Threading.Tasks;
using BusinessObjectLayer;
using Model;
using DataAccessLayer;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using BusinessObjectLayer.Security;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Model.ReportViewer;

namespace BusinessObjectLayerUnitTest.DashboardTest
{
    [TestFixture]
    public partial class DashboardTests
    {
        private Mock<IUserToken> _mockUserToken;
        private Mock<DataAccessLayer.IDashboard> _mockDashboardRef;
        private Mock<ILogger<BusinessObjectLayer.Dashboard>> _mockLogger;
        private BusinessObjectLayer.Dashboard _dashboard;

        [SetUp]
        public void SetUp()
        {
            _mockUserToken = new Mock<IUserToken>();
            _mockDashboardRef = new Mock<DataAccessLayer.IDashboard>();
            _mockLogger = new Mock<ILogger<BusinessObjectLayer.Dashboard>>();
            _mockLogger.Setup(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((@object, @type) => true),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()
            ));
            _dashboard = new BusinessObjectLayer.Dashboard(
                _dashboard: _mockDashboardRef.Object,
                userToken: _mockUserToken.Object,
                logger: _mockLogger.Object
            );
        }

        [Test]
        public async Task User_WhenUserTokenIsNull_ReturnsNull()
        {
            // Arrange
            var userId = new Model.User { Id = 1 };
            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(userId);

            // Act
            var result = await _dashboard.User();

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task User_WhenUserIsNotNull_ReturnsDashboard()
        {
            // Arrange
            var userId = new Model.User { Id = 1 };
            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(userId);
            Model.Dashboard expectedDashboard = new Model.Dashboard();
            _mockDashboardRef.Setup(dash => dash.User(It.IsAny<int?>())).ReturnsAsync(expectedDashboard);

            // Act
            var result = await _dashboard.User();

            // Assert
            Assert.That(result, Is.EqualTo(expectedDashboard));
        }

        [Test]
        public async Task User_WhenExceptionThrown_LogsErrorAndReturnsNull()
        {
            // Arrange
            var exception = new System.Exception("Test exception");
            var userId = new Model.User { Id = 1 };
            _mockUserToken.Setup(ut => ut.GetUser()).ThrowsAsync(exception);

            // Act
            var result = await _dashboard.User();

            // Assert
            Assert.That(result, Is.Null);
            _mockLogger.Verify(
                logger => logger.Log(
                    It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((@object, @type) => true),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.AtLeastOnce);
        }

        [Test]
        public async Task User_IsNull_LogsErrorAndReturnsNull()
        {
            // Arrange
            var exception = new System.Exception("Test exception");
            var userId = new Model.User { Id = 1 };
            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(()=> null);

            // Act
            var result = await _dashboard.User();

            // Assert
            Assert.That(result, Is.Null);
            _mockLogger.Verify(
                logger => logger.Log(
                    It.Is<LogLevel>(logLevel => logLevel == LogLevel.Warning),
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((@object, @type) => true),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.AtLeastOnce);
        }
    }
}
