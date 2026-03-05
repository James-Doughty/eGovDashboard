using System;
using System.Threading.Tasks;
using Moq;
using NUnit.Framework;
using BusinessObjectLayer;
using Model;


namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class Iotp_Transaction_CommentsTests
    {
        private Mock<DataAccessLayer.IIotp_Transaction_Comments> _mockTransactionCommentsDataAccess;
        private Mock<BusinessObjectLayer.Security.IUserToken> _mockUserToken;
        private Iotp_Transaction_Comments _transactionComments;

        [SetUp]
        public void Setup()
        {
            // Initialize the mock object
            _mockTransactionCommentsDataAccess = new Mock<DataAccessLayer.IIotp_Transaction_Comments>();
            _mockUserToken = new Mock<BusinessObjectLayer.Security.IUserToken>();

            // Initialize the class under test with mocked dependencies
            _transactionComments = new Iotp_Transaction_Comments(_mockTransactionCommentsDataAccess.Object, _mockUserToken.Object);

            var user = new Model.User { Id = 100 };

            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
        }

        [Test]
        public async Task Save_ShouldReturnExpectedResult()
        {
            // Arrange
            var testComment = new Model.Iotp_Transaction_Comments
            {
                Id = 1,
                Iotp_Transaction_Id = 1001,
                Comments = "Test Comment",
                Time_Stamp = DateTime.UtcNow,
                User_Id_Stamp = 101
            };

            _mockTransactionCommentsDataAccess.Setup(m => m.Save(testComment)).ReturnsAsync(testComment);

            // Act
            var result = await _transactionComments.Save(testComment);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Valid, Is.True);
            var obj = (Model.Iotp_Transaction_Comments)(result.Object);
            Assert.That(obj.Id, Is.EqualTo(testComment.Id), "Comment ID should match the expected value");
            Assert.That(obj.Iotp_Transaction_Id, Is.EqualTo(testComment.Iotp_Transaction_Id), "Transaction ID should match the expected value");
            Assert.That(obj.Comments, Is.EqualTo(testComment.Comments), "Comments should match the expected value");
            Assert.That(obj.Time_Stamp, Is.EqualTo(testComment.Time_Stamp), "Timestamp should match the expected value");
            Assert.That(obj.User_Id_Stamp, Is.EqualTo(testComment.User_Id_Stamp), "User ID Stamp should match the expected value");
        }

        [Test]
        public async Task Save_ShouldThrowException_WhenDataAccessFails()
        {
            // Arrange
            var testComment = new Model.Iotp_Transaction_Comments
            {
                Id = 1,
                Iotp_Transaction_Id = 1001,
                Comments = "Test Comment",
                Time_Stamp = DateTime.UtcNow,
                User_Id_Stamp = 101
            };

            _mockTransactionCommentsDataAccess
                .Setup(m => m.Save(testComment))
                .ThrowsAsync(new Exception("Data access error"));

            // Act
            var result = await _transactionComments.Save(testComment);
            Assert.That(result.Valid, Is.False);
        }
    }
}
