using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Azure;
using BusinessObjectLayer;
using BusinessObjectLayer.Security;
using Moq;
using NUnit.Framework;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class GridTransactionTest
    {
        [Test]
        public async Task Search_ValidUser_ReturnsGridTransactionResults()
        {
            // Arrange
            //var gridTransactionMock = new Mock<IGridTransaction>();
            var userTokenMock = new Mock<IUserToken>();
            var gridTransactionMock = new Mock<DataAccessLayer.IGridTransaction>();

            // Mock the userToken.GetUser method to return a valid user
            var validUser = new Model.User { Id = 1 };
            userTokenMock.Setup(u => u.GetUser()).ReturnsAsync(validUser);

            // Mock the gridTransaction.Search method to return some test results
            var testResults = new List<Model.GridTransaction>
            {
                new Model.GridTransaction { Id = 1, Totalamount = 100.0m },
                new Model.GridTransaction { Id = 2, Totalamount = 100.0m }
            };
            //gridTransactionMock.Setup(gt => gt.Search(
            //    It.IsAny<DateTime?>(),
            //    It.IsAny<DateTime?>(),
            //    It.IsAny<string?>(),
            //    It.IsAny<int?>(),
            //    It.IsAny<int?>(),
            //    It.IsAny<int?>(),
            //    It.IsAny<string?>(),
            //    It.IsAny<string?>(),
            //    It.IsAny<string?>(),
            //    It.IsAny<decimal?>(),
            //    It.IsAny<decimal?>(),
            //    It.IsAny<string?>()
            //    )).ReturnsAsync(testResults);

            //var gridTransactions = new GridTransaction(gridTransactionMock.Object, userTokenMock.Object);
            //var searchCriteria = new Model.GridTransaction_Search();

            //// Act
            //var results = await gridTransactions.Search(searchCriteria);

            //// Assert
            //Assert.IsNotNull(results);
            //Assert.AreEqual(2, results.Count);
            //Assert.AreEqual(1, results[0].Id);
            //Assert.AreEqual(100.0m, results[0].Totalamount);
            //Assert.AreEqual(2, results[1].Id);
            //Assert.AreEqual(100.0m, results[1].Totalamount);
        }

        [Test]
        public async Task Search_InvalidUser_ReturnsNull()
        {
            // Arrange
            var gridTransactionMock = new Mock<DataAccessLayer.IGridTransaction>();
            var userTokenMock = new Mock<IUserToken>();

            // Mock the userToken.GetUser method to return null (invalid user)
            userTokenMock.Setup(u => u.GetUser()).ReturnsAsync((Model.User)null);

            //var gridTransactions = new GridTransaction(gridTransactionMock.Object, userTokenMock.Object);
            //var searchCriteria = new Model.GridTransaction_Search();

            // Act
            //var results = await gridTransactions.Search(searchCriteria);

            // Assert
            //Assert.IsNull(results);
        }

        [Test]
        public async Task Search_ExceptionThrown_ReturnsNull()
        {
            // Arrange
            var gridTransactionMock = new Mock<DataAccessLayer.IGridTransaction>();
            var userTokenMock = new Mock<IUserToken>();

            // Mock the userToken.GetUser method to throw an exception
            userTokenMock.Setup(u => u.GetUser()).ThrowsAsync(new Exception("Test exception"));

            //var gridTransactions = new GridTransaction(gridTransactionMock.Object, userTokenMock.Object);
            //var searchCriteria = new Model.GridTransaction_Search();

            //// Act
            //var results = await gridTransactions.Search(searchCriteria);

            //// Assert
            //Assert.IsNull(results);
        }
    }
}
