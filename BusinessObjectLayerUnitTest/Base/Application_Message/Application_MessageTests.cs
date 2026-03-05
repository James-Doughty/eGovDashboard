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
    [TestFixture()]
    public partial class Application_MessageTests
    {
        private Mock<DataAccessLayer.IApplication_Message> _mockDataAccessLayer;
        private Application_Message _applicationMessage;

        //[SetUp]
        //public void Setup()
        //{
        //    _mockDataAccessLayer = new Mock<DataAccessLayer.IApplication_Message>();
        //    _applicationMessage = new Application_Message(_mockDataAccessLayer.Object);
        //}

        [Test]
        public async Task Generate_ReturnsApplicationMessage()
        {
            // Arrange
            int? id = 1;
            string data = "test data";
            var expectedApplicationMessage = new Model.Application_Message() { Id = id, Message = data };
            
            _mockDataAccessLayer.Setup(dal => dal.Generate(id, data))
                .ReturnsAsync(expectedApplicationMessage);

            // Act
            var result = await _applicationMessage.Generate(id, data);

            // Assert
            Assert.That(result, Is.EqualTo(expectedApplicationMessage));
        }
    }
}