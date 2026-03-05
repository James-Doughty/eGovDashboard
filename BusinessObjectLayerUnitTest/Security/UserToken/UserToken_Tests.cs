using NUnit.Framework;
using Moq;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using System.Threading.Tasks;
using BusinessObjectLayer.Security;
using BusinessObjectLayer.Security.JWT;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BusinessObjectLayer.Tests.Security
{
    [TestFixture]
    public class UserToken_Tests
    {
        private Mock<IJwtHandler> mockJwtHandler;
        private Mock<IHttpContextAccessor> mockHttpContextAccessor;
        private UserToken userToken;

        [SetUp]
        public void SetUp()
        {
            mockJwtHandler = new Mock<IJwtHandler>();
            mockHttpContextAccessor = new Mock<IHttpContextAccessor>();

            userToken = new UserToken(mockJwtHandler.Object, mockHttpContextAccessor.Object);
        }

        [Test]
        public async Task GenerateToken_ShouldReturnTokenAndExpiration_WithValidUserId()
        {
            var userId = 1;
            var token = "generated_token";
            var expiration = DateTime.UtcNow.AddHours(1);

            mockJwtHandler.Setup(j => j.GenerateToken(It.IsAny<IEnumerable<Claim>>(), null))
                          .ReturnsAsync((token, expiration));

            var result = await userToken.GenerateToken(userId, null);

            Assert.That(result.token, Is.EqualTo(token));
            Assert.That(result.expiration, Is.EqualTo(expiration));
        }

        [Test]
        public async Task GenerateTokenUserModel_ShouldReturnTokenAndExpiration_WithValidUserId()
        {
            var userId = 1;
            var token = "generated_token";
            var expiration = DateTime.UtcNow.AddHours(1);

            mockJwtHandler.Setup(j => j.GenerateToken(It.IsAny<IEnumerable<Claim>>(), null))
                          .ReturnsAsync((token, expiration));

            var result = await userToken.GenerateToken(new Model.User() { Id = userId } );

            Assert.That(result.token, Is.EqualTo(token));
            Assert.That(result.expiration, Is.EqualTo(expiration));
        }

        [Test]
        public async Task GenerateToken_ShouldReturnNullTokenAndPastExpiration_WithNullUserId()
        {
            var result = await userToken.GenerateToken(null, null);

            Assert.That(result.token, Is.Null);
            Assert.That(result.expiration, Is.LessThan(DateTime.UtcNow));
        }

        [Test]
        public async Task ValidateToken_ShouldReturnTrue_WhenTokenIsValid()
        {
            var token = "valid_token";

            mockJwtHandler.Setup(j => j.ValidateToken(token)).ReturnsAsync(true);

            var result = await userToken.ValidateToken(token);

            Assert.That(result, Is.True);
        }

        [Test]
        public async Task ValidateToken_ShouldReturnFalse_WhenTokenIsInvalid()
        {
            var token = "invalid_token";

            mockJwtHandler.Setup(j => j.ValidateToken(token)).ReturnsAsync(false);

            var result = await userToken.ValidateToken(token);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task GetUser_ShouldReturnUser_WhenTokenIsValid()
        {
            var token = "valid_token";
            var userId = 1;

            var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
            {
                new Claim("userId", userId.ToString())
            }));

            mockHttpContextAccessor.Setup(h => h.HttpContext.Request.Headers["Authorization"])
                                   .Returns($"Bearer {token}");
            mockJwtHandler.Setup(j => j.ValidateToken(token)).ReturnsAsync(true);
            mockJwtHandler.Setup(j => j.ParseToken(token)).ReturnsAsync(claimsPrincipal);

            var result = await userToken.GetUser();

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(userId));
        }

        [Test]
        public async Task GetUser_ShouldReturnNull_WhenTokenIsInvalid()
        {
            var token = "invalid_token";

            mockHttpContextAccessor.Setup(h => h.HttpContext.Request.Headers["Authorization"])
                                   .Returns($"Bearer {token}");
            mockJwtHandler.Setup(j => j.ValidateToken(token)).ReturnsAsync(false);

            var result = await userToken.GetUser();

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task GetUser_WithToken_ShouldReturnUser_WhenTokenIsValid()
        {
            var token = "valid_token";
            var userId = 1;

            var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
            {
                new Claim("userId", userId.ToString())
            }));

            mockJwtHandler.Setup(j => j.ParseToken(token)).ReturnsAsync(claimsPrincipal);

            var result = await userToken.GetUser(token);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(userId));
        }

        [Test]
        public async Task GetUser_WithToken_ShouldReturnNull_WhenTokenIsInvalid()
        {
            var token = "invalid_token";

            mockJwtHandler.Setup(j => j.ParseToken(token)).Throws(new Exception());

            var result = await userToken.GetUser(token);

            Assert.That(result, Is.Null);
        }
    }
}
