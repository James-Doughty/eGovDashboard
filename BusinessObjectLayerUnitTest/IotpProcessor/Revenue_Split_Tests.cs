//using BusinessObjectLayer.IotpProcessor;
using Microsoft.Extensions.Logging;
using Model;

//using Model.Iotp_Processor;
//using Model.Iotp_Processor.Schema;
using Moq;
using NSubstitute;
using NUnit.Framework;
using System.Collections.Generic;

namespace BusinessObjectLayerUnitTest.IotpProcessor
{

    [TestFixture]
    public class Revenue_Split_Tests
    {
        private Mock<BusinessObjectLayer.IotpProcessor.IAccounts> mockAccounts;
        private Mock<BusinessObjectLayer.IotpProcessor.IMerchant_Terminal> mockMerchantTerminal;
        private ILogger<BusinessObjectLayer.IotpProcessor.Revenue_Split> logger;
        private BusinessObjectLayer.IotpProcessor.Revenue_Split revenueSplit;

        [SetUp]
        public void Setup()
        {
            mockAccounts = new Mock<BusinessObjectLayer.IotpProcessor.IAccounts>();
            mockMerchantTerminal = new Mock<BusinessObjectLayer.IotpProcessor.IMerchant_Terminal>();
            logger = new LoggerFactory().CreateLogger<BusinessObjectLayer.IotpProcessor.Revenue_Split>();
            revenueSplit = new BusinessObjectLayer.IotpProcessor.Revenue_Split(mockAccounts.Object, mockMerchantTerminal.Object, logger);
        }

        [Test]
        public void Split_ReturnsCorrectSplit_WhenValidInput()
        {
            var configurationJson = @"{
                ""Action"":""SETL"",
                ""Active"":false,
                ""CardConnect"":{
                    ""AccountName"":""wvstouat-1"",
                    ""Password"":""haP[$=wywG^'Y.668Keq"",
                    ""ClientKey"":""3qZ7qW4FYXYs3uehTTdX2t72xTP45KkuC83ChP6722tdAj5Y8Lz6tDp4487ka44z"",
                    ""MerchantIdentifier"":""160000000088"",
                    ""Default"":false,
                    ""Processor"":""https://wvsto-uat.cardconnect.com/itoke/ajax-tokenizer.html?sendcardtypingevent=true&invalidinputevent=true&tokenizewheninactive=true&unique=false&usecvv=true&useexpiry=true&formatinput=true&css=.error%7Bcolor%3Ared%3Bborder-color%3Ared%3B%7D"",
                    ""Origin"":""https://wvsto-uat.cardconnect.com""
                }
            }";

            // Arrange
            var account = new Model.Account_Type { Id = 1, Configuration = configurationJson };
            var terminal = new Model.Iotp_Processor.Terminal { Terminal_Id = "T1", Account_Type = 1 };
            var merchant = new Model.Iotp_Processor.Merchant { Merchant_Id = "M1", Terminals = new List<Model.Iotp_Processor.Terminal> { terminal } };
            var split = new Model.Iotp_Processor.Schema.Split { Merchant = "M1", Terminal = "T1", Amount = 100 };
            var iotp = new Model.Iotp_Processor.Schema.Iotp
            {
                Payment = new Model.Iotp_Processor.Schema.Payment
                {
                    Card = new Model.Iotp_Processor.Schema.Card()
                },
                Splits = new List<Model.Iotp_Processor.Schema.Split> { split }
            };

            mockAccounts.Setup(a => a.Load()).Returns(new List<Model.Account_Type> { account });
            mockMerchantTerminal.Setup(m => m.Load()).Returns(new List<Model.Iotp_Processor.Merchant> { merchant });

            // Act
            var result = revenueSplit.Split(iotp);

            // Assert
            Assert.That(result, Has.Count.EqualTo(1));
            Assert.That(result[0].Amount, Is.EqualTo(100));
            Assert.That(result[0].Account_Type, Is.EqualTo(1));
            Assert.That(result[0].processor.Card_Connect.AccountName, Is.EqualTo("wvstouat-1"));
        }

        [Test]
        public void Split_ReturnsEmptyList_WhenSplitsOrPaymentIsNull()
        {
            var result1 = revenueSplit.Split(new Model.Iotp_Processor.Schema.Iotp { Payment = new Model.Iotp_Processor.Schema.Payment(), Splits = null });
            var result2 = revenueSplit.Split(new Model.Iotp_Processor.Schema.Iotp { Payment = null, Splits = new List<Model.Iotp_Processor.Schema.Split>() });

            Assert.That(result1, Is.Empty);
            Assert.That(result2, Is.Empty);
        }

