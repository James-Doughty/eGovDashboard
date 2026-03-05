using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Moq;
using NUnit.Framework;
using Microsoft.Extensions.Configuration;
using BusinessObjectLayer.Invoice_Generator;
using Moq.Protected;


[TestFixture]
public class ReportTests
{
    private Mock<DataAccessLayer.IConfiguration> _mockConfiguration;
    private Mock<DataAccessLayer.IUser_Reporting_Service> _mockReportingService;
    private Mock<IHttpClient> _mockHttpClient;
    private Report _report;

    [SetUp]
    public void Setup()
    {
        _mockConfiguration = new Mock<DataAccessLayer.IConfiguration>();
        _mockReportingService = new Mock<DataAccessLayer.IUser_Reporting_Service>();
        _mockHttpClient = new Mock<IHttpClient>();

        _report = new Report(_mockConfiguration.Object, _mockReportingService.Object, _mockHttpClient.Object);
    }

    [Test]
    public async Task Generate_ReturnsByteArray_WhenSuccessful()
    {
        // Arrange
        string invoiceNumber = "12345";
        string reportServerUrl = "http://testserver.com";
        string invoiceReport = "reportpath";
        string encryptedUser = "encryptedUser";

        _mockConfiguration.Setup(c => c.Report_Server_Url()).ReturnsAsync(new Model.Configuration() { Name="", Value="https://" });
        _mockConfiguration.Setup(c => c.Invoice_Report()).ReturnsAsync(new Model.Configuration() { Name = "", Value = "Invoice Report" });
        _mockConfiguration.Setup(c => c.Service_Account()).ReturnsAsync((new Model.Configuration() { Name = "", Value = "99999" }));

        _mockReportingService.Setup(r => r.Encryption(It.IsAny<int>())).ReturnsAsync(new Model.User_Reporting_Service() {  Encryptedvalue=""});

        _mockHttpClient.Setup(x => x.GetAsync(It.IsAny<string>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
        {
            StatusCode = System.Net.HttpStatusCode.OK,
            Content = new StreamContent(new MemoryStream(new byte[] { 1, 2, 3, 4 }))
        });

        //_mockHttpClient.Setup(h => h.Client().GetAsync(It.IsAny<string>())).ReturnsAsync(mockHttpResponse);

        // Act
        var result = await _report.Generate(invoiceNumber);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result, Is.InstanceOf<byte[]>());
        Assert.That(result.Length, Is.EqualTo(4));
    }
}
