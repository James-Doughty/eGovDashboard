using NUnit.Framework;
using Moq;
using System.Threading.Tasks;
using System;
using BusinessObjectLayer;
using Model.ProcessPending.Schema;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;
using NSubstitute;


[TestFixture]
public class PaymentTransactionTests
{
    private DataAccessLayer.Settlement.Payment_Transaction sut;
    private Mock<DataAccessLayer.Settlement.IPayment_Transaction> mockPayment_Transaction;
    private Mock<DataAccessLayer.IIotp_Transaction> mockIotpTransaction;
    private Mock<DataAccessLayer.IConnection> mockConnection;
    private Mock<DataAccessLayer.IConfiguration> mockConfiguration;
    private Mock<DataAccessLayer.IExport> mockExport;
    private Mock<DataAccessLayer.IIotp_Customer> mockCustomer;
    private Mock<DataAccessLayer.IIotp_Transaction_Detail_Card> mockCard;
    private Mock<DataAccessLayer.IIotp_Transaction_Detail_ACH> mockACH;
    private Mock<DataAccessLayer.IIotp_Transaction_Splits> mockSplits;
    private Mock<DataAccessLayer.IIotp_Result> mockResult;
    private Mock<DataAccessLayer.IIotp_Transaction_Status> mockStatus;
    private Mock<DataAccessLayer.IIotp_Transaction_Type> mockType;
    private Mock<DataAccessLayer.IIotp_Country> mockCountry;
    private Mock<DataAccessLayer.IIotp_Brand> mockBrand;
    private Mock<DataAccessLayer.IMerchant> mockMerchant;
    private Mock<DataAccessLayer.ITerminal> mockTerminal;
    private Mock<DataAccessLayer.ITokenGenerator> mockTokenGenerator;

    [SetUp]
    public void SetUp()
    {
        mockIotpTransaction = new Mock<DataAccessLayer.IIotp_Transaction>();
        mockConnection = new Mock<DataAccessLayer.IConnection>();
        mockConfiguration = new Mock<DataAccessLayer.IConfiguration>();
        mockExport = new Mock<DataAccessLayer.IExport>();
        mockCustomer = new Mock<DataAccessLayer.IIotp_Customer>();
        mockCard = new Mock<DataAccessLayer.IIotp_Transaction_Detail_Card>();
        mockACH = new Mock<DataAccessLayer.IIotp_Transaction_Detail_ACH>();
        mockSplits = new Mock<DataAccessLayer.IIotp_Transaction_Splits>();
        mockResult = new Mock<DataAccessLayer.IIotp_Result>();
        mockStatus = new Mock<DataAccessLayer.IIotp_Transaction_Status>();
        mockType = new Mock<DataAccessLayer.IIotp_Transaction_Type>();
        mockCountry = new Mock<DataAccessLayer.IIotp_Country>();
        mockBrand = new Mock<DataAccessLayer.IIotp_Brand>();
        mockMerchant = new Mock<DataAccessLayer.IMerchant>();
        mockTerminal = new Mock<DataAccessLayer.ITerminal>();
        mockTokenGenerator = new Mock<DataAccessLayer.ITokenGenerator>();

        mockConfiguration.Setup(c => c.Service_Account())
            .ReturnsAsync(new Model.Configuration { Value = "1" });

        // If needed, set up your IConnection mock to return a SqlTransaction if your code uses it.
        var sqlTransaction = new Mock<DataAccessLayer.ITransaction>().Object;
        mockConnection.Setup(c => c.BeginTransactionAsync()).ReturnsAsync(sqlTransaction);


        sut = new DataAccessLayer.Settlement.Payment_Transaction(
            mockCustomer.Object,
            mockCard.Object,
            mockACH.Object,
            mockIotpTransaction.Object,
            mockResult.Object,
            mockMerchant.Object,
            mockTerminal.Object,
            mockSplits.Object,
            mockStatus.Object,
            mockType.Object,
            mockCountry.Object,
            mockBrand.Object,
            mockConfiguration.Object,
            mockExport.Object,
            mockConnection.Object,
            mockTokenGenerator.Object
        );

        // ✅ Initialize the system under test (SUT)
        //sut = new Payment_Transaction(
        //    mockCustomer.Object,
        //    mockCard.Object,
        //    mockACH.Object,
        //    mockIotpTransaction.Object,
        //    mockResult.Object,
        //    mockMerchant.Object,
        //    mockTerminal.Object,
        //    mockSplits.Object,
        //    mockStatus.Object,
        //    mockType.Object,
        //    mockCountry.Object,
        //    mockBrand.Object,
        //    mockConfiguration.Object,
        //    mockExport.Object,
        //    mockConnection.Object,
        //    mockTokenGenerator.Object
        //);
    }

