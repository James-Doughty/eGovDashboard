using NUnit.Framework;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using BusinessObjectLayer;
using BusinessObjectLayer.Security;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class GridUserTests
    {
        private Mock<DataAccessLayer.IGridUser> mockDataAccessLayer;
        private Mock<IUserToken> mockUserToken;
        private Mock<ILogger<GridUser>> mockLogger;
        private GridUser gridUser;
        private Model.GridUser_Search searchCriteria;
        private Model.GridUser testUser;

        [SetUp]
        public void Setup()
        {
            // Initialize mocks
            mockDataAccessLayer = new Mock<DataAccessLayer.IGridUser>();
            mockUserToken = new Mock<IUserToken>();
            mockLogger = new Mock<ILogger<GridUser>>();

            // Initialize GridUser with mocks
            gridUser = new GridUser(mockDataAccessLayer.Object);
            // Initialize GridUser with mocks
            gridUser = new GridUser(mockDataAccessLayer.Object, mockUserToken.Object, mockLogger.Object);

            // Set up test data
            searchCriteria = new Model.GridUser_Search
            {
                PageNumber = 1,
                PageSize = 10,
                SortColumn = "FirstName",
                SortDirection = "asc",
                FilterFirst = "John",
                FilterLast = "Doe",
                FilterEmail = "john.doe@example.com",
                FilterRole = 1,
                FilterStatus = 1,
                UserId = 1
            };

            testUser = new Model.GridUser
            {
                Id = 1,
                First = "John",
                Last = "Doe",
                Email = "john.doe@example.com",
                Role = "TestRole",
                Status = "Status"
            };
        }

        //[Test]
        //public async Task Search_WithValidUser_ReturnsUserList()
        //{
        //    // Arrange
        //    var userList = new List<Model.GridUser> { testUser };
        //    var userId = new Model.User { Id = 1 };
        //    mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(userId);
        //    mockDataAccessLayer.Setup(x => x.Search(It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<int?>()))
        //        .ReturnsAsync(userList);

        //    // Act
        //    var result = await gridUser.Search(searchCriteria);

        //    // Assert
        //    Assert.That(result, Is.Not.Null);
        //    Assert.That(result, Is.EqualTo(userList));
        //}

        [Test]
        public async Task Search_WithNullUserToken_ReturnsNull()
        {
            // Arrange
            var gridUserWithoutToken = new GridUser(mockDataAccessLayer.Object, null, mockLogger.Object);

            // Act
            var result = await gridUserWithoutToken.Search(searchCriteria);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task Search_WithInvalidUser_ReturnsNull()
        {
            // Arrange
            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(() => null);

            // Act
            var result = await gridUser.Search(searchCriteria);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task Search_WithException_LogsErrorAndReturnsNull()
        {
            // Arrange
            mockUserToken.Setup(x => x.GetUser()).ThrowsAsync(new System.Exception("Test exception"));

            // Act
            var result = await gridUser.Search(searchCriteria);

            // Assert
            Assert.That(result, Is.Null);
        }
    }
}
