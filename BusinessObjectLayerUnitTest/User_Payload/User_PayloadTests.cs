using NUnit.Framework;
using Moq;
using System.Threading.Tasks;
using BusinessObjectLayer.Security;
using BusinessObjectLayer.UserAccount;
using Model;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class UserPayloadTests
    {
        private Mock<IUserToken> _mockUserToken;
        private Mock<DataAccessLayer.IUserAccess_Payload> _mockUserAccessPayload;
        private Mock<DataAccessLayer.IUser_Preferences> _mockUser_Preferences;
        private User_Payload _userPayload;

        [SetUp]
        public void Setup()
        {
            _mockUserToken = new Mock<IUserToken>();
            _mockUserAccessPayload = new Mock<DataAccessLayer.IUserAccess_Payload>();
            _mockUser_Preferences = new Mock<DataAccessLayer.IUser_Preferences>();
            _userPayload = new User_Payload(_mockUserToken.Object, _mockUser_Preferences.Object, _mockUserAccessPayload.Object);
        }

        [Test]
        public async Task GetUser_WhenUserTokenReturnsValidUser_ShouldReturnUserAccessPayload()
        {
            // Arrange
            var mockUser = new Model.User { Id = 1 };
            var expectedPayload = new Model.UserAccess_Payload();
            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(mockUser);
            _mockUserAccessPayload.Setup(x => x.userAccess_Payload(1)).ReturnsAsync(expectedPayload);

            // Act
            var result = await _userPayload.GetUser();

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result, Is.EqualTo(expectedPayload));
        }

        [Test]
        public async Task GetUser_WhenUserTokenReturnsNull_ShouldReturnEmptyUserAccessPayload()
        {
            // Arrange
            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync((Model.User)null);

            // Act
            var result = await _userPayload.GetUser();

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.NavigationBar, Is.Null);
        }

        [Test]
        public async Task GetUser_WhenUserIdIsNull_ShouldReturnEmptyUserAccessPayload()
        {
            // Arrange
            var mockUser = new Model.User { Id = null };
            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(mockUser);

            // Act
            var result = await _userPayload.GetUser();

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.NavigationBar, Is.Null);
        }

        [Test]
        public async Task GetUser_ByUserId_ShouldReturnUserAccessPayload()
        {
            // Arrange
            var expectedPayload = new Model.UserAccess_Payload();
            _mockUserAccessPayload.Setup(x => x.userAccess_Payload(1)).ReturnsAsync(expectedPayload);

            // Act
            var result = await _userPayload.GetUser(1);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result, Is.EqualTo(expectedPayload));
        }
    }
}

//using System.Threading.Tasks;
//using BusinessObjectLayer.UserAccount;
//using BusinessObjectLayer.Security;
//using Moq;
//using NUnit.Framework;

//namespace BusinessObjectLayer.Tests.UserAccount
//{
//    [TestFixture]
//    public class User_PayloadTests
//    {
//        private Mock<IUserToken> mockUserToken;
//        private Mock<IUserAccess_Payload> mockUserAccessPayload;
//        private User_Payload userPayload;

//        [SetUp]
//        public void Setup()
//        {
//            mockUserToken = new Mock<IUserToken>();
//            mockUserAccessPayload = new Mock<IUserAccess_Payload>();
//            //userPayload = new User_Payload(mockUserToken.Object, mockUserAccessPayload.Object);
//        }

//        [Test]
//        public async Task GetUser_WithValidUser_ReturnsUserPayload()
//        {
//            // Arrange
//            var userId = 123; // Replace with the valid user ID
//            var user = new Model.User { Id = userId };
//            var userAccessPayload = new Model.UserAccess_Payload
//            {                 
//                Pageaccessjson = "[{\"Title\": \"Page 1\"}, {\"Title\": \"Page 2\"}]",
//                Usermerchantterminalsjson = "[{\"Merchant\": \"Merchant 1\"}, {\"Merchant\": \"Merchant 2\"}]"
//            };

//            mockUserToken.Setup(m => m.GetUser()).ReturnsAsync(user);
//            mockUserAccessPayload.Setup(m => m.userAccess_Payload(userId)).ReturnsAsync(userAccessPayload);

//            // Act
//            var result = await userPayload.GetUser();

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.IsNotNull(result.NavigationBar);
//            Assert.AreEqual(2, result.NavigationBar.Count);
//            Assert.IsNotNull(result.Merchant_Terminal_Access);
//            Assert.AreEqual(2, result.Merchant_Terminal_Access.Count);
//        }

//        [Test]
//        public async Task GetUser_WithInvalidUser_ReturnsEmptyUserPayload()
//        {
//            // Arrange
//            mockUserToken.Setup(m => m.GetUser()).ReturnsAsync((Model.User)null);

//            // Act
//            var result = await userPayload.GetUser();

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.IsNull(result.NavigationBar);
//            Assert.IsNull(result.Merchant_Terminal_Access);
//        }

//        [Test]
//        public async Task GetUser_WithNullUserAccessPayload_ReturnsEmptyUserPayload()
//        {
//            // Arrange
//            var userId = 123; // Replace with the valid user ID
//            var user = new Model.User { Id = userId };

//            mockUserToken.Setup(m => m.GetUser()).ReturnsAsync(user);
//            mockUserAccessPayload.Setup(m => m.userAccess_Payload(userId)).ReturnsAsync((Model.UserAccess_Payload)null);

//            // Act
//            var result = await userPayload.GetUser();

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.IsNull(result.NavigationBar);
//            Assert.IsNull(result.Merchant_Terminal_Access);
//        }
//    }
//}