    //[SetUp]
    //public void SetUp()
    //{
    //    mockIotpTransaction = new Mock<DataAccessLayer.IIotp_Transaction>();
    //    mockConnection = new Mock<DataAccessLayer.IConnection>();
    //    mockConfiguration = new Mock<DataAccessLayer.IConfiguration>();
    //    mockExport = new Mock<DataAccessLayer.IExport>();
    //    mockCustomer = new Mock<DataAccessLayer.IIotp_Customer>();
    //    mockCard = new Mock<DataAccessLayer.IIotp_Transaction_Detail_Card>();
    //    mockACH = new Mock<DataAccessLayer.IIotp_Transaction_Detail_ACH>();
    //    mockSplits = new Mock<DataAccessLayer.IIotp_Transaction_Splits>();
    //    mockResult = new Mock<DataAccessLayer.IIotp_Result>();
    //    mockStatus = new Mock<DataAccessLayer.IIotp_Transaction_Status>();
    //    mockType = new Mock<DataAccessLayer.IIotp_Transaction_Type>();
    //    mockCountry = new Mock<DataAccessLayer.IIotp_Country>();
    //    mockBrand = new Mock<DataAccessLayer.IIotp_Brand>();
    //    mockMerchant = new Mock<DataAccessLayer.IMerchant>();
    //    mockTerminal = new Mock<DataAccessLayer.ITerminal>();
    //    mockTokenGenerator = new Mock<BusinessObjectLayer.Security.ITokenGenerator>();

    //    var connection = NSubstitute.Substitute.For<SqlConnection>();

    //    connection.BeginTransaction(Arg.Any<string>()).Returns(
    //    x =>
    //    {
    //        return (SqlTransaction)new Object();
    //    });

    //    mockConfiguration.Setup(c => c.Service_Account()).ReturnsAsync(new Model.Configuration { Value = "1" });

    //    //sut = new Payment_Transaction(
    //    //    mockCustomer.Object,
    //    //    mockCard.Object,
    //    //    mockACH.Object,
    //    //    mockIotpTransaction.Object,
    //    //    mockResult.Object,
    //    //    mockMerchant.Object,
    //    //    mockTerminal.Object,
    //    //    mockSplits.Object,
    //    //    mockStatus.Object,
    //    //    mockType.Object,
    //    //    mockCountry.Object,
    //    //    mockBrand.Object,
    //    //    mockConfiguration.Object,
    //    //    mockExport.Object,
    //    //    mockConnection.Object,
    //    //    mockTokenGenerator.Object
    //    //);
    //}

    [Test]
    public async Task Save_Transaction_Success_ReturnsTrue()
    {
        // Arrange
        var iotp = new Iotp
        {
            IOTPTransId = "123",
            Status = new() { StatusDesc = "Approved" },
            Banks = new() { Bank = new List<Bank>() { new Bank { AccountType= 1, TransState= "Completed" } } },
            IOTPTransType = "Sale",
            Revenue = new Revenue { Account = new List<Account>() },
            BillTo = new BillTo
            {
                Postal = new Postal
                {
                    Name = new Name { First = "John", Last = "Doe" },
                    Street = new Street(),
                    CountryCode = "US"
                }
            }
        };

        mockIotpTransaction.Setup(x => x.By_Iotptrans_Id("123")).ReturnsAsync(new List<Model.Iotp_Transaction>());
        mockCustomer.Setup(x => x.Save(It.IsAny<Model.Iotp_Customer>(), It.IsAny<DataAccessLayer.ITransaction>()))
                    .ReturnsAsync(new Model.Iotp_Customer { Id = 1 });
        mockIotpTransaction.Setup(x => x.Save(It.IsAny<Model.Iotp_Transaction>(), It.IsAny<DataAccessLayer.ITransaction>()))
                    .ReturnsAsync(new Model.Iotp_Transaction { Id = 100 });

        mockResult.Setup(x => x.By_Result("Approved")).ReturnsAsync(new Model.Iotp_Result { Id = 1 });
        mockStatus.Setup(x => x.By_Transaction_State("Completed")).ReturnsAsync(new Model.Iotp_Transaction_Status { Id = 1 });
        mockType.Setup(x => x.By_Transaction_Type("Sale")).ReturnsAsync(new Model.Iotp_Transaction_Type { Id = 1 });
        mockBrand.Setup(x => x.By_BrandId(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Brand { Id = 1 });
        mockCountry.Setup(x => x.By_Alpha2Code("US")).ReturnsAsync(new Model.Iotp_Country { Id = 1 });

        // Act
        var result = await sut.Save_Transaction(iotp, DateTime.UtcNow);

        // Assert
        Assert.That(result, Is.True);
        mockConnection.Verify(x => x.Commit(), Times.Once);
    }

    [Test]
    public void Save_Transaction_Throws_When_Duplicate()
    {
        // Arrange
        var iotp = new Iotp { IOTPTransId = "duplicate" };
        mockIotpTransaction.Setup(x => x.By_Iotptrans_Id("duplicate"))
            .ReturnsAsync(new List<Model.Iotp_Transaction> { new Model.Iotp_Transaction() });

        // Act & Assert
        var ex = Assert.ThrowsAsync<Exception>(async () => await sut.Save_Transaction(iotp, DateTime.UtcNow));
        Assert.That(ex.Message, Is.EqualTo("Duplicate IOTP Transaction Id"));
    }
}
