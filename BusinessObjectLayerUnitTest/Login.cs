//using BusinessObjectLayer.Login;
//using Microsoft.AspNetCore.Http;
//using Microsoft.Extensions.Options;
//using Microsoft.IdentityModel.Protocols.WSIdentity;
//using Moq;
//using NUnit.Framework;
//using System.Diagnostics.CodeAnalysis;
//using System.Security.Claims;
//using System.Threading.Tasks;


//namespace BusinessObjectLayer.Tests.Login.JWT
//{
//    [TestFixture]
//    [ExcludeFromCodeCoverage]
//    public class LoginTests
//    {
//        private Mock<IForms> formsMock;
//        private Mock<IAzure> azureMock;
//        private Mock<IGoogle> googleMock;
//        private BusinessObjectLayer.Login.ILogin login;

//        [SetUp]
//        public void SetUp()
//        {
//            this.formsMock = new Mock<IForms>();
//            this.azureMock = new Mock<IAzure>();
//            this.googleMock = new Mock<IGoogle>();

//            login = new BusinessObjectLayer.Login.Login(
//                formsMock.Object,
//                azureMock.Object,
//                googleMock.Object
//            );
//        }

//        [Test]
//        public async Task ValidateForms_Should_Return_UserToken()
//        {
//            // Arrange
//            var login = new Model.Forms_Login();

//            // Mock the dependency
//            formsMock.Setup(f => f.Validate(It.IsAny<Model.Forms_Login>())).ReturnsAsync(new Model.UserToken());

//            // Act
//            var result = await this.login.ValidateForms(login);

//            // Assert
//            // Add your assertions here to verify the behavior and expected results
//            formsMock.Verify(f => f.Validate(login), Times.Once);
//            // Example assertion: Assert that the returned UserToken is not null
//            Assert.NotNull(result);
//        }

//        [Test]
//        public async Task ValidateAzure_Should_Return_UserToken()
//        {
//            // Arrange
//            var login = new Model.Azure_Login();

//            // Mock the dependency
//            azureMock.Setup(a => a.Validate()).ReturnsAsync(new Model.UserToken());

//            // Act
//            var result = await this.login.ValidateAzure();

//            // Assert
//            // Add your assertions here to verify the behavior and expected results
//            azureMock.Verify(a => a.Validate(), Times.Once);
//            // Example assertion: Assert that the returned UserToken is not null
//            Assert.NotNull(result);
//        }

//        public async Task ValidateGoogle_Should_Return_UserToken()
//        {
//            // Arrange
//            var login = new Model.Google_Login();

//            // Mock the dependency
//            googleMock.Setup(g => g.Validate(It.IsAny<Model.Google_Login>())).ReturnsAsync(new Model.UserToken());

//            // Act
//            var result = await this.login.ValidateGoogle(login);

//            // Assert
//            // Add your assertions here to verify the behavior and expected results
//            googleMock.Verify(g => g.Validate(login), Times.Once);
//            // Example assertion: Assert that the returned UserToken is not null
//            Assert.NotNull(result);
//        }
//    }
//}