using NUnit.Framework;
using Moq;
using Microsoft.Extensions.Options;
using BusinessObjectLayer.Security;
using Model;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Net.Http;
using System.Text;
using System;
using System.IO;
using BusinessObjectLayer;

[TestFixture]
public class DisputeTests
{
    private Mock<IUserToken> mockUserToken;
    private Mock<DataAccessLayer.IUser> mockUser;
    private Mock<DataAccessLayer.IContact> mockContact;
    private Mock<DataAccessLayer.IIotp_Trans_Id_Generation> mockTransIdGen;
    private Mock<IHttpClient> mockHttpClient;
    private Mock<DataAccessLayer.IIotp_Transaction_Comments> mockComments;
    private Mock<DataAccessLayer.IImport> mockImport;
    private Mock<IOptions<Egov_Configuration>> mockEgovConfiguration;

    private Dispute dispute;

    [SetUp]
    public void Setup()
    {
        mockUserToken = new Mock<IUserToken>();
        mockUser = new Mock<DataAccessLayer.IUser>();
        mockContact = new Mock<DataAccessLayer.IContact>();
        mockTransIdGen = new Mock<DataAccessLayer.IIotp_Trans_Id_Generation>();
        mockHttpClient = new Mock<IHttpClient>();
        mockComments = new Mock<DataAccessLayer.IIotp_Transaction_Comments>();
        mockImport = new Mock<DataAccessLayer.IImport>();
        mockEgovConfiguration = new Mock<IOptions<Egov_Configuration>>();

        var eGovConfiguration = new Model.Egov_Configuration();
        eGovConfiguration.Processor = "https://egovdev.wvsto.com/egov/iotp";
        eGovConfiguration.Type = "XML";
        eGovConfiguration.XML = new Model.XML_Configuration();
        eGovConfiguration.XML.Dispute = "C:\\eGovWeb\\XMLDocs\\Dispute.xml";
        eGovConfiguration.XML.DisputeCancel = "C:\\eGovWeb\\XMLDocs\\DisputeCancel.xml";
        eGovConfiguration.XML.DisputeNoBank = "C:\\eGovWeb\\XMLDocs\\DisputeNoBank.xml";
        eGovConfiguration.XML.Payment = "C:\\eGovWeb\\XMLDocs\\Payment.xml";
        eGovConfiguration.XML.PullOff = "C:\\eGovWeb\\XMLDocs\\PullOff.xml";
        eGovConfiguration.XML.Refund = "C:\\eGovWeb\\XMLDocs\\Refund.xml";
        eGovConfiguration.XML.RefundCancel = "C:\\eGovWeb\\XMLDocs\\RefundCancel.xml";
        eGovConfiguration.XML.RefundNoBank = "C:\\eGovWeb\\XMLDocs\\RefundNoBank.xml";
        eGovConfiguration.XML.Return = "C:\\eGovWeb\\XMLDocs\\Return.xml";
        eGovConfiguration.XML.Store = "C:\\eGovWeb\\XMLDocs\\Store.xml";
        eGovConfiguration.XML.Unstore = "C:\\eGovWeb\\XMLDocs\\Unstore.xml";
        eGovConfiguration.XML.Void = "C:\\eGovWeb\\XMLDocs\\Void.xml";
        eGovConfiguration.XML.VoidCancel = "C:\\eGovWeb\\XMLDocs\\VoidCancel.xml";
        eGovConfiguration.XML.VoidNoBank = "C:\\eGovWeb\\XMLDocs\\VoidNoBank.xml";
        eGovConfiguration.XML.VoidReturn = "C:\\eGovWeb\\XMLDocs\\VoidReturn.xml";
        mockEgovConfiguration.Setup(e => e.Value).Returns(eGovConfiguration);

        dispute = new Dispute(mockEgovConfiguration.Object, mockTransIdGen.Object, mockHttpClient.Object, mockUserToken.Object,
            mockUser.Object, mockComments.Object, mockImport.Object, mockContact.Object);
    }

