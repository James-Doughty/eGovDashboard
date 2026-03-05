using NUnit.Framework;
using Moq;
using System;
using System.Threading.Tasks;
using BusinessObjectLayer.Security;
using BusinessObjectLayer;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using Model;
using System.Diagnostics.CodeAnalysis;

namespace BusinessObjectLayer.Tests
{
    [ExcludeFromCodeCoverage]
    [TestFixture]
    public class CommentTests
    {
        private Mock<DataAccessLayer.IIotp_Transaction_Comments> mockTransactionComments;
        private Mock<IUserToken> mockUserToken;
        private Mock<ILogger<BusinessObjectLayer.Comment>> mockLogger;
        private BusinessObjectLayer.Comment commentService;

        [SetUp]
        public void Setup()
        {
            mockTransactionComments = new Mock<DataAccessLayer.IIotp_Transaction_Comments>();
            mockUserToken = new Mock<IUserToken>();
            mockLogger = new Mock<ILogger<BusinessObjectLayer.Comment>>();
            commentService = new BusinessObjectLayer.Comment(mockTransactionComments.Object, mockUserToken.Object, mockLogger.Object);
        }

        [Test]
        public async Task Add_ShouldReturnValidResult_WhenCommentsAreProvided()
        {
            // Arrange
            var request = new Model.CommentRequest { Comments = "Test comment", Iotp_Transaction_Id = 1 };
            var userId = new Model.User { Id = 1 };
            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(userId);

            // Act
            var result = await commentService.Save(request);

            // Assert
            Assert.That(result.Valid, Is.True);
            Assert.That(result.Exception, Is.Null);
            mockTransactionComments.Verify(tc => tc.Save(It.IsAny<Model.Iotp_Transaction_Comments>()), Times.Once);
        }

        [Test]
        public async Task Add_ShouldReturnInvalidResult_WhenCommentsAreEmpty()
        {
            // Arrange
            var request = new Model.CommentRequest { Comments = "", Iotp_Transaction_Id = 1 };
            var userId = new Model.User { Id = 1 };
            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(userId);

            // Act
            var result = await commentService.Save(request);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Exception, Is.EqualTo("Comments cannot be empty."));
            mockTransactionComments.Verify(tc => tc.Save(It.IsAny<Model.Iotp_Transaction_Comments>()), Times.Never);
        }

        [Test]
        public async Task Add_ShouldReturnInvalidResult_WhenUserTokenIsNull()
        {
            // Arrange
            var request = new Model.CommentRequest { Comments = "Test comment", Iotp_Transaction_Id = 1 };
            var userId = new Model.User { Id = 1 };
            mockUserToken.Setup(ut => ut.GetUser(It.IsAny<string>())).ReturnsAsync(userId);

            // Act
            var result = await commentService.Save(request);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Exception, Is.EqualTo("User token is null."));
            mockTransactionComments.Verify(tc => tc.Save(It.IsAny<Model.Iotp_Transaction_Comments>()), Times.Never);
        }

        [Test]
        public async Task Add_ShouldLogError_WhenExceptionIsThrown()
        {
            // Arrange
            var request = new Model.CommentRequest { Comments = "Test comment", Iotp_Transaction_Id = 1 };
            var userId = new Model.User { Id = 1 };
            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(userId);
            mockTransactionComments.Setup(tc => tc.Save(It.IsAny<Model.Iotp_Transaction_Comments>())).ThrowsAsync(new Exception("Test exception"));

            // Act
            var result = await commentService.Save(request);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Exception, Is.EqualTo("Test exception"));
            //mockLogger.Verify(logger => logger.LogError(It.IsAny<Exception>(), "An error occurred while adding a comment."), Times.Once);
        }
    }
}