        [Test]
        public void Split_ThrowsException_WhenMerchantNotFound()
        {
            var iotp = new Model.Iotp_Processor.Schema.Iotp
            {
                Payment = new Model.Iotp_Processor.Schema.Payment(),
                Splits = new List<Model.Iotp_Processor.Schema.Split> { new Model.Iotp_Processor.Schema.Split { Merchant = "M1", Terminal = "T1", Amount = 10 } }
            };
            var configurationJson = @"{
                ""Action"":""SETL"",
                ""Active"":false,
                ""CardConnect"":{
                    ""AccountName"":""wvstouat-1"",
                    ""Password"":""haP[$=wywG^'Y.668Keq"",
                    ""ClientKey"":""3qZ7qW4FYXYs3uehTTdX2t72xTP45KkuC83ChP6722tdAj5Y8Lz6tDp4487ka44z"",
                    ""MerchantIdentifier"":""160000000088"",
                    ""Default"":false,
                    ""Processor"":""https://wvsto-uat.cardconnect.com/itoke/ajax-tokenizer.html?sendcardtypingevent=true&invalidinputevent=true&tokenizewheninactive=true&unique=false&usecvv=true&useexpiry=true&formatinput=true&css=.error%7Bcolor%3Ared%3Bborder-color%3Ared%3B%7D"",
                    ""Origin"":""https://wvsto-uat.cardconnect.com""
                }
            }";
            var account = new Model.Account_Type { Id = 1, Configuration = configurationJson };
            mockAccounts.Setup(a => a.Load()).Returns(new List<Model.Account_Type> { account });
            mockMerchantTerminal.Setup(m => m.Load()).Returns(new List<Model.Iotp_Processor.Merchant>());
            var ex = Assert.Throws<Model.Iotp_Processor.IOTPException>(() => revenueSplit.Split(iotp));
            Assert.That(ex.getErrorCode(), Is.EqualTo(Model.Iotp_Processor.ErrorCode.STO_INVALID_MID_TID));
        }

        [Test]
        public void Split_ThrowsException_WhenTerminalNotFound()
        {
            var configurationJson = @"{
                ""Action"":""SETL"",
                ""Active"":false,
                ""CardConnect"":{
                    ""AccountName"":""wvstouat-1"",
                    ""Password"":""haP[$=wywG^'Y.668Keq"",
                    ""ClientKey"":""3qZ7qW4FYXYs3uehTTdX2t72xTP45KkuC83ChP6722tdAj5Y8Lz6tDp4487ka44z"",
                    ""MerchantIdentifier"":""160000000088"",
                    ""Default"":false,
                    ""Processor"":""https://wvsto-uat.cardconnect.com/itoke/ajax-tokenizer.html?sendcardtypingevent=true&invalidinputevent=true&tokenizewheninactive=true&unique=false&usecvv=true&useexpiry=true&formatinput=true&css=.error%7Bcolor%3Ared%3Bborder-color%3Ared%3B%7D"",
                    ""Origin"":""https://wvsto-uat.cardconnect.com""
                }
            }";
            var account = new Model.Account_Type { Id = 1, Configuration = configurationJson };
            mockAccounts.Setup(a => a.Load()).Returns(new List<Model.Account_Type> { account });
            var merchant = new Model.Iotp_Processor.Merchant { Merchant_Id = "M1", Terminals = new List<Model.Iotp_Processor.Terminal>() };
            var iotp = new Model.Iotp_Processor.Schema.Iotp
            {
                Payment = new Model.Iotp_Processor.Schema.Payment(),
                Splits = new List<Model.Iotp_Processor.Schema.Split> { new Model.Iotp_Processor.Schema.Split { Merchant = "M1", Terminal = "T1", Amount = 10 } }
            };

            mockMerchantTerminal.Setup(m => m.Load()).Returns(new List<Model.Iotp_Processor.Merchant> { merchant });

            var ex = Assert.Throws<Model.Iotp_Processor.IOTPException>(() => revenueSplit.Split(iotp));
            Assert.That(ex.getErrorCode(), Is.EqualTo(Model.Iotp_Processor.ErrorCode.STO_INVALID_MID_TID));
        }

