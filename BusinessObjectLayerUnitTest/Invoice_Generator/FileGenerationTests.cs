using NUnit.Framework;
using Moq;
using System.Threading.Tasks;
using System.Collections.Generic;
using BusinessObjectLayer.Invoice_Generator;
using DataAccessLayer;
using Microsoft.Extensions.Options;
using Model.Invoice_Generator;
using System;

namespace BusinessObjectLayerUnitTest.Invoice_Generator
{
    [TestFixture]
    public class FileGenerationTests
    {
        private Mock<IInvoice> _invoiceMock;
        private Mock<BusinessObjectLayer.Invoice_Generator.IReport> _reportMock;
        private Mock<DataAccessLayer.IConfiguration> _configurationMock;
        private Mock<IInvoice_Generation_Pending> _invoiceGenerationPendingMock;
        private Mock<IInvoices_PDF_Generation> _invoicesPdfGenerationMock;

        private FileGeneration _fileGeneration;

        [SetUp]
        public void Setup()
        {
            _invoiceMock = new Mock<IInvoice>();
            _reportMock = new Mock<BusinessObjectLayer.Invoice_Generator.IReport>();
            _configurationMock = new Mock<DataAccessLayer.IConfiguration>();
            _invoiceGenerationPendingMock = new Mock<IInvoice_Generation_Pending>();
            _invoicesPdfGenerationMock = new Mock<IInvoices_PDF_Generation>();

            _fileGeneration = new FileGeneration(
                _invoiceMock.Object,
                _reportMock.Object,
                _configurationMock.Object,
                _invoiceGenerationPendingMock.Object,
                _invoicesPdfGenerationMock.Object
            );
            _configurationMock.Setup((c) => c.Service_Account()).ReturnsAsync(new Model.Configuration() { Id = 1, Value = "9999" });
        }

        [Test]
        public async Task Generate_Invoices_ShouldProcessPendingInvoices()
        {
            // Arrange
            var pendingInvoices = new List<Model.Invoice_Generation_Pending>
        {
            new Model.Invoice_Generation_Pending { Invoice_Id = 1 }
        };

            var invoice = new Model.Invoice { Id = 1, Invoice_Number = "INV123" };
            _invoiceGenerationPendingMock.Setup(repo => repo.Pending()).ReturnsAsync(pendingInvoices);
            _invoiceMock.Setup(repo => repo.By_Id(1)).ReturnsAsync(invoice);
            _invoiceGenerationPendingMock.Setup(repo => repo.Save(It.IsAny<Model.Invoice_Generation_Pending>())).Verifiable();

            // Act
            await _fileGeneration.Generate_Invoices();

            // Assert
            _invoiceGenerationPendingMock.Verify(repo => repo.Save(It.IsAny<Model.Invoice_Generation_Pending>()), Times.Once);
            _invoiceMock.Verify(repo => repo.By_Id(1), Times.Once);
            Assert.That(pendingInvoices[0].Pending, Is.False);
        }

        [Test]
        public async Task Generate_Invoice_ShouldCreateFile()
        {
            // Arrange
            var pdfData = new byte[] { 1, 2, 3 };
            var invoice = new Model.Invoices_PDF_Generation
            {
                Invoice_Number = "INV123",
                Year = DateTime.Now.Year,
                Month = "Jan",
                Groupname = "TestGroup",
                Base_Invoice_Path = "C:\\Invoices"
            };

            _reportMock.Setup(repo => repo.Generate("INV123")).ReturnsAsync(pdfData);
            _invoicesPdfGenerationMock.Setup(repo => repo.By_Invoice_Number("INV123")).ReturnsAsync(invoice);

            if (!Directory.Exists(invoice.Base_Invoice_Path))
            { 
                Directory.CreateDirectory(invoice.Base_Invoice_Path);
            }

            // Act
            await _fileGeneration.Generate_Invoice("INV123");

            // Assert
            var expectedPath = Path.Combine(invoice.Base_Invoice_Path, invoice.Year.ToString(), invoice.Month, "TestGroup", "INV123.pdf");
            Assert.That(File.Exists(expectedPath), Is.True);

            if (Directory.Exists(invoice.Base_Invoice_Path))
            {
                File.Delete(expectedPath);
                Directory.Delete(invoice.Base_Invoice_Path, true);
            }
        }
    }
}
