using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using NUnit.Framework;
using BusinessObjectLayer;
using Model;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class UserAccess_PayloadTests
    {
        private Mock<DataAccessLayer.IUserAccess_Payload> _mockDataAccess;
        private UserAccess_Payload _userAccessPayload;

        [SetUp]
        public void Setup()
        {
            // Initialize the mock object
            _mockDataAccess = new Mock<DataAccessLayer.IUserAccess_Payload>();

            // Initialize the class under test with mocked dependencies
            _userAccessPayload = new UserAccess_Payload(_mockDataAccess.Object);
        }

        [Test]
        public async Task userAccess_Payload_ShouldReturnExpectedPayload()
        {
            // Arrange
            int testUserId = 1;
            var expectedPayload = new Model.UserAccess_Payload
            {
                Password_Expired = false,
                Pageaccessjson = "[{\"id\":1,\"friendly_Name\":\"Dashboard\",\"url\":\"/dashboard\",\"order\":1}]",
                Usermerchantterminalsjson = "[{\"id\":1,\"mid\":\"MID123\",\"merchant_Name\":\"Merchant A\",\"terminals\":[]}]",
                Securityjson = "[{\"control\":\"Admin\",\"id\":1,\"access\":true}]"
            };

            _mockDataAccess
                .Setup(m => m.userAccess_Payload(testUserId))
                .ReturnsAsync(expectedPayload);

            // Act
            var result = await _userAccessPayload.userAccess_Payload(testUserId);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Password_Expired, Is.False, "Password_Expired should match the expected value");

            // Validate NavigationBar deserialization
            Assert.That(result.NavigationBar, Is.Not.Null, "NavigationBar should not be null");
            Assert.That(result.NavigationBar?.Count, Is.EqualTo(1), "NavigationBar count should match");
            Assert.That(result.NavigationBar?[0].Friendly_Name, Is.EqualTo("Dashboard"), "NavigationBar item name should match");

            // Validate Merchant_Terminal_Access deserialization
            Assert.That(result.Merchant_Terminal_Access, Is.Not.Null, "Merchant_Terminal_Access should not be null");
            Assert.That(result.Merchant_Terminal_Access?.Count, Is.EqualTo(1), "Merchant_Terminal_Access count should match");
            Assert.That(result.Merchant_Terminal_Access?[0].MID, Is.EqualTo("MID123"), "Merchant MID should match");

            // Validate UserAccessControl deserialization
            Assert.That(result.UserAccessControl, Is.Not.Null, "UserAccessControl should not be null");
            Assert.That(result.UserAccessControl?.Count, Is.EqualTo(1), "UserAccessControl count should match");
            Assert.That(result.UserAccessControl?[0].Control, Is.EqualTo("Admin"), "UserAccessControl control should match");
        }

        [Test]
        public async Task userAccess_Payload_ShouldReturnNull_WhenNoDataExists()
        {
            // Arrange
            int testUserId = 1;

            _mockDataAccess
                .Setup(m => m.userAccess_Payload(testUserId))
                .ReturnsAsync((Model.UserAccess_Payload)null);

            // Act
            var result = await _userAccessPayload.userAccess_Payload(testUserId);

            // Assert
            Assert.That(result, Is.Null, "Result should be null when no data exists for the user");
        }

        [Test]
        public void userAccess_Payload_ShouldThrowException_WhenDataAccessFails()
        {
            // Arrange
            int testUserId = 1;

            _mockDataAccess
                .Setup(m => m.userAccess_Payload(testUserId))
                .ThrowsAsync(new Exception("Data access error"));

            // Act & Assert
            Assert.ThrowsAsync<Exception>(
                async () => await _userAccessPayload.userAccess_Payload(testUserId),
                "Calling userAccess_Payload should throw an exception when the data access layer fails"
            );
        }
    }
}