        [Test]
        public void Split_ThrowsException_WhenAccountTypeMissing()
        {
            var terminal = new Model.Iotp_Processor.Terminal { Terminal_Id = "T1", Account_Type = null };
            var merchant = new Model.Iotp_Processor.Merchant { Merchant_Id = "M1", Terminals = new List<Model.Iotp_Processor.Terminal> { terminal } };
            var iotp = new Model.Iotp_Processor.Schema.Iotp
            {
                Payment = new Model.Iotp_Processor.Schema.Payment(),
                Splits = new List<Model.Iotp_Processor.Schema.Split> { new Model.Iotp_Processor.Schema.Split { Merchant = "M1", Terminal = "T1", Amount = 10 } }
            };
            var configurationJson = @"{
                ""Action"":""SETL"",
                ""Active"":false,
                ""CardConnect"":{
                    ""AccountName"":""wvstouat-1"",
                    ""Password"":""haP[$=wywG^'Y.668Keq"",
                    ""ClientKey"":""3qZ7qW4FYXYs3uehTTdX2t72xTP45KkuC83ChP6722tdAj5Y8Lz6tDp4487ka44z"",
                    ""MerchantIdentifier"":""160000000088"",
                    ""Default"":false,
                    ""Processor"":""https://wvsto-uat.cardconnect.com/itoke/ajax-tokenizer.html?sendcardtypingevent=true&invalidinputevent=true&tokenizewheninactive=true&unique=false&usecvv=true&useexpiry=true&formatinput=true&css=.error%7Bcolor%3Ared%3Bborder-color%3Ared%3B%7D"",
                    ""Origin"":""https://wvsto-uat.cardconnect.com""
                }
            }";
            var account = new Model.Account_Type { Id = 1, Configuration = configurationJson };
            mockAccounts.Setup(a => a.Load()).Returns(new List<Model.Account_Type> { account });

            mockMerchantTerminal.Setup(m => m.Load()).Returns(new List<Model.Iotp_Processor.Merchant> { merchant });

            var ex = Assert.Throws<Model.Iotp_Processor.IOTPException>(() => revenueSplit.Split(iotp));
            Assert.That(ex.getErrorCode(), Is.EqualTo(Model.Iotp_Processor.ErrorCode.STO_ACH_MISS_ACCT));
        }

        [Test]
        public void Split_ThrowsException_WhenAmountIsZeroOrNegative()
        {
            var split = new Model.Iotp_Processor.Schema.Split { Merchant = "M1", Terminal = "T1", Amount = 0 };
            var iotp = new Model.Iotp_Processor.Schema.Iotp { Payment = new Model.Iotp_Processor.Schema.Payment(), Splits = new List<Model.Iotp_Processor.Schema.Split> { split } };
            var configurationJson = @"{
                ""Action"":""SETL"",
                ""Active"":false,
                ""CardConnect"":{
                    ""AccountName"":""wvstouat-1"",
                    ""Password"":""haP[$=wywG^'Y.668Keq"",
                    ""ClientKey"":""3qZ7qW4FYXYs3uehTTdX2t72xTP45KkuC83ChP6722tdAj5Y8Lz6tDp4487ka44z"",
                    ""MerchantIdentifier"":""160000000088"",
                    ""Default"":false,
                    ""Processor"":""https://wvsto-uat.cardconnect.com/itoke/ajax-tokenizer.html?sendcardtypingevent=true&invalidinputevent=true&tokenizewheninactive=true&unique=false&usecvv=true&useexpiry=true&formatinput=true&css=.error%7Bcolor%3Ared%3Bborder-color%3Ared%3B%7D"",
                    ""Origin"":""https://wvsto-uat.cardconnect.com""
                }
            }";
            var account = new Model.Account_Type { Id = 1, Configuration = configurationJson };
            mockAccounts.Setup(a => a.Load()).Returns(new List<Model.Account_Type> { account });

            var ex = Assert.Throws<Model.Iotp_Processor.IOTPException>(() => revenueSplit.Split(iotp));
            Assert.That(ex.getErrorCode(), Is.EqualTo(Model.Iotp_Processor.ErrorCode.STO_ZERO_OR_NEGATIVE_AMT));
        }

