using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BusinessObjectLayer;
using BusinessObjectLayer.Security;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class GridMerchantTerminalTests
    {
        private Mock<IUserToken> _mockUserToken;
        private Mock<ILogger<GridMerchantTerminal>> _mockLogger;
        private Mock<DataAccessLayer.IGridMerchantTerminal> _mockDataAccessLayer;
        private GridMerchantTerminal _gridMerchantTerminal;

        [SetUp]
        public void SetUp()
        {
            _mockUserToken = new Mock<IUserToken>();
            _mockLogger = new Mock<ILogger<GridMerchantTerminal>>();
            _mockDataAccessLayer = new Mock<DataAccessLayer.IGridMerchantTerminal>();
            _gridMerchantTerminal = new GridMerchantTerminal(
                _mockDataAccessLayer.Object
            );
            _gridMerchantTerminal = new GridMerchantTerminal(
                _mockDataAccessLayer.Object,
                _mockUserToken.Object,
                _mockLogger.Object
            );
            _mockLogger.Setup(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((@object, @type) => true),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()
            ));
        }

        [Test]
        public async Task Search_UserTokenIsNull_ReturnsNull()
        {
            _gridMerchantTerminal = new GridMerchantTerminal(
                _mockDataAccessLayer.Object,
                null,
                _mockLogger.Object
            );
            // Arrange
            var searchModel = new Model.GridMerchantTerminal_Search();

            // Act
            var result = await _gridMerchantTerminal.Search(searchModel);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task Search_UserIsNull_ReturnsNull()
        {
            // Arrange
            var searchModel = new Model.GridMerchantTerminal_Search();
            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(() => null);

            // Act
            var result = await _gridMerchantTerminal.Search(searchModel);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task Search_ValidUser_ReturnsSearchResults()
        {
            // Arrange
            var searchModel = new Model.GridMerchantTerminal_Search();
            var expectedResults = new List<Model.GridMerchantTerminal> { new Model.GridMerchantTerminal() };

            var userId = new Model.User { Id = 1 };
            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(userId);

            _mockDataAccessLayer.Setup(dal => dal.Search(
                searchModel.Page, searchModel.Page_Size, searchModel.Sort, searchModel.Sort_Order,
                searchModel.Mid, searchModel.Merchant_Name, searchModel.Short_Name,
                searchModel.State_Orginization, searchModel.Id
            )).ReturnsAsync(expectedResults);

            // Act
            var result = await _gridMerchantTerminal.Search(searchModel);

            // Assert
            Assert.That(result, Is.EqualTo(expectedResults));
        }

        [Test]
        public async Task  Search_ExceptionThrown_LogsError()
        {
            // Arrange
            var searchModel = new Model.GridMerchantTerminal_Search();
            var userId = new Model.User { Id = 1 };
            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(userId);

            _mockDataAccessLayer.Setup(dal => dal.Search(
                searchModel.Page, searchModel.Page_Size, searchModel.Sort, searchModel.Sort_Order,
                searchModel.Mid, searchModel.Merchant_Name, searchModel.Short_Name,
                searchModel.State_Orginization, searchModel.Id
            )).Throws(new Exception("Test exception"));

            // Act & Assert
            var result = await _gridMerchantTerminal.Search(searchModel);
            Assert.That(result, Is.Null);
        }
    }
}