    [Test]
    public async Task Process_WithValidRequest_ReturnsSuccessResponse()
    {
        // Arrange
        var user = new Model.User { Id = 1 };
        var contact = new Model.Contact { Email = "jdoe" };
        var request = new DisputeRequests
        {
            Iotptrans_Id = "ABC123",
            Dispute = new DisputeRequest
            {
                MID = "MID001",
                TID = "TID001",
                OriginalAmount = 100,
                DisputeAmount = 50
            },
            Comments = "Test comment"
        };

        mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(user);
        mockUser.Setup(x => x.By_Id(user.Id)).ReturnsAsync(user);
        mockContact.Setup(x => x.By_User_Id(user.Id)).ReturnsAsync(contact);
        mockTransIdGen.Setup(x => x.Dispute(It.IsAny<string>()))
            .ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "NEW123" });

        var xmlResponse = new XDocument(new XElement("DisputeRespBlk",
            new XElement("Status",
                new XAttribute("StatusType", "Success"),
                new XAttribute("ProcessState", "Completed"),
                new XAttribute("CompletionCode", "00"),
                new XAttribute("StatusDesc", "Approved"))));

        var httpResponse = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
        {
            Content = new StringContent(xmlResponse.ToString(), Encoding.UTF8, "application/xml")
        };

        mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>()))
            .ReturnsAsync(httpResponse);

        // Act
        var result = await dispute.Process(request);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.StatusType, Is.EqualTo("Success"));
        Assert.That(result.ProcessState, Is.EqualTo("Completed"));
        Assert.That(result.CompletionCode, Is.EqualTo("00"));
        Assert.That(result.StatusDesc, Is.EqualTo("Approved"));
    }

    [Test]
    public async Task Cancel_WhenUserTokenIsNull_ReturnsNull()
    {
        mockUserToken.Setup(x => x.GetUser()).ReturnsAsync((Model.User)null);

        var result = await dispute.Cancel(new DisputeCancelRequest());

        Assert.That(result.ProcessState, Is.EqualTo("Failed"));
    }

    [Test]
    public async Task Cancel_WhenUserIsNull_ReturnsNull()
    {
        var user = new Model.User { Id = 1 };
        mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(user);
        mockUser.Setup(x => x.By_Id(user.Id)).ReturnsAsync((Model.User)null);

        var result = await dispute.Cancel(new DisputeCancelRequest());

        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task Cancel_WhenContactIsNull_ReturnsNull()
    {
        var user = new Model.User { Id = 1 };
        mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(user);
        mockUser.Setup(x => x.By_Id(user.Id)).ReturnsAsync(user);
        mockContact.Setup(x => x.By_User_Id(user.Id)).ReturnsAsync((Model.Contact)null);

        var result = await dispute.Cancel(new DisputeCancelRequest());

        Assert.That(result.ProcessState, Is.EqualTo("Failed"));
    }

    [Test]
    public async Task Cancel_WhenRequiredFieldsMissing_ReturnsNull()
    {
        var user = new Model.User { Id = 1 };
        var contact = new Model.Contact { First = "John", Last = "Doe", User_Id = 0 };

        mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(user);
        mockUser.Setup(x => x.By_Id(user.Id)).ReturnsAsync(user);
        mockContact.Setup(x => x.By_User_Id(user.Id)).ReturnsAsync(contact);

        var request = new DisputeCancelRequest(); // Missing MID, TID, Iotptrans_Id

        var result = await dispute.Cancel(request);

        Assert.That(result.ProcessState, Is.EqualTo("Failed"));
    }

    [Test]
    public async Task Cancel_WhenXmlDocumentIsNull_ReturnsNull()
    {
        var config = mockEgovConfiguration.Object.Value;
        config.XML.RefundCancel = null;
        mockTransIdGen.Setup(x => x.Dispute(It.IsAny<string>()))
            .ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "NEW123" });
        mockTransIdGen.Setup(x => x.Dispute_Cancel(It.IsAny<string>()))
            .ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "NEW123" });

        var user = new Model.User { Id = 1 };
        var contact = new Model.Contact { First = "John", Last = "Doe", User_Id = 0 };

        mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(user);
        mockUser.Setup(x => x.By_Id(user.Id)).ReturnsAsync(user);
        mockContact.Setup(x => x.By_User_Id(user.Id)).ReturnsAsync(contact);

        var request = new DisputeCancelRequest
        {
            Iotptrans_Id = "ABC123",
            MID = "MID001",
            TID = "TID001"
        };

        var result = await dispute.Cancel(request);

        Assert.That(result.ProcessState, Is.EqualTo("Failed"));
    }

    [Test]
    public void Cancel_WhenHttpResponseFails_ThrowsException()
    {
        var user = new Model.User { Id = 1 };
        var contact = new Model.Contact { First = "John", Last = "Doe", User_Id = 0 };

        mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(user);
        mockUser.Setup(x => x.By_Id(user.Id)).ReturnsAsync(user);
        mockContact.Setup(x => x.By_User_Id(user.Id)).ReturnsAsync(contact);

        var request = new DisputeCancelRequest
        {
            Iotptrans_Id = "ABC123",
            MID = "MID001",
            TID = "TID001"
        };

        var httpResponse = new HttpResponseMessage(System.Net.HttpStatusCode.BadRequest);
        mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>()))
            .ReturnsAsync(httpResponse);

        Assert.That(async () => await dispute.Cancel(request), Throws.Exception);
    }

    [Test]
    public async Task Cancel_WhenStatusElementMissing_ReturnsDefaultDisputeResponse()
    {
        var user = new Model.User { Id = 1 };
        var contact = new Model.Contact { First = "John", Last = "Doe", User_Id = 0 };

        mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(user);
        mockUser.Setup(x => x.By_Id(user.Id)).ReturnsAsync(user);
        mockContact.Setup(x => x.By_User_Id(user.Id)).ReturnsAsync(contact);
        mockTransIdGen.Setup(x => x.Dispute_Cancel(It.IsAny<string>()))
            .ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "NEW123" });

        var request = new DisputeCancelRequest
        {
            Iotptrans_Id = "ABC123",
            MID = "MID001",
            TID = "TID001"
        };

        var xmlResponse = new XDocument(new XElement("DisputeCancelRespBlk")); // No Status element
        var httpResponse = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
        {
            Content = new StringContent(xmlResponse.ToString(), Encoding.UTF8, "application/xml")
        };

        mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>()))
            .ReturnsAsync(httpResponse);

        var result = await dispute.Cancel(request);

        Assert.That(result.StatusType, Is.EqualTo("Dispute"));
        Assert.That(result.ProcessState, Is.EqualTo("Failed"));
        Assert.That(result.CompletionCode, Is.EqualTo("Unknown"));
        Assert.That(result.StatusDesc, Is.EqualTo("Unknown"));
    }

    [Test]
    public async Task Cancel_WhenNoCommentsProvided_DoesNotCallSaveComments()
    {
        var user = new Model.User { Id = 1 };
        var contact = new Model.Contact { First = "John", Last = "Doe", User_Id = 0 };

        mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(user);
        mockUser.Setup(x => x.By_Id(user.Id)).ReturnsAsync(user);
        mockContact.Setup(x => x.By_User_Id(user.Id)).ReturnsAsync(contact);
        mockTransIdGen.Setup(x => x.Dispute_Cancel(It.IsAny<string>()))
            .ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "NEW123" });

        var request = new DisputeCancelRequest
        {
            Iotptrans_Id = "ABC123",
            MID = "MID001",
            TID = "TID001",
            Comments = null
        };

        var xmlResponse = new XDocument(new XElement("DisputeCancelRespBlk",
            new XElement("Status",
                new XAttribute("StatusType", "Success"),
                new XAttribute("ProcessState", "Completed"),
                new XAttribute("CompletionCode", "00"),
                new XAttribute("StatusDesc", "Dispute Cancelled"))));

        var httpResponse = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
        {
            Content = new StringContent(xmlResponse.ToString(), Encoding.UTF8, "application/xml")
        };

        mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>()))
            .ReturnsAsync(httpResponse);

        var result = await dispute.Cancel(request);

        mockComments.Verify(x => x.Save(It.IsAny<Model.Iotp_Transaction_Comments>()), Times.Never);
        Assert.That(result.StatusType, Is.EqualTo("Success"));
    }

}