        [Test]
        public void Split_ThrowsException_WhenTerminalLocksCreditCard()
        {
            var terminal = new Model.Iotp_Processor.Terminal { Terminal_Id = "T1", Account_Type = 1, Lock_Credit_Card = true };
            var merchant = new Model.Iotp_Processor.Merchant { Merchant_Id = "M1", Terminals = new List<Model.Iotp_Processor.Terminal> { terminal } };
            var split = new Model.Iotp_Processor.Schema.Split { Merchant = "M1", Terminal = "T1", Amount = 10 };
            var iotp = new Model.Iotp_Processor.Schema.Iotp
            {
                Payment = new Model.Iotp_Processor.Schema.Payment { Card = new Model.Iotp_Processor.Schema.Card() },
                Splits = new List<Model.Iotp_Processor.Schema.Split> { split }
            };
            var configurationJson = @"{
                ""Action"":""SETL"",
                ""Active"":false,
                ""CardConnect"":{
                    ""AccountName"":""wvstouat-1"",
                    ""Password"":""haP[$=wywG^'Y.668Keq"",
                    ""ClientKey"":""3qZ7qW4FYXYs3uehTTdX2t72xTP45KkuC83ChP6722tdAj5Y8Lz6tDp4487ka44z"",
                    ""MerchantIdentifier"":""160000000088"",
                    ""Default"":false,
                    ""Processor"":""https://wvsto-uat.cardconnect.com/itoke/ajax-tokenizer.html?sendcardtypingevent=true&invalidinputevent=true&tokenizewheninactive=true&unique=false&usecvv=true&useexpiry=true&formatinput=true&css=.error%7Bcolor%3Ared%3Bborder-color%3Ared%3B%7D"",
                    ""Origin"":""https://wvsto-uat.cardconnect.com""
                }
            }";

            var account = new Model.Account_Type { Id = 1, Configuration = configurationJson };
            mockAccounts.Setup(a => a.Load()).Returns(new List<Model.Account_Type> { account });
            mockMerchantTerminal.Setup(m => m.Load()).Returns(new List<Model.Iotp_Processor.Merchant> { merchant });

            var ex = Assert.Throws<Model.Iotp_Processor.IOTPException>(() => revenueSplit.Split(iotp));
            Assert.That(ex.getErrorCode(), Is.EqualTo(Model.Iotp_Processor.ErrorCode.STO_LOCK_CC));
        }

        [Test]
        public void Split_ThrowsException_WhenTerminalLocksACH()
        {
            var terminal = new Model.Iotp_Processor.Terminal { Terminal_Id = "T1", Account_Type = 1, Lock_ACH = true };
            var merchant = new Model.Iotp_Processor.Merchant { Merchant_Id = "M1", Terminals = new List<Model.Iotp_Processor.Terminal> { terminal } };
            var split = new Model.Iotp_Processor.Schema.Split { Merchant = "M1", Terminal = "T1", Amount = 10 };
            var iotp = new Model.Iotp_Processor.Schema.Iotp
            {
                Payment = new Model.Iotp_Processor.Schema.Payment { Ach_Web = new Model.Iotp_Processor.Schema.Ach_Web() },
                Splits = new List<Model.Iotp_Processor.Schema.Split> { split }
            };
            var configurationJson = @"{
                ""Action"":""SETL"",
                ""Active"":false,
                ""CardConnect"":{
                    ""AccountName"":""wvstouat-1"",
                    ""Password"":""haP[$=wywG^'Y.668Keq"",
                    ""ClientKey"":""3qZ7qW4FYXYs3uehTTdX2t72xTP45KkuC83ChP6722tdAj5Y8Lz6tDp4487ka44z"",
                    ""MerchantIdentifier"":""160000000088"",
                    ""Default"":false,
                    ""Processor"":""https://wvsto-uat.cardconnect.com/itoke/ajax-tokenizer.html?sendcardtypingevent=true&invalidinputevent=true&tokenizewheninactive=true&unique=false&usecvv=true&useexpiry=true&formatinput=true&css=.error%7Bcolor%3Ared%3Bborder-color%3Ared%3B%7D"",
                    ""Origin"":""https://wvsto-uat.cardconnect.com""
                }
            }";
            var account = new Model.Account_Type { Id = 1, Configuration = configurationJson };
            mockAccounts.Setup(a => a.Load()).Returns(new List<Model.Account_Type> { account });

            mockMerchantTerminal.Setup(m => m.Load()).Returns(new List<Model.Iotp_Processor.Merchant> { merchant });

            var ex = Assert.Throws<Model.Iotp_Processor.IOTPException>(() => revenueSplit.Split(iotp));
            Assert.That(ex.getErrorCode(), Is.EqualTo(Model.Iotp_Processor.ErrorCode.STO_LOCK_ACH));
        }
    }
}
