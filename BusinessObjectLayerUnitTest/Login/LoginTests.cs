using NUnit.Framework;
using BusinessObjectLayer.Login;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Moq;
using Microsoft.AspNetCore.Http;
using BusinessObjectLayer.UserManagement;
using BusinessObjectLayer.Security;
using System.Diagnostics.CodeAnalysis;
using Model.UserInstance;
using Model;
using Microsoft.Extensions.Logging;
using DataAccessLayer;
using Microsoft.Extensions.Primitives;
using BusinessObjectLayer.Security.JWT;
using Newtonsoft.Json.Linq;
using Twilio.Jwt.AccessToken;

namespace BusinessObjectLayer.Login.Tests
{
    [TestFixture]
    public class LoginTests
    {
        private Mock<IForms> _mockForms;
        private Mock<IAzure> _mockAzure;
        private Mock<IGoogle> _mockGoogle;
        private Login _login;

        [SetUp]
        public void Setup()
        {
            _mockForms = new Mock<IForms>();
            _mockAzure = new Mock<IAzure>();
            _mockGoogle = new Mock<IGoogle>();
            _login = new Login(_mockForms.Object, _mockAzure.Object, _mockGoogle.Object);
        }

        [Test]
        public async Task ValidateForms_ReturnsUserToken()
        {
            // Arrange
            var login = new Forms_Login { /* set properties as needed */ };
            var expectedToken = new Model.UserToken { /* set properties as needed */ };
            _mockForms.Setup(f => f.Validate(It.IsAny<Forms_Login>())).ReturnsAsync(expectedToken);

            // Act
            var result = await _login.ValidateForms(login);

            // Assert
            Assert.That(result, Is.EqualTo(expectedToken));
            _mockForms.Verify(f => f.Validate(login), Times.Once);
        }

        [Test]
        public async Task ValidateAzure_ReturnsUserToken()
        {
            // Arrange
            var expectedToken = new Model.UserToken { /* set properties as needed */ };
            _mockAzure.Setup(a => a.Validate()).ReturnsAsync(expectedToken);

            // Act
            var result = await _login.ValidateAzure();

            // Assert
            Assert.That(result, Is.EqualTo(expectedToken));
            _mockAzure.Verify(a => a.Validate(), Times.Once);
        }

        [Test]
        public async Task ValidateGoogle_ReturnsUserToken()
        {
            // Arrange
            var login = new Google_Login { /* set properties as needed */ };
            var expectedToken = new Model.UserToken { /* set properties as needed */ };
            _mockGoogle.Setup(g => g.Validate(It.IsAny<Google_Login>())).ReturnsAsync(expectedToken);

            // Act
            var result = await _login.ValidateGoogle(login);

            // Assert
            Assert.That(result, Is.EqualTo(expectedToken));
            _mockGoogle.Verify(g => g.Validate(login), Times.Once);
        }
    }
}
