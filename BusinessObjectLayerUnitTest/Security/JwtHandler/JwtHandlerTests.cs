
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using BusinessObjectLayer.Security.JWT;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class JwtHandlerTests
    {
        private Mock<DataAccessLayer.IToken> _mockToken;
        private Mock<ILogger<JwtHandler>> _mockLogger;
        private JwtHandler _jwtHandler;
        private String Key = "[&HlwXO%?JB_m4doznQIYrWe3FV>xVn\"1Iy:jJ,Kro)_a+/sDU![-B_QQmgE+suz??HCK)HLDFK[seddo-tSlHLJ}%zRMmaV&=R5AYpkD69}09x:-I;@=>vh9u,*eojR";

        [SetUp]
        public void SetUp()
        {
            _mockToken = new Mock<DataAccessLayer.IToken>();
            _mockLogger = new Mock<ILogger<JwtHandler>>();
            _jwtHandler = new JwtHandler(_mockToken.Object, _mockLogger.Object);
        }

        [Test]
        public async Task GenerateToken_ValidToken_ReturnsTokenAndExpiration()
        {
            // Arrange
            var tokenModel = new Model.Token
            {
                Key = this.Key,
                Lifetime = 30,
                Audience = "audience",
                Issuer = "issuer"
            };

            _mockToken.Setup(t => t.Current()).ReturnsAsync(tokenModel);

            var claims = new List<Claim> { new Claim(ClaimTypes.Name, "Test User") };

            // Act
            var result = await _jwtHandler.GenerateToken(claims);

            // Assert
            Assert.That(result.token, Is.Not.Null);
            Assert.That(result.expiration, Is.Not.Null);
            Assert.That(result.expiration, Is.GreaterThan(DateTime.UtcNow));
        }

        [Test]
        public async Task GenerateToken_InvalidToken_ReturnsNull()
        {
            // Arrange
            _mockToken.Setup(t => t.Current()).ReturnsAsync((Model.Token)null);

            var claims = new List<Claim> { new Claim(ClaimTypes.Name, "Test User") };

            // Act
            var result = await _jwtHandler.GenerateToken(claims);

            // Assert
            Assert.That(result.token, Is.Null);
            Assert.That(result.expiration, Is.Null);
        }

        [Test]
        public async Task GenerateToken_InvalidTokenKey_ReturnsNull()
        {
            // Arrange
            var tokenModel = new Model.Token
            {
                Key = "asd",
                Lifetime = 30,
                Audience = "audience",
                Issuer = "issuer"
            };

            _mockToken.Setup(t => t.Current()).ReturnsAsync(tokenModel);

            var claims = new List<Claim> { new Claim(ClaimTypes.Name, "Test User") };

            // Act
            var result = await _jwtHandler.GenerateToken(claims);

            // Assert
            Assert.That(result.token, Is.Null);
            Assert.That(result.expiration, Is.Null);
        }

        [Test]
        public async Task GenerateToken_ValidateTokenKeyExpNull_Error()
        {
            // Arrange
            var tokenModel = new Model.Token
            {
                Key = null,
                Lifetime = null,
                Audience = "audience",
                Issuer = "issuer"
            };

            _mockToken.Setup(t => t.Current()).ReturnsAsync(tokenModel);

            var claims = new List<Claim> { new Claim(ClaimTypes.Name, "Test User") };

            // Act
            var result = await _jwtHandler.GenerateToken(claims);

            // Assert
            Assert.That(result.token, Is.Null);
            Assert.That(result.expiration, Is.Null);
        }

        [Test]
        public async Task GenerateToken_ValidateTokenNull_Error()
        {
            // Arrange
            _mockToken.Setup(t => t.Current()).ReturnsAsync((Model.Token)null);

            var claims = new List<Claim> { new Claim(ClaimTypes.Name, "Test User") };

            // Act
            var result = await _jwtHandler.GenerateToken(claims);

            // Assert
            Assert.That(result.token, Is.Null);
            Assert.That(result.expiration, Is.Null);
        }


        [Test]
        public async Task GenerateToken_ValidateToken_Error()
        {
            var tokenModel = new Model.Token
            {
                Key = this.Key,
                Lifetime = 30,
                Audience = "audience",
                Issuer = "issuer"
            };

            var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(tokenModel.Key);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Audience = tokenModel.Audience,
                Issuer = tokenModel.Issuer,
                Subject = new ClaimsIdentity(new List<Claim> { new Claim(ClaimTypes.Name, "Test User") }),
                Expires = DateTime.UtcNow.AddMinutes(30),
                SigningCredentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key), Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256Signature)
            };
            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = "Bearer " + tokenHandler.WriteToken(securityToken);
            tokenModel.Key = "invalid";
            _mockToken.Setup(t => t.Current()).ReturnsAsync(tokenModel);

            // Act
            var result = await _jwtHandler.ValidateToken(tokenString);

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public async Task GenerateToken_InvalidInDatabaseToken_ReturnsNull()
        {
            // Arrange
            _mockToken.Setup(t => t.Current()).Throws(new Exception());

            var claims = new List<Claim> { new Claim(ClaimTypes.Name, "Test User") };

            // Act
            var result = await _jwtHandler.GenerateToken(claims);

            // Assert
            Assert.That(result.token, Is.Null);
            Assert.That(result.expiration, Is.Null);
        }

        [Test]
        public async Task ValidateToken_ValidToken_ReturnsTrue()
        {
            // Arrange
            var tokenModel = new Model.Token
            {
                Key = this.Key,
                Lifetime = 30,
                Audience = "audience",
                Issuer = "issuer"
            };

            var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(tokenModel.Key);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Audience = tokenModel.Audience,
                Issuer = tokenModel.Issuer,
                Subject = new ClaimsIdentity(new List<Claim> { new Claim(ClaimTypes.Name, "Test User") }),
                Expires = DateTime.UtcNow.AddMinutes(30),
                SigningCredentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key), Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256Signature)
            };
            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = "Bearer " + tokenHandler.WriteToken(securityToken);

            _mockToken.Setup(t => t.Current()).ReturnsAsync(tokenModel);

            // Act
            var result = await _jwtHandler.ValidateToken(tokenString);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public async Task ValidateToken_InvalidToken_ReturnsFalse()
        {
            // Arrange
            _mockToken.Setup(t => t.Current()).ReturnsAsync((Model.Token)null);

            // Act
            var result = await _jwtHandler.ValidateToken("invalidtoken");

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public async Task ValidateToken_InvalidTokenData_ReturnsFalse()
        {
            // Arrange
            var tokenModel = new Model.Token
            {
                Key = "",
                Lifetime = null,
                Audience = null,
                Issuer = null
            };

            _mockToken.Setup(t => t.Current()).ReturnsAsync(tokenModel);

            // Act
            var result = await _jwtHandler.ValidateToken("invalidtoken");

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public async Task ParseToken_ValidToken_ReturnsClaimsPrincipal()
        {
            // Arrange
            var tokenModel = new Model.Token
            {
                Key = this.Key,
                Lifetime = 30,
                Audience = "audience",
                Issuer = "issuer"
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(tokenModel.Key);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Audience = tokenModel.Audience,
                Issuer = tokenModel.Issuer,
                Subject = new ClaimsIdentity(new List<Claim> { new Claim(ClaimTypes.Name, "Test User") }),
                Expires = DateTime.UtcNow.AddMinutes(30),
                SigningCredentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key), Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256Signature)
            };
            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(securityToken);

            _mockToken.Setup(t => t.Current()).ReturnsAsync(tokenModel);

            // Act
            var result = await _jwtHandler.ParseToken(tokenString);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Identity.IsAuthenticated, Is.True);
        }

        [Test]
        public async Task ParseToken_InvalidToken_ReturnsNull()
        {
            // Arrange
            _mockToken.Setup(t => t.Current()).ReturnsAsync((Model.Token)null);

            // Act
            var result = await _jwtHandler.ParseToken("invalidtoken");

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task ParseToken_InvalidValidTokenKey_ReturnsNull()
        {
            // Arrange
            var tokenModel = new Model.Token
            {
                Key = this.Key,
                Lifetime = 30,
                Audience = "audience",
                Issuer = "issuer"
            };

            var tokenModelInvalid = new Model.Token
            {
                Key = "0123456789",
                Lifetime = 30,
                Audience = "audience",
                Issuer = "issuer"
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(tokenModel.Key);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Audience = tokenModel.Audience,
                Issuer = tokenModel.Issuer,
                Subject = new ClaimsIdentity(new List<Claim> { new Claim(ClaimTypes.Name, "Test User") }),
                Expires = DateTime.UtcNow.AddMinutes(30),
                SigningCredentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key), Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256Signature)
            };
            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(securityToken);

            _mockToken.Setup(t => t.Current()).ReturnsAsync(tokenModelInvalid);

            // Act
            var result = await _jwtHandler.ParseToken(tokenString);

            // Assert
            Assert.That(result, Is.Null);
        }
    }
}
