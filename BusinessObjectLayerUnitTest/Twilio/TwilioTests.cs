
using NUnit.Framework;
using Moq;
using System.Threading.Tasks;
using BusinessObjectLayer;
using Twilio.Rest.Verify.V2;
using Twilio.Rest.Verify.V2.Service;
using Twilio;
using Microsoft.Extensions.Configuration;
using System.Threading.Channels;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class TwilioTests
    {
        private Mock<DataAccessLayer.IConfiguration> _mockConfiguration;
        private Mock<IConfigurationSection> _mockConfigurationSection;
        private Mock<ITwilioClient> _mockTwilioClient;
        private Twilio _twilio;

        [SetUp]
        public void Setup()
        {
            _mockConfiguration = new Mock<DataAccessLayer.IConfiguration>();
            _mockConfigurationSection = new Mock<IConfigurationSection>();
            _mockTwilioClient = new Mock<ITwilioClient>();
            _twilio = new Twilio(_mockTwilioClient.Object, _mockConfiguration.Object);
        }

        [Test]
        public async Task SendVerificationCode_WithValidPhoneNumberAndSmsChannel_ReturnsVerificationResource()
        {
            // Arrange
            var to = "234567890";
            var channel = "sms";
            var twoFactorAuthConfig = new Model.Two_Factor_Authentication
            {
                AccountSID = "test_account_sid",
                AuthToken = "test_auth_token",
                ServiceSID = "test_service_sid"
            };

            _mockConfigurationSection.Setup(x => x.Value).Returns(Newtonsoft.Json.JsonConvert.SerializeObject(twoFactorAuthConfig));
            _mockConfiguration.Setup( x=> x.Two_Factor_Authentication()).ReturnsAsync(new Model.Configuration() { 
             Id= 1,
              Name="",
              Value = "{\"accountSID\":\"\",\"authToken\": \"\",\"serviceSID\": \"\",\"friendlyName\" : \"\",\"codeLength\" : 6}"
            } );

            var verificationResource = VerificationResource.FromJson("{" +
                "\"AccountSid\": \"test_sid\", " +
                "\"Amount\": \"amount\", " +
                "\"Channel\": \"sms\", " +
                "\"DateCreated\": \"date_created\", " +
                "\"DateUpdated\": \"date_updated\", " +
                "\"Payee\": \"payee\", " +
                "\"ServiceSid\": \"service_sid\", " +
                "\"Sid\": \"sid\", " +
                "\"SnaAttemptsErrorCodes\": \"sna_attempts_error_codes\", " +
                "\"Status\": \"pending\", " +
                "\"To\": \"to\", " +
                "\"URL\": \"https://example.com\", " +
                "\"valid\": true}");

            _mockTwilioClient.Setup(t => t.Init(It.IsAny<string>(), It.IsAny<string>())).Verifiable();
            _mockTwilioClient.Setup(t => t.Create(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(verificationResource);

            // Act
            var result = await _twilio.SendVerificationCode(to, channel);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.True);
            Assert.That(result.Status, Is.EqualTo("pending"));
        }

        [Test]
        public async Task SendVerificationCode_WithInvalidPhoneNumber_ReturnsInvalidVerificationResource()
        {
            // Arrange
            var to = "+234567890";
            var channel = "sms";
            var twoFactorAuthConfig = new Model.Two_Factor_Authentication
            {
                AccountSID = "test_account_sid",
                AuthToken = "test_auth_token",
                ServiceSID = "test_service_sid"
            };

            _mockConfigurationSection.Setup(x => x.Value).Returns(Newtonsoft.Json.JsonConvert.SerializeObject(twoFactorAuthConfig));
            _mockConfiguration.Setup(x => x.Two_Factor_Authentication()).ReturnsAsync(new Model.Configuration()
            {
                Id = 1,
                Name = "",
                Value = ""
            });

            // Act
            var result = await _twilio.SendVerificationCode(to, channel);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Status, Is.EqualTo("2FA not set up"));
        }


        [Test]
        public async Task SendVerificationCode_2FANotSetup_ReturnsInvalidVerificationResource()
        {
            // Arrange
            var to = "+234567890";
            var channel = "sms";
            var twoFactorAuthConfig = new Model.Two_Factor_Authentication
            {
                AccountSID = "test_account_sid",
                AuthToken = "test_auth_token",
                ServiceSID = "test_service_sid"
            };

            _mockConfigurationSection.Setup(x => x.Value).Returns(()=> null);
            _mockConfiguration.Setup(x => x.Two_Factor_Authentication()).ReturnsAsync(() => null);

            // Act
            var result = await _twilio.SendVerificationCode(to, channel);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Status, Is.EqualTo("2FA not set up"));
        }

        [Test]
        public async Task VerifyCode_WithValidCodeAndSid_ReturnsValidVerificationCheckResource()
        {
            // Arrange
            var to = "1234567890";
            var channel = "sms";
            var code = "1234567";
             var sid = "test_sid";
            var twoFactorAuthConfig = new Model.Two_Factor_Authentication
            {
                AccountSID = "test_account_sid",
                AuthToken = "test_auth_token",
                ServiceSID = "test_service_sid"
            };

            _mockConfigurationSection.Setup(x => x.Value).Returns(Newtonsoft.Json.JsonConvert.SerializeObject(twoFactorAuthConfig));
            _mockConfiguration.Setup(x => x.Two_Factor_Authentication()).ReturnsAsync(new Model.Configuration()
            {
                Id = 1,
                Name = "",
                Value = "{\"accountSID\":\"\",\"authToken\": \"\",\"serviceSID\": \"\",\"friendlyName\" : \"\",\"codeLength\" : 6}"
            });

            var verificationCheckResource = VerificationCheckResource.FromJson(
                "{" +
                "\"AccountSid\": \"test_sid\", " +
                "\"Amount\": \"amount\", " +
                "\"Channel\": \"sms\", " +
                "\"DateCreated\": \"date_created\", " +
                "\"DateUpdated\": \"date_updated\", " +
                "\"Payee\": \"payee\", " +
                "\"ServiceSid\": \"service_sid\", " +
                "\"Sid\": \"sid\", " +
                "\"SnaAttemptsErrorCodes\": \"sna_attempts_error_codes\", " +
                "\"Status\": \"approved\", " +
                "\"To\": \"to\", " +
                "\"valid\": true}");

            _mockTwilioClient.Setup(t => t.Init(It.IsAny<string>(), It.IsAny<string>())).Verifiable();
            _mockTwilioClient.Setup(t => t.Validate(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(verificationCheckResource);

            // Act
            var result = await _twilio.VerifyCode(to, code, sid);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.True);
            Assert.That(result.Status, Is.EqualTo("approved"));
        }

        [Test]
        public async Task VerifyCode_WithInvalidCode_ReturnsInvalidVerificationCheckResource()
        {
            // Arrange
            var to = "+234567890";
            var code = "invalid_code";
            var sid = "test_sid";
            var twoFactorAuthConfig = new Model.Two_Factor_Authentication
            {
                AccountSID = "test_account_sid",
                AuthToken = "test_auth_token",
                ServiceSID = "test_service_sid"
            };

            _mockConfigurationSection.Setup(x => x.Value).Returns(Newtonsoft.Json.JsonConvert.SerializeObject(twoFactorAuthConfig));
            _mockConfiguration.Setup(x => x.Two_Factor_Authentication()).ReturnsAsync(new Model.Configuration()
            {
                Id = 1,
                Name = "",
                Value = ""
            });

            // Act
            var result = await _twilio.VerifyCode(to, code, sid);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.False);
        }
    }
}
