using System.Threading.Tasks;
using Moq;
using NUnit.Framework;
using BusinessObjectLayer;
using Microsoft.Extensions.Options;
using Model;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class ProfileTests
    {
        private Mock<IProfile_XML> _mockProfileXml;
        private Mock<IOptions<Egov_Configuration>> _mockConfig;
        private Profile _profile;

        [SetUp]
        public void Setup()
        {
            // Initialize mock objects
            _mockProfileXml = new Mock<IProfile_XML>();
            _mockConfig = new Mock<IOptions<Egov_Configuration>>();

            // Set up configuration for XML type
            _mockConfig.Setup(config => config.Value).Returns(new Egov_Configuration { Type = "XML" });

            // Initialize the class under test
            _profile = new Profile(_mockConfig.Object, _mockProfileXml.Object);
        }

        [Test]
        public async Task Store_ShouldProcessWithXml_WhenConfigTypeIsXml()
        {
            // Arrange
            var request = new Profile_Request();
            var expectedResult = new Action_Result { Valid = true };

            _mockProfileXml
                .Setup(xml => xml.ProcessStoreXml(It.IsAny<Profile_Request>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _profile.Store(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.True, "Result should be valid for XML processing");
            _mockProfileXml.Verify(xml => xml.ProcessStoreXml(It.IsAny<Profile_Request>()), Times.Once);
        }

        [Test]
        public async Task Store_ShouldReturnNotImplemented_WhenConfigTypeIsNotXml()
        {
            // Arrange
            _mockConfig.Setup(config => config.Value).Returns(new Egov_Configuration { Type = "Other" });

            var request = new Profile_Request();

            // Act
            var result = await _profile.Store(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.False, "Result should be invalid for non-XML processing");
            Assert.That(result.Message, Is.EqualTo("Not Implemented"), "Result should return 'Not Implemented' message");
        }

        [Test]
        public async Task UnStore_ShouldProcessWithXml_WhenConfigTypeIsXml()
        {
            // Arrange
            var profileId = "test-profile-id";
            var accountId = 123;
            var expectedResult = new Action_Result { Valid = true };

            _mockProfileXml
                .Setup(xml => xml.ProcessUnStoreXml(It.IsAny<string>(), It.IsAny<int?>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _profile.UnStore(profileId, accountId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.True, "Result should be valid for XML unstore processing");
            _mockProfileXml.Verify(xml => xml.ProcessUnStoreXml(profileId, accountId), Times.Once);
        }

        [Test]
        public async Task UnStore_ShouldReturnNotImplemented_WhenConfigTypeIsNotXml()
        {
            // Arrange
            _mockConfig.Setup(config => config.Value).Returns(new Egov_Configuration { Type = "Other" });

            var profileId = "test-profile-id";
            var accountId = 123;

            // Act
            var result = await _profile.UnStore(profileId, accountId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.False, "Result should be invalid for non-XML unstore processing");
            Assert.That(result.Message, Is.EqualTo("Not Implemented"), "Result should return 'Not Implemented' message");
        }

        [Test]
        public async Task Make_Payment_ShouldProcessWithXml_WhenConfigTypeIsXml()
        {
            // Arrange
            var request = new Profile_Payment_Request();
            var expectedResult = new Action_Result { Valid = true };

            _mockProfileXml
                .Setup(xml => xml.Make_PaymentXml(It.IsAny<Profile_Payment_Request>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _profile.Make_Payment(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.True, "Result should be valid for XML payment processing");
            _mockProfileXml.Verify(xml => xml.Make_PaymentXml(It.IsAny<Profile_Payment_Request>()), Times.Once);
        }

        [Test]
        public async Task Make_Payment_ShouldReturnNotImplemented_WhenConfigTypeIsNotXml()
        {
            // Arrange
            _mockConfig.Setup(config => config.Value).Returns(new Egov_Configuration { Type = "Other" });

            var request = new Profile_Payment_Request();

            // Act
            var result = await _profile.Make_Payment(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.False, "Result should be invalid for non-XML payment processing");
            Assert.That(result.Message, Is.EqualTo("Not Implemented"), "Result should return 'Not Implemented' message");
        }
    }
}
