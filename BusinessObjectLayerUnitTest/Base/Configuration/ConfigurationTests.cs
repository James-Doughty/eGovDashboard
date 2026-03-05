using NUnit.Framework;
using BusinessObjectLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Moq;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public partial class ConfigurationTests
    {
        private Mock<DataAccessLayer.IConfiguration> _mockDataAccessLayer;
        private Configuration _configuration;

        //[SetUp]
        //public void Setup()
        //{
        //    _mockDataAccessLayer = new Mock<DataAccessLayer.IConfiguration>();
        //    _configuration = new Configuration(_mockDataAccessLayer.Object);
        //}

        [Test]
        public async Task By_Id_ReturnsConfiguration()
        {

            // Arrange
            int? id = 1;
            var expectedConfiguration = new Model.Configuration { Id = id };

            _mockDataAccessLayer.Setup(dal => dal.By_Id(It.IsAny<int?>()))
                .ReturnsAsync(expectedConfiguration);

            // Act
            var result = await _configuration.By_Id(id);

            // Assert
            Assert.That(result, Is.EqualTo(expectedConfiguration));
        }

        //[Test]
        //public async Task Delete_ReturnsTrue()
        //{
        //    // Arrange
        //    int? id = 1;
        //    bool expectedResult = true;

        //    _mockDataAccessLayer.Setup(dal => dal.Delete(id, null))
        //        .ReturnsAsync(expectedResult);

        //    // Act
        //    var result = await _configuration.Delete(id);

        //    // Assert
        //    Assert.AreEqual(expectedResult, result);
        //}

        [Test]
        public async Task List_ReturnsConfigurationList()
        {
            // Arrange
            var expectedList = new List<Model.Configuration> { new Model.Configuration(), new Model.Configuration() };

            _mockDataAccessLayer.Setup(dal => dal.List())
                .ReturnsAsync(expectedList);

            // Act
            var result = await _configuration.List();

            // Assert
            Assert.That(result, Is.EqualTo(expectedList));
        }

        [Test]
        public async Task Save_ReturnsSavedConfiguration()
        {
            // Arrange
            var data = new Model.Configuration();
            var expectedConfiguration = new Model.Configuration { Id = 1 };

            _mockDataAccessLayer.Setup(dal => dal.Save(data))
                .ReturnsAsync(expectedConfiguration);

            // Act
            var result = await _configuration.Save(data);

            // Assert
            Assert.That(result, Is.EqualTo(expectedConfiguration));
        }
    }
}