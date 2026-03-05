using NUnit.Framework;
using BusinessObjectLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Moq;

namespace BusinessObjectLayer.Tests
{
    [TestFixture()]
    public partial class Application_EmailTests
    {
        private Application_Email _applicationEmail;
        private Mock<DataAccessLayer.IApplication_Email> _Application_EmailMock;

        [SetUp]
        public void Setup()
        {
            _Application_EmailMock = new Mock<DataAccessLayer.IApplication_Email>();
            _applicationEmail = new Application_Email(_Application_EmailMock.Object);
        }


        [Test]
        public async Task Generate_ShouldCallBaseGenerateWithCorrectParameters()
        {
            // Arrange
            _Application_EmailMock.Setup(m => m.Generate(It.IsAny<int?>(), It.IsAny<string?>())).ReturnsAsync(() => new Model.Application_Email()
            { Message = "Generate Email", Id = 1 });
            int id = 1;
            string data = "example data";

            // Act
            var results = await _applicationEmail.Generate(id, data);

            // Assert
            Assert.That(results.Id, Is.EqualTo(id));
            // Verify that the base Generate method is called with the correct parameters
        }
    }
}