using NUnit.Framework;
using Moq;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using BusinessObjectLayer.Security;

namespace BusinessObjectLayer.Tests.Security
{
    [TestFixture]
    public class RefreshToken_Tests
    {
        private Mock<IUserToken> mockUserToken;
        private Mock<IHttpContextAccessor> mockHttpContextAccessor;
        private RefreshToken refreshToken;
        private DefaultHttpContext httpContext;

        [SetUp]
        public void SetUp()
        {
            mockUserToken = new Mock<IUserToken>();
            mockHttpContextAccessor = new Mock<IHttpContextAccessor>();

            httpContext = new DefaultHttpContext();
            mockHttpContextAccessor.Setup(h => h.HttpContext).Returns(httpContext);

            refreshToken = new RefreshToken(mockUserToken.Object, mockHttpContextAccessor.Object);
        }

        [Test]
        public async Task Generate_ShouldAddTokenToResponseHeaders_WhenUserIsValid()
        {
            var user = new Model.User { Id = 1 };
            var token = ("generated_token", DateTime.UtcNow.AddHours(1));
            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
            mockUserToken.Setup(ut => ut.GenerateToken(user)).ReturnsAsync(token);

            var result = await refreshToken.Generate();

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.True);
            Assert.That(result.Expiration, Is.EqualTo(token.Item2));
            Assert.That(httpContext.Response.Headers["Authorization"], Is.EqualTo($"Bearer {token.Item1}"));
        }

        [Test]
        public async Task Generate_ShouldSetValidToFalseAndAddErrorMessage_WhenUserIsNull()
        {
            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync((Model.User)null);

            var result = await refreshToken.Generate();

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo("Error in generating Refresh Token"));
        }
    }
}
