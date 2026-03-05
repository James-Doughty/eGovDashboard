using NUnit.Framework;
using Moq;
using System.Threading.Tasks;
using BusinessObjectLayer;
using BusinessObjectLayer.Security;
using DataAccessLayer;
using Model;
using ePayServiceReference;
using System.Xml.Linq;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Extensions.Logging;


namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public partial class ConfigurationTests
    {
        private Mock<DataAccessLayer.IConfiguration> _mockDataAccessLayer;
        private IConfiguration _configuration;

        [SetUp]
        public void SetUp()
        {
            _mockDataAccessLayer = new Mock<DataAccessLayer.IConfiguration>();
            _configuration = new Configuration(_mockDataAccessLayer.Object);
        }

        [Test]
        public async Task By_Id_WhenIdIsProvided_ReturnsCorrectConfiguration()
        {
            // Arrange
            var configId = 1;
            var expectedConfig = new Model.Configuration { Id = configId, Name = "Test Config" };

            _mockDataAccessLayer.Setup(config => config.By_Id(It.IsAny<int?>()))
                                 .ReturnsAsync(expectedConfig);

            // Act
            var result = await _configuration.By_Id(configId);

            // Assert
            Assert.That(result, Is.EqualTo(expectedConfig));
        }

        [Test]
        public async Task Default_Role_ReturnsCorrectConfiguration()
        {
            // Arrange
            var expectedConfig = new Model.Configuration { Id = 1, Name = "Default Role" };

            _mockDataAccessLayer.Setup(config => config.Default_Role())
                                 .ReturnsAsync(expectedConfig);

            // Act
            var result = await _configuration.Default_Role();

            // Assert
            Assert.That(result, Is.EqualTo(expectedConfig));
        }

        [Test]
        public async Task Delete_WhenCalled_ReturnsTrue()
        {
            // Arrange
            var configId = 1;
            var userIdStamp = 123;
            var expectedResult = true;

            _mockDataAccessLayer.Setup(config => config.Delete(It.IsAny<int?>(), It.IsAny<int?>()))
                                 .ReturnsAsync(expectedResult);

            // Act
            var result = await _configuration.Delete(configId, userIdStamp);

            // Assert
            Assert.That(result, Is.EqualTo(expectedResult));
        }

        [Test]
        public async Task Email_ReturnsCorrectConfiguration()
        {
            // Arrange
            var expectedConfig = new Model.Configuration { Id = 1, Name = "Email Config" };

            _mockDataAccessLayer.Setup(config => config.Email())
                                 .ReturnsAsync(expectedConfig);

            // Act
            var result = await _configuration.Email();

            // Assert
            Assert.That(result, Is.EqualTo(expectedConfig));
        }

        [Test]
        public async Task List_ReturnsCorrectConfigurations()
        {
            // Arrange
            var expectedConfigs = new List<Model.Configuration>
            {
                new Model.Configuration { Id = 1, Name = "Config 1" },
                new Model.Configuration { Id = 2, Name = "Config 2" }
            };

            _mockDataAccessLayer.Setup(config => config.List())
                                 .ReturnsAsync(expectedConfigs);

            // Act
            var result = await _configuration.List();

            // Assert
            Assert.That(result, Is.EquivalentTo(expectedConfigs));
        }

        [Test]
        public async Task Logo_ReturnsCorrectConfiguration()
        {
            // Arrange
            var expectedConfig = new Model.Configuration { Id = 1, Name = "Logo Config" };

            _mockDataAccessLayer.Setup(config => config.Logo())
                                 .ReturnsAsync(expectedConfig);

            // Act
            var result = await _configuration.Logo();

            // Assert
            Assert.That(result, Is.EqualTo(expectedConfig));
        }

        [Test]
        public async Task Report_Viewer_ReturnsCorrectConfiguration()
        {
            // Arrange
            var expectedConfig = new Model.Configuration { Id = 1, Name = "Report Viewer Config" };

            _mockDataAccessLayer.Setup(config => config.Report_Viewer())
                                 .ReturnsAsync(expectedConfig);

            // Act
            var result = await _configuration.Report_Viewer();

            // Assert
            Assert.That(result, Is.EqualTo(expectedConfig));
        }

        [Test]
        public async Task Save_WhenCalled_ReturnsCorrectConfiguration()
        {
            // Arrange
            var configData = new Model.Configuration { Id = 1, Name = "Config Data" };
            var expectedConfig = new Model.Configuration { Id = 1, Name = "Saved Config" };

            _mockDataAccessLayer.Setup(config => config.Save(It.IsAny<Model.Configuration>()))
                                 .ReturnsAsync(expectedConfig);

            // Act
            var result = await _configuration.Save(configData);

            // Assert
            Assert.That(result, Is.EqualTo(expectedConfig));
        }

        [Test]
        public async Task Two_Factor_Authentication_ReturnsCorrectConfiguration()
        {
            // Arrange
            var expectedConfig = new Model.Configuration { Id = 1, Name = "Two Factor Auth Config" };

            _mockDataAccessLayer.Setup(config => config.Two_Factor_Authentication())
                                 .ReturnsAsync(expectedConfig);

            // Act
            var result = await _configuration.Two_Factor_Authentication();

            // Assert
            Assert.That(result, Is.EqualTo(expectedConfig));
        }

        [Test]
        public async Task Default_Service_Fee_WhenNoValue_ReturnsNull()
        {
            // Arrange
            _mockDataAccessLayer.Setup(config => config.Default_Service_Fee())
                                 .ReturnsAsync((Model.Configuration)null);

            // Act
            var result = await _configuration.Default_Service_Fee();

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task Default_Service_Fee_WhenValueExists_ReturnsCorrectServiceFee()
        {
            // Arrange
            var config = new Model.Configuration { Value = "{ \"charge\": 10 }" };
            var expectedServiceFee = new Default_Service_Fee { Charge = 10 };

            _mockDataAccessLayer.Setup(config => config.Default_Service_Fee())
                                 .ReturnsAsync(config);

            // Act
            var result = await _configuration.Default_Service_Fee();

            // Assert
            Assert.That(result.Charge, Is.EqualTo(expectedServiceFee.Charge));
        }
    }
}
