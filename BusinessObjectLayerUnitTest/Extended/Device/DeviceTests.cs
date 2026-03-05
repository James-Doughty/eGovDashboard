using NUnit.Framework;
using Moq;
using System.Threading.Tasks;
using BusinessObjectLayer;
using Model;
using DataAccessLayer;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using BusinessObjectLayer.Security;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Text.Json.Nodes;
using Org.BouncyCastle.Pqc.Crypto.Lms;
using TerminalDevice;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class DeviceTests
    {
        private Mock<DataAccessLayer.IDevice> _deviceMock;
        private Mock<IUserToken> _userTokenMock;
        private Mock<IAccount_Type> _accountTypeMock;
        private Mock<ILogger<Device>> _loggerMock;
        private Mock<TerminalDevice.IDevice> _terminalDeviceMock;
        private BusinessObjectLayer.Device _device;
        private Model.Device _testDevice;
        private Model.User _testUser;

        [SetUp]
        public void Setup()
        {
            _deviceMock = new Mock<DataAccessLayer.IDevice>();
            _userTokenMock = new Mock<IUserToken>();
            _accountTypeMock = new Mock<IAccount_Type>();
            _terminalDeviceMock = new Mock<TerminalDevice.IDevice>();
            _loggerMock = new Mock<ILogger<Device>>();
            _device = new BusinessObjectLayer.Device(_deviceMock.Object);
            _device = new BusinessObjectLayer.Device(_deviceMock.Object, _userTokenMock.Object, _accountTypeMock.Object,
                _terminalDeviceMock.Object, _loggerMock.Object);

            _testDevice = new Model.Device { Id = 1, Hsn = "Test Device" };
            _testUser = new Model.User { Id = 1 };

            // Arrange
            var userId = new Model.User { Id = 1 };
            _userTokenMock.Setup(ut => ut.GetUser()).ReturnsAsync(userId);
        }

        [Test]
        public async Task By_Id_Returns_Device_When_Id_Is_Valid()
        {
            // Arrange
            int? deviceId = 1;
            _deviceMock.Setup(d => d.By_Id(It.IsAny<int?>())).ReturnsAsync(_testDevice);

            // Act
            var result = await _device.By_Id(deviceId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(_testDevice.Id));
            Assert.That(result.Hsn, Is.EqualTo(_testDevice.Hsn));
        }

        [Test]
        public async Task Save_Returns_ActionResult_Valid_When_User_Is_Valid()
        {
            // Arrange
            _deviceMock.Setup(d => d.Save(It.IsAny<Model.Device>())).ReturnsAsync(_testDevice);

            // Act
            var result = await _device.Save(_testDevice);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.True);
            Assert.That(result.Object, Is.EqualTo(_testDevice));
        }

        [Test]
        public async Task Save_Throws_ArgumentException_When_User_Is_Missing()
        {
            _userTokenMock.Setup(ut => ut.GetUser()).ReturnsAsync(() => null);
            // Act & Assert
            var result = await _device.Save(_testDevice);
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Exception, Is.EqualTo("Missing User"));
        }

        [Test]
        public async Task Delete_Returns_ActionResult_Valid_When_Id_Is_Valid()
        {
            // Arrange
            int? deviceId = 1;
            _userTokenMock.Setup(u => u.GetUser()).ReturnsAsync(_testUser);
            _deviceMock.Setup(d => d.Delete(It.IsAny<int?>(), It.IsAny<int>())).ReturnsAsync(true);

            // Act
            var result = await _device.Delete(deviceId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.True);
        }

        [Test]
        public async Task Delete_Throws_ArgumentNullException_When_Id_Is_Null()
        {
            // Act
            var result = await _device.Delete(null);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Exception, Is.EqualTo("Missing Id parameter"));
        }

        [Test]
        public async Task Delete_Throws_ArgumentException_When_User_Is_Missing()
        {
            _userTokenMock.Setup(ut => ut.GetUser()).ReturnsAsync(() => null);
            // Arrange
            int? deviceId = 1;

            // Act
            var result = await _device.Delete(deviceId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Exception, Is.EqualTo("Missing User"));
        }

        [Test]
        public async Task Find_Devices_ValidAccountTypeId_ReturnsDevices()
        {
            // Arrange
            int accountTypeId = 1;
            var devices = new List<Model.Device>
            {
                new Model.Device { Id = 1, Account_Type_Id = accountTypeId }
            };
            var accountType = new Model.Account_Type
            {
                Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Account_Type_Processor
                {
                    Snap_Pay = new Model.SnapPay { Bolt = new Model.Bolt { Processor = "TestProcessor" } },
                    Card_Connect = new Model.CardConnect { Bolt = new Model.Bolt { Processor = "TestProcessor" } }
                })
            };

            _deviceMock.Setup(d => d.By_Account_Type_Id(accountTypeId)).ReturnsAsync(devices);
            _accountTypeMock.Setup(at => at.By_Id(accountTypeId)).ReturnsAsync(accountType);
            _terminalDeviceMock.Setup(td => td.Terminals()).ReturnsAsync(new TerminalDeviceLayer.Model.List_Terminals.Response { Terminals = new List<string> { "HSN1" } });

            // Act
            var result = await _device.Find_Devices(accountTypeId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(2));
            _loggerMock.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred during the Find Devices operation")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Never);
        }

        [Test]
        public async Task Find_Devices_ExceptionThrown_ReturnsNull()
        {
            // Arrange
            int accountTypeId = 1;

            _deviceMock.Setup(d => d.By_Account_Type_Id(accountTypeId)).ThrowsAsync(new Exception("Test exception"));

            // Act
            var result = await _device.Find_Devices(accountTypeId);

            // Assert
            Assert.That(result, Is.Null);
            _loggerMock.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred during the Find Devices operation")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Once);
        }

        [Test]
        public async Task Connect_ValidHsn_ReturnsSession()
        {
            // Arrange
            string hsn = "HSN1";
            var session = new TerminalDeviceLayer.Model.Session.Key { SessionKey = "SessionKey" };

            _terminalDeviceMock.Setup(td => td.Connect(hsn, true)).ReturnsAsync(session);
            _deviceMock.Setup(d => d.By_HSN(hsn)).ReturnsAsync(new Model.Device { Account_Type_Id = 1 });
            _accountTypeMock.Setup(at => at.By_Id(1)).ReturnsAsync(new Model.Account_Type
            {
                Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Account_Type_Processor
                {
                    Snap_Pay = new Model.SnapPay { Bolt = new Model.Bolt { Processor = "TestProcessor" } }
                })
            });

            // Act
            var result = await _device.Connect(hsn);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.SessionKey, Is.EqualTo(session.SessionKey));
            _loggerMock.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred during the Connect operation")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Never);
        }

        [Test]
        public async Task Connect_ExceptionThrown_ReturnsNull()
        {
            // Arrange
            string hsn = "HSN1";

            _terminalDeviceMock.Setup(td => td.Connect(hsn, true)).ThrowsAsync(new Exception("Test exception"));
            _deviceMock.Setup(d => d.By_HSN(hsn)).ReturnsAsync(new Model.Device { Account_Type_Id = 1 });
            _accountTypeMock.Setup(at => at.By_Id(1)).ReturnsAsync(new Model.Account_Type
            {
                Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Account_Type_Processor
                {
                    Snap_Pay = new Model.SnapPay { Bolt = new Model.Bolt { Processor = "TestProcessor" } }
                })
            });
            // Act
            var result = await _device.Connect(hsn);

            // Assert
            Assert.That(result, Is.Null);
            _loggerMock.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred during the Connect operation")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Once);
        }

        [Test]
        public async Task Disconnect_ValidSession_ReturnsTrue()
        {
            // Arrange
            var deviceDisconnect = new Model.Disconnect
            {
                HSN = "HSN1",
                Device_Session = new Model.Session { SessionKey = "SessionKey" }
            };

            _terminalDeviceMock.Setup(td => td.Disconnect(deviceDisconnect.HSN, deviceDisconnect.Device_Session.SessionKey)).ReturnsAsync(true);
            _deviceMock.Setup(d => d.By_HSN(deviceDisconnect.HSN)).ReturnsAsync(new Model.Device { Account_Type_Id = 1 });
            _accountTypeMock.Setup(at => at.By_Id(1)).ReturnsAsync(new Model.Account_Type
            {
                Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Account_Type_Processor
                {
                    Snap_Pay = new Model.SnapPay { Bolt = new Model.Bolt { Processor = "TestProcessor" } }
                })
            });

            // Act
            var result = await _device.Disconnect(deviceDisconnect);

            // Assert

            Assert.That(result, Is.True);
            _loggerMock.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred during the Disconnect operation")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Never);
        }

        [Test]
        public async Task Disconnect_ExceptionThrown_ReturnsFalse()
        {
            // Arrange
            var deviceDisconnect = new Model.Disconnect
            {
                HSN = "HSN1",
                Device_Session = new Model.Session { SessionKey = "SessionKey" }
            };

            _deviceMock.Setup(d => d.By_HSN(deviceDisconnect.HSN)).ReturnsAsync(new Model.Device { Account_Type_Id = 1 });
            _accountTypeMock.Setup(at => at.By_Id(1)).ReturnsAsync(new Model.Account_Type
            {
                Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Account_Type_Processor
                {
                    Snap_Pay = new Model.SnapPay { Bolt = new Model.Bolt { Processor = "TestProcessor" } }
                })
            });
            _terminalDeviceMock.Setup(td => td.Disconnect(deviceDisconnect.HSN, deviceDisconnect.Device_Session.SessionKey)).ThrowsAsync(new Exception("Test exception"));

            // Act
            var result = await _device.Disconnect(deviceDisconnect);

            // Assert
            Assert.That(result, Is.False);
            _loggerMock.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred during the Disconnect operation")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Once);
        }

        [Test]
        public async Task Ping_ValidSession_ReturnsPinged()
        {
            // Arrange
            var devicePing = new Model.Ping
            {
                HSN = "HSN1",
                Device_Session = new Model.Session { SessionKey = "SessionKey" }
            };
            var pingResponse = new TerminalDeviceLayer.Model.Ping.Response { Connected = "true" };

            _terminalDeviceMock.Setup(td => td.Ping(devicePing.HSN, devicePing.Device_Session.SessionKey)).ReturnsAsync(pingResponse);
            _deviceMock.Setup(d => d.By_HSN(devicePing.HSN)).ReturnsAsync(new Model.Device { Account_Type_Id = 1 });
            _accountTypeMock.Setup(at => at.By_Id(1)).ReturnsAsync(new Model.Account_Type
            {
                Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Account_Type_Processor
                {
                    Card_Connect = new Model.CardConnect { Bolt = new Model.Bolt { Processor = "TestProcessor" } }
                })
            });

            // Act
            var result = await _device.Ping(devicePing);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Connected, Is.EqualTo("true"));
            _loggerMock.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred during the Ping operation")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Never);
        }

        [Test]
        public async Task Ping_ExceptionThrown_ReturnsNull()
        {
            // Arrange
            var devicePing = new Model.Ping
            {
                HSN = "HSN1",
                Device_Session = new Model.Session { SessionKey = "SessionKey" }
            };

            _deviceMock.Setup(d => d.By_HSN(devicePing.HSN)).ReturnsAsync(new Model.Device { Account_Type_Id = 1 });
            _accountTypeMock.Setup(at => at.By_Id(1)).ReturnsAsync(new Model.Account_Type
            {
                Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Account_Type_Processor
                {
                    Snap_Pay = new Model.SnapPay { Bolt = new Model.Bolt { Processor = "TestProcessor" } }
                })
            });
            _terminalDeviceMock.Setup(td => td.Ping(devicePing.HSN, devicePing.Device_Session.SessionKey)).ThrowsAsync(new Exception("Test exception"));

            // Act
            var result = await _device.Ping(devicePing);

            // Assert
            Assert.That(result, Is.Null);
            _loggerMock.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred during the Ping operation")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Once);
        }

        [Test]
        public async Task TerminalDetails_ValidHsn_ReturnsDetails()
        {
            // Arrange
            string hsn = "HSN1";

            var terminalDetails = new TerminalDeviceLayer.Model.Terminal_Details.Response
            {
                Terminal_Details = new List<TerminalDeviceLayer.Model.Terminal_Details.Terminal_Detail>
                {
                    new TerminalDeviceLayer.Model.Terminal_Details.Terminal_Detail
                    {
                        HSN = hsn,
                        Connected = true,
                        Device_Type = "Type1",
                        Environment = "Env1",
                        Name = "Terminal1",
                        Device_Capabilities = new TerminalDeviceLayer.Model.Terminal_Details.Capabilities
                        {
                            EMV = true,
                            MSR = true,
                            NFC = true,
                            Pin_Pad = true,
                            Printer = true,
                            Screen_Dimension_X = "800",
                            Screen_Dimension_Y = "600",
                            Signature = true
                        }
                    }
                }
            };

            _terminalDeviceMock.Setup(td => td.Terminal_Details()).ReturnsAsync(terminalDetails);
            _deviceMock.Setup(d => d.By_HSN(hsn)).ReturnsAsync(new Model.Device { Account_Type_Id = 1 });
            _accountTypeMock.Setup(at => at.By_Id(1)).ReturnsAsync(new Model.Account_Type
            {
                Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Account_Type_Processor
                {
                    Snap_Pay = new Model.SnapPay { Bolt = new Model.Bolt { Processor = "TestProcessor" } }
                })
            });

            // Act
            var result = await _device.TerminalDetails(hsn);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.HSN, Is.EqualTo(hsn));
            Assert.That(result.Connected, Is.True);

            _loggerMock.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred during the Terminal Details operation")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Never);
        }

        [Test]
        public async Task TerminalDetails_ExceptionThrown_ReturnsNull()
        {
            // Arrange
            string hsn = "HSN1";

            _deviceMock.Setup(d => d.By_HSN(hsn)).ReturnsAsync(new Model.Device { Account_Type_Id = 1 });
            _accountTypeMock.Setup(at => at.By_Id(1)).ReturnsAsync(new Model.Account_Type
            {
                Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Account_Type_Processor
                {
                    Snap_Pay = new Model.SnapPay { Bolt = new Model.Bolt { Processor = "TestProcessor" } }
                })
            });
            _terminalDeviceMock.Setup(td => td.Terminal_Details()).ThrowsAsync(new Exception("Test exception"));

            // Act
            var result = await _device.TerminalDetails(hsn);

            // Assert
            Assert.That(result, Is.Null);
            _loggerMock.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred during the Terminal Details operation")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Once);
        }

        [Test]
        public async Task Display_ValidInput_ReturnsTrue()
        {
            // Arrange
            var deviceDisplay = new Model.Display
            {
                HSN = "HSN1",
                Device_Session = new Model.Session { SessionKey = "SessionKey" },
                Text = "Test Text"
            };

            _terminalDeviceMock.Setup(td => td.Display(deviceDisplay.HSN, deviceDisplay.Text, deviceDisplay.Device_Session.SessionKey)).ReturnsAsync(true);
            _deviceMock.Setup(d => d.By_HSN(deviceDisplay.HSN)).ReturnsAsync(new Model.Device { Account_Type_Id = 1 });
            _accountTypeMock.Setup(at => at.By_Id(1)).ReturnsAsync(new Model.Account_Type
            {
                Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Account_Type_Processor
                {
                    Snap_Pay = new Model.SnapPay { Bolt = new Model.Bolt { Processor = "TestProcessor" } }
                })
            });

            // Act
            var result = await _device.Display(deviceDisplay);

            // Assert
            Assert.That(result, Is.True);

            _loggerMock.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred during the Display operation")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Never);
        }

        [Test]
        public async Task Display_ExceptionThrown_ReturnsNull()
        {
            // Arrange
            var deviceDisplay = new Model.Display
            {
                HSN = "HSN1",
                Device_Session = new Model.Session { SessionKey = "SessionKey" },
                Text = "Test Text"
            };

            _deviceMock.Setup(d => d.By_HSN(deviceDisplay.HSN)).ReturnsAsync(new Model.Device { Account_Type_Id = 1 });
            _accountTypeMock.Setup(at => at.By_Id(1)).ReturnsAsync(new Model.Account_Type
            {
                Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Account_Type_Processor
                {
                    Snap_Pay = new Model.SnapPay { Bolt = new Model.Bolt { Processor = "TestProcessor" } }
                })
            });
            _terminalDeviceMock.Setup(td => td.Display(deviceDisplay.HSN, deviceDisplay.Text, deviceDisplay.Device_Session.SessionKey)).ThrowsAsync(new Exception("Test exception"));

            // Act
            var result = await _device.Display(deviceDisplay);

            // Assert
            Assert.That(result, Is.Null);
            _loggerMock.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred during the Display operation")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Once);
        }

        [Test]
        public async Task Clear_Display_ValidInput_ReturnsTrue()
        {
            // Arrange
            var deviceClearDisplay = new Model.Clear_Display
            {
                HSN = "HSN1",
                Device_Session = new Model.Session { SessionKey = "SessionKey" }
            };

            _terminalDeviceMock.Setup(td => td.Clear_Display(deviceClearDisplay.HSN, deviceClearDisplay.Device_Session.SessionKey)).ReturnsAsync(true);
            _deviceMock.Setup(d => d.By_HSN(deviceClearDisplay.HSN)).ReturnsAsync(new Model.Device { Account_Type_Id = 1 });
            _accountTypeMock.Setup(at => at.By_Id(1)).ReturnsAsync(new Model.Account_Type
            {
                Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Account_Type_Processor
                {
                    Snap_Pay = new Model.SnapPay { Bolt = new Model.Bolt { Processor = "TestProcessor" } }
                })
            });


            // Act
            var result = await _device.Clear_Display(deviceClearDisplay);

            // Assert
            Assert.That(result, Is.True);
            _loggerMock.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred during the Clear Display operation")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Never);
        }

        [Test]
        public async Task Clear_Display_ExceptionThrown_ReturnsNull()
        {
            // Arrange
            var deviceClearDisplay = new Model.Clear_Display
            {
                HSN = "HSN1",
                Device_Session = new Model.Session { SessionKey = "SessionKey" }
            };

            _terminalDeviceMock.Setup(td => td.Clear_Display(deviceClearDisplay.HSN, deviceClearDisplay.Device_Session.SessionKey)).ThrowsAsync(new Exception("Test exception"));
            _deviceMock.Setup(d => d.By_HSN(deviceClearDisplay.HSN)).ReturnsAsync(new Model.Device { Account_Type_Id = 1 });
            _accountTypeMock.Setup(at => at.By_Id(1)).ReturnsAsync(new Model.Account_Type
            {
                Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Account_Type_Processor
                {
                    Snap_Pay = new Model.SnapPay { Bolt = new Model.Bolt { Processor = "TestProcessor" } }
                })
            });

            // Act
            var result = await _device.Clear_Display(deviceClearDisplay);

            // Assert
            Assert.That(result, Is.Null);
            _loggerMock.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred during the Clear Display operation")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Once);
        }

        [Test]
        public async Task Read_Card_ValidInput_ReturnsCardRead()
        {
            // Arrange
            var deviceReadCard = new Model.Read_Card
            {
                HSN = "HSN1",
                Device_Session = new Model.Session { SessionKey = "SessionKey" },
                IncludePIN = true,
                AID = "AID1",
                Amount = 100,
                Beep = true,
                ConfirmAmount = true,
                GzipSignature = true,
                IncludeAmountDisplay = true,
                IncludeSignature = true,
                SignatureDimensions = "32x32",
                SignatureFormat = "Format1",
                SignatureImageType = "Type1"
            };
            var cardReadResponse = new TerminalDeviceLayer.Model.Read_Card.Response
            {
                Expiry = "12/25",
                Fee_Amount = "110",
                Fee_Authorization_Code = "AuthCode1",
                Fee_Format = "Format1",
                Fee_Type = "Type1",
                Fee_Merchant_Id = "MerchantId1",
                Fee_Retrieval_Reference = "Retref1",
                Fee_Value = "Value1",
                Name = "Card1",
                Signature = "Signature1",
                Single_Use_Token = false,
                Token = "Token1"
            };

            _terminalDeviceMock.Setup(td => td.Read_Card(It.IsAny<TerminalDeviceLayer.Model.Read_Card.Request>(), deviceReadCard.Device_Session.SessionKey)).ReturnsAsync(cardReadResponse);
            _deviceMock.Setup(d => d.By_HSN(deviceReadCard.HSN)).ReturnsAsync(new Model.Device { Account_Type_Id = 1 });
            _accountTypeMock.Setup(at => at.By_Id(1)).ReturnsAsync(new Model.Account_Type
            {
                Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Account_Type_Processor
                {
                    Snap_Pay = new Model.SnapPay { Bolt = new Model.Bolt { Processor = "TestProcessor" } }
                })
            });

            // Act
            var result = await _device.Read_Card(deviceReadCard);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That( result.Expiry, Is.EqualTo(cardReadResponse.Expiry));

            _loggerMock.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred during the Read Card operation")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Never);
        }

        [Test]
        public async Task Read_Card_ExceptionThrown_ReturnsNull()
        {
            // Arrange
            var deviceReadCard = new Model.Read_Card
            {
                HSN = "HSN1",
                Device_Session = new Model.Session { SessionKey = "SessionKey" },
                IncludePIN = true,
                AID = "AID1",
                Amount = 100,
                Beep = true,
                ConfirmAmount = true,
                GzipSignature = true,
                IncludeAmountDisplay = true,
                IncludeSignature = true,
                SignatureDimensions = "32x32",
                SignatureFormat = "Format1",
                SignatureImageType = "Type1"
            };

            _terminalDeviceMock.Setup(td => td.Read_Card(It.IsAny<TerminalDeviceLayer.Model.Read_Card.Request>(), deviceReadCard.Device_Session.SessionKey)).ThrowsAsync(new Exception("Test exception"));
            _deviceMock.Setup(d => d.By_HSN(deviceReadCard.HSN)).ReturnsAsync(new Model.Device { Account_Type_Id = 1 });
            _accountTypeMock.Setup(at => at.By_Id(1)).ReturnsAsync(new Model.Account_Type
            {
                Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Account_Type_Processor
                {
                    Snap_Pay = new Model.SnapPay { Bolt = new Model.Bolt { Processor = "TestProcessor" } }
                })
            });

            // Act
            var result = await _device.Read_Card(deviceReadCard);

            // Assert
            Assert.That(result, Is.Null);
            _loggerMock.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred during the Read Card operation")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Once);
        }

        [Test]
        public async Task Read_Confirmation_ValidInput_ReturnsConfirmationRead()
        {
            // Arrange
            var deviceReadConfirmation = new Model.Read_Confirmation
            {
                HSN = "HSN1",
                Device_Session = new Model.Session { SessionKey = "SessionKey" },
                Prompt = "Confirm?",
                Beep = true
            };
            var confirmationResponse = new TerminalDeviceLayer.Model.Read_Confirmation.Response { Confirmed = true };

            _terminalDeviceMock.Setup(td => td.Read_Confirmation(deviceReadConfirmation.HSN, deviceReadConfirmation.Prompt, deviceReadConfirmation.Device_Session.SessionKey, deviceReadConfirmation.Beep)).ReturnsAsync(confirmationResponse);
            _deviceMock.Setup(d => d.By_HSN(deviceReadConfirmation.HSN)).ReturnsAsync(new Model.Device { Account_Type_Id = 1 });
            _accountTypeMock.Setup(at => at.By_Id(1)).ReturnsAsync(new Model.Account_Type
            {
                Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Account_Type_Processor
                {
                    Snap_Pay = new Model.SnapPay { Bolt = new Model.Bolt { Processor = "TestProcessor" } }
                })
            });

            // Act
            var result = await _device.Read_Confirmation(deviceReadConfirmation);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Confirmed, Is.True);
            _loggerMock.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred during the Read Confirmation operation")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Never);
        }

        [Test]
        public async Task Read_Confirmation_ExceptionThrown_ReturnsNull()
        {
            // Arrange
            var deviceReadConfirmation = new Model.Read_Confirmation
            {
                HSN = "HSN1",
                Device_Session = new Model.Session { SessionKey = "SessionKey" },
                Prompt = "Confirm?",
                Beep = true
            };

            _terminalDeviceMock.Setup(td => td.Read_Confirmation(deviceReadConfirmation.HSN, deviceReadConfirmation.Prompt, deviceReadConfirmation.Device_Session.SessionKey, deviceReadConfirmation.Beep)).ThrowsAsync(new Exception("Test exception"));
            _deviceMock.Setup(d => d.By_HSN(deviceReadConfirmation.HSN)).ReturnsAsync(new Model.Device { Account_Type_Id = 1 });
            _accountTypeMock.Setup(at => at.By_Id(1)).ReturnsAsync(new Model.Account_Type
            {
                Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Account_Type_Processor
                {
                    Snap_Pay = new Model.SnapPay { Bolt = new Model.Bolt { Processor = "TestProcessor" } }
                })
            });

            // Act
            var result = await _device.Read_Confirmation(deviceReadConfirmation);

            // Assert
            Assert.That(result, Is.Null);
            _loggerMock.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred during the Read Confirmation operation")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Once);
        }

        [Test]
        public async Task Read_Input_ValidInput_ReturnsInputRead()
        {
            // Arrange
            var deviceReadInput = new Model.Read_Input
            {
                HSN = "HSN1",
                Device_Session = new Model.Session { SessionKey = "SessionKey" },
                Prompt = "Enter input:",
                Format = "Format1",
                Beep = true
            };
            var inputResponse = new TerminalDeviceLayer.Model.Read_Input.Response { Input = "Input1" };

            _terminalDeviceMock.Setup(td => td.Read_Input(deviceReadInput.HSN, deviceReadInput.Prompt, deviceReadInput.Device_Session.SessionKey, deviceReadInput.Format, deviceReadInput.Beep)).ReturnsAsync(inputResponse);
            _deviceMock.Setup(d => d.By_HSN(deviceReadInput.HSN)).ReturnsAsync(new Model.Device { Account_Type_Id = 1 });
            _accountTypeMock.Setup(at => at.By_Id(1)).ReturnsAsync(new Model.Account_Type
            {
                Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Account_Type_Processor
                {
                    Snap_Pay = new Model.SnapPay { Bolt = new Model.Bolt { Processor = "TestProcessor" } }
                })
            });

            // Act
            var result = await _device.Read_Input(deviceReadInput);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Input, Is.EqualTo(inputResponse.Input));
            _loggerMock.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred during the Read Input operation")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Never);
        }

        [Test]
        public async Task Read_Input_ExceptionThrown_ReturnsNull()
        {
            // Arrange
            var deviceReadInput = new Model.Read_Input
            {
                HSN = "HSN1",
                Device_Session = new Model.Session { SessionKey = "SessionKey" },
                Prompt = "Enter input:",
                Format = "Format1",
                Beep = true
            };

            _terminalDeviceMock.Setup(td => td.Read_Input(deviceReadInput.HSN, deviceReadInput.Prompt, deviceReadInput.Device_Session.SessionKey, deviceReadInput.Format, deviceReadInput.Beep)).ThrowsAsync(new Exception("Test exception"));
            _deviceMock.Setup(d => d.By_HSN(deviceReadInput.HSN)).ReturnsAsync(new Model.Device { Account_Type_Id = 1 });
            _accountTypeMock.Setup(at => at.By_Id(1)).ReturnsAsync(new Model.Account_Type
            {
                Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Account_Type_Processor
                {
                    Snap_Pay = new Model.SnapPay { Bolt = new Model.Bolt { Processor = "TestProcessor" } }
                })
            });

            // Act
            var result = await _device.Read_Input(deviceReadInput);

            // Assert
            Assert.That(result, Is.Null);
            _loggerMock.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred during the Read Input operation")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Once);
        }

        [Test]
        public async Task Read_Manual_ValidInput_ReturnsManualRead()
        {
            // Arrange
            var deviceReadManual = new Model.Read_Manual
            {
                HSN = "HSN1",
                Device_Session = new Model.Session { SessionKey = "SessionKey" },
                Amount = 100,
                Beep = true,
                GzipSignature = true,
                IncludeSignature = true,
                SignatureDimensions = "32x32",
                SignatureFormat = "Format1",
                SignatureImageType = "Type1",
                IncludeExpirationDate = true
            };
            var manualReadResponse = new TerminalDeviceLayer.Model.Read_Manual.Response
            {
                Expiry = "12/25",
                Fee_Amount = 1.00,
                Fee_Authorization_Code = "AuthCode1",
                Fee_Format = "Format1",
                Fee_Type = "Type1",
                Fee_Merchant_Id = "MerchantId1",
                Fee_Retrieval_Reference = "Retref1",
                Fee_Value = "Value1",
                Signature = "Signature1",
                Token = "Token1",
            };

            _terminalDeviceMock.Setup(td => td.Read_Manual(It.IsAny<TerminalDeviceLayer.Model.Read_Manual.Request>(), deviceReadManual.Device_Session.SessionKey)).ReturnsAsync(manualReadResponse);
            _deviceMock.Setup(d => d.By_HSN(deviceReadManual.HSN)).ReturnsAsync(new Model.Device { Account_Type_Id = 1 });
            _accountTypeMock.Setup(at => at.By_Id(1)).ReturnsAsync(new Model.Account_Type
            {
                Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Account_Type_Processor
                {
                    Snap_Pay = new Model.SnapPay { Bolt = new Model.Bolt { Processor = "TestProcessor" } }
                })
            });

            // Act
            var result = await _device.Read_Manual(deviceReadManual);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Expiry, Is.EqualTo(manualReadResponse.Expiry));

            _loggerMock.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred during the Read Manual operation")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Never);
        }

        [Test]
        public async Task Read_Manual_ExceptionThrown_ReturnsNull()
        {
            // Arrange
            var deviceReadManual = new Model.Read_Manual
            {
                HSN = "HSN1",
                Device_Session = new Model.Session { SessionKey = "SessionKey" },
                Amount = 100,
                Beep = true,
                GzipSignature = true,
                IncludeSignature = true,
                SignatureDimensions = "32x32",
                SignatureFormat = "Format1",
                SignatureImageType = "Type1",
                IncludeExpirationDate = true
            };

            _deviceMock.Setup(d => d.By_HSN(deviceReadManual.HSN)).ReturnsAsync(new Model.Device { Account_Type_Id = 1 });
            _accountTypeMock.Setup(at => at.By_Id(1)).ReturnsAsync(new Model.Account_Type
            {
                Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Account_Type_Processor
                {
                    Snap_Pay = new Model.SnapPay { Bolt = new Model.Bolt { Processor = "TestProcessor" } }
                })
            });
            _terminalDeviceMock.Setup(td => td.Read_Manual(It.IsAny<TerminalDeviceLayer.Model.Read_Manual.Request>(), deviceReadManual.Device_Session.SessionKey)).ThrowsAsync(new Exception("Test exception"));

            // Act
            var result = await _device.Read_Manual(deviceReadManual);

            // Assert
            Assert.That(result, Is.Null);

            _loggerMock.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred during the Read Manual operation")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Once);
        }

        [Test]
        public async Task Cancel_ValidInput_ReturnsTrue()
        {
            // Arrange
            var deviceCancel = new Model.Cancel
            {
                HSN = "HSN1",
                Device_Session = new Model.Session { SessionKey = "SessionKey" }
            };

            _terminalDeviceMock.Setup(td => td.Cancel(deviceCancel.HSN, deviceCancel.Device_Session.SessionKey)).ReturnsAsync(true);
            _deviceMock.Setup(d => d.By_HSN(deviceCancel.HSN)).ReturnsAsync(new Model.Device { Account_Type_Id = 1 });
            _accountTypeMock.Setup(at => at.By_Id(1)).ReturnsAsync(new Model.Account_Type
            {
                Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Account_Type_Processor
                {
                    Snap_Pay = new Model.SnapPay { Bolt = new Model.Bolt { Processor = "TestProcessor" } }
                })
            });

            // Act
            var result = await _device.Cancel(deviceCancel);

            // Assert
            Assert.That(result, Is.True);

            _loggerMock.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred during the Cancel operation")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Never);
        }

        [Test]
        public async Task Cancel_ExceptionThrown_ReturnsNull()
        {
            // Arrange
            var deviceCancel = new Model.Cancel
            {
                HSN = "HSN1",
                Device_Session = new Model.Session { SessionKey = "SessionKey" }
            };

            _terminalDeviceMock.Setup(td => td.Cancel(deviceCancel.HSN, deviceCancel.Device_Session.SessionKey)).ThrowsAsync(new Exception("Test exception"));
            _deviceMock.Setup(d => d.By_HSN(deviceCancel.HSN)).ReturnsAsync(new Model.Device { Account_Type_Id = 1 });
            _accountTypeMock.Setup(at => at.By_Id(1)).ReturnsAsync(new Model.Account_Type
            {
                Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Account_Type_Processor
                {
                    Snap_Pay = new Model.SnapPay { Bolt = new Model.Bolt { Processor = "TestProcessor" } }
                })
            });

            // Act
            var result = await _device.Cancel(deviceCancel);

            // Assert
            Assert.That(result, Is.Null);

            _loggerMock.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred during the Cancel operation")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Once);
        }

        [Test]
        public async Task Cancel_ReturnsNull()
        {
            // Arrange
            var deviceCancel = new Model.Cancel
            {
                HSN = "HSN1",
                Device_Session = null
            };

            _terminalDeviceMock.Setup(td => td.Cancel(deviceCancel.HSN, null)).ReturnsAsync(true);
            _deviceMock.Setup(d => d.By_HSN(deviceCancel.HSN)).ReturnsAsync(new Model.Device { Account_Type_Id = 1 });
            _accountTypeMock.Setup(at => at.By_Id(1)).ReturnsAsync(new Model.Account_Type
            {
                Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Account_Type_Processor
                {
                    Snap_Pay = new Model.SnapPay { Bolt = new Model.Bolt { Processor = "TestProcessor" } }
                })
            });

            // Act
            var result = await _device.Cancel(deviceCancel);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task Ping_InvalidHsn_ReturnsNull()
        {
            // Arrange
            var devicePing = new Model.Ping
            {
                HSN = "HSN1",
                Device_Session = new Model.Session { SessionKey = "SessionKey" }
            };

            _deviceMock.Setup(d => d.By_HSN(devicePing.HSN)).ThrowsAsync(new Exception("An error occurred during the Ping operation"));
            _accountTypeMock.Setup(at => at.By_Id(1)).ReturnsAsync(new Model.Account_Type
            {
                Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Account_Type_Processor
                {
                    Snap_Pay = new Model.SnapPay { Bolt = null }
                })
            });
            _terminalDeviceMock.Setup(td => td.Ping(devicePing.HSN, devicePing.Device_Session.SessionKey)).ThrowsAsync(new Exception("Test exception"));

            // Act
            var result = await _device.Ping(devicePing);

            // Assert
            Assert.That(result, Is.Null);
            _loggerMock.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred during the Configure Device operation")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Once);
        }

    }
}
