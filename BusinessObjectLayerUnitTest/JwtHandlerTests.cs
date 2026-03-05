//using BusinessObjectLayer.Security.JWT;
//using Microsoft.IdentityModel.Protocols.WSIdentity;
//using Moq;
//using NUnit.Framework;
//using System.Security.Claims;
//using System.Threading.Tasks;


//namespace BusinessObjectLayer.Tests.Login.JWT
//{
//    [TestFixture]
//    public class JwtHandlerTests
//    {
//        private Mock<IToken> token = new Mock<IToken>(); // IToken dependency injected in the constructor
//        private Mock<IToken> invalid_token = new Mock<IToken>(); // IToken dependency injected in the constructor

//        private Model.User user;
//        private IEnumerable<Claim> claims;


//    [SetUp]
//        public void SetUp()
//        {
//            token.Setup(t => t.Current()).ReturnsAsync(new Model.Token()
//            {
//                Active = true,
//                Deactivated = null,
//                Audience = "wvegov.wvsto.com",
//                Id = 0,
//                Issuer = "https://issuer.wvsto.com",
//                Key = "[6ke3;:%Y.b_hj$(jV=Z1y@AmX81<O']K1fy6Db'Ha1]OWzbeai$hvu&!sf6YStI]n'+'h(''LLt[$z+TCF>CY=\"0BpSMnxtX3H{vGJgBlV@Xgq^6;Kvr._Q{Bxr4mU]",
//                Lifetime = 60,
//                Recordstate = Model.RecordState.Current,
//                Time_Stamp = DateTime.Now
//            });

//            invalid_token.Setup(t => t.Current()).ReturnsAsync(new Model.Token()
//            {
//                Active = true,
//                Deactivated = null,
//                Audience = "wvegov.wvsto.com",
//                Id = 0,
//                Issuer = "https://issuer.wvsto.com",
//                Key = null,
//                Lifetime = 60,
//                Recordstate = Model.RecordState.Current,
//                Time_Stamp = DateTime.Now
//            });

//            user = new Model.User
//            {
//                Id = 1,
//                Configuration = "{\"account\":{\"forms\":{\"userName\":\"test@wvsto.com\",\"password\":\"\",\"failedAttempts\":0,\"passwordExpiration\":\"\",\"passwordExpired\":false},\"microsoft\":{\"tid\":\"\",\"oid\":\"\",\"email\":\"test@wvsto.com\"},\"google\":{\"userId\":\"112621477298544811029\",\"email\":\"test@gmail.com\"},\"role_Id\":3,\"user_Status_Id\":2,\"authentication_Type_Id\":1,\"emailVerified\":true},\"contact\":{\"first\":\"\",\"last\":\"\",\"email\":\"test@wvsto.com\",\"phone\":\"111-111-1111\",\"fax\":\"\",\"address\":\"\",\"address2\":\"\",\"city\":\"\",\"state\":\"\",\"zip\":\"\",\"contact_Type_Id\":1}}",
//                Authentication_Type_Id = 1,
//                Recordstate = Model.RecordState.Current,
//                Role_Id = 3,
//                Time_Stamp = DateTime.Now,
//                User_Id_Stamp = 50,
//                User_Status_Id = 2
//            };

//            claims = new[] { new Claim("User.Model", Newtonsoft.Json.JsonConvert.SerializeObject(user)) };
//        }

//        [Test]
//        public async Task GenerateToken_WhenValidUser_ReturnsValidJwtToken()
//        {
//            // Arrange
//            var jwtHandler = new JwtHandler(token.Object);

//            // Act
//            var jwtToken = await jwtHandler.GenerateToken(claims);

//            // Assert
//            Assert.IsNotNull(jwtToken);
//            Assert.IsNotEmpty(jwtToken.token);
//        }

//        //[Test]
//        //public async Task GenerateToken_WhenValidUser_ReturnsValidJwtToken()
//        //{
//        //    // Arrange
//        //    var jwtHandler = new JwtHandler(token.Object);

//        //    // Act
//        //    var jwtToken = await jwtHandler.GenerateToken(user);

//        //    // Assert
//        //    Assert.IsNotNull(jwtToken);
//        //    Assert.IsNotEmpty(jwtToken);
//        //}

//        //[Test]
//        //public async Task GenerateToken_UserId_ReturnsValidJwtToken()
//        //{
//        //    // Arrange
//        //    var jwtHandler = new JwtHandler(token.Object);

//        //    // Act
//        //    var jwtToken = await jwtHandler.GenerateToken(user.Id);

//        //    // Assert
//        //    Assert.IsNotNull(jwtToken);
//        //    Assert.IsNotEmpty(jwtToken);
//        //}

//        [Test]
//        public async Task GenerateToken_WhenInvalidUser_ReturnsInValidNull()
//        {
//            // Arrange
//            var jwtHandler = new JwtHandler(invalid_token.Object);

//            // Act
//            var jwtToken = await jwtHandler.GenerateToken(claims);

//            // Assert
//            Assert.IsNull(jwtToken.token);
//            Assert.IsNull(jwtToken.expiration);
//        }


//        [Test]
//        public async Task ValidateToken_WhenValidUser_ReturnsValid()
//        {
//            // Arrange
//            var jwtHandler = new JwtHandler(token.Object);

//            // Act
//            var jwtToken = await jwtHandler.GenerateToken(claims);
//            var results = await jwtHandler.ValidateToken("Bearer " + jwtToken.token);
//            // Assert
//            Assert.IsNotNull(jwtToken);
//            Assert.IsNotEmpty(jwtToken.token);
//            Assert.IsTrue(results);
//        }


//        [Test]
//        public async Task ValidateToken_WhenInValidToken_ReturnsInValid()
//        {
//            // Arrange
//            var jwtHandlerValid = new JwtHandler(token.Object);
//            var jwtHandlerInvalid = new JwtHandler(invalid_token.Object);
//            // Act
//            var jwtToken = await jwtHandlerValid.GenerateToken(claims);
//            var results = await jwtHandlerInvalid.ValidateToken("aaaa" + jwtToken);
//            // Assert
//            Assert.IsFalse(results);
//        }

//        [Test]
//        public async Task ValidateToken_WhenInValidUser_ReturnsInValid()
//        {
//            // Arrange
//            var jwtHandler = new JwtHandler(token.Object);
//            // Act
//            var jwtToken = await jwtHandler.GenerateToken(claims);
//            var results = await jwtHandler.ValidateToken("aaaa" + jwtToken);
//            // Assert
//            Assert.IsNotNull(jwtToken);
//            Assert.IsNotEmpty(jwtToken.token);
//            Assert.IsFalse(results);
//        }


//        [Test]
//        public async Task ValidateToken_WhenGetUser_ReturnsUser()
//        {
//            // Arrange
//            var jwtHandler = new JwtHandler(token.Object);
//            // Act
//            var jwtToken = await jwtHandler.GenerateToken(claims);
//            var results = await jwtHandler.ParseToken(jwtToken.token);
//            // Assert
//            Assert.IsNotNull(jwtToken);
//            Assert.IsNotEmpty(jwtToken.token);

//            Assert.AreEqual(claims.FirstOrDefault().Value, results.Claims.FirstOrDefault().Value);
//        }

//        [Test]
//        public async Task GetUser_WhenGetUserInvalid_ReturnsNull()
//        {
//            // Arrange
//            var jwtHandler = new JwtHandler(token.Object);
//            // Act
//            var jwtToken = await jwtHandler.GenerateToken(claims);
//            var results = await jwtHandler.ParseToken("aaaa" + jwtToken);
//            // Assert
//            Assert.IsNull(results);
//        }

//        [Test]
//        public async Task GetUser_WhenTokenInvalid_ReturnsNull()
//        {
//            // Arrange
//            var jwtHandler = new JwtHandler(invalid_token.Object);
//            // Act
//            var jwtToken = await jwtHandler.GenerateToken(claims);
//            var results = await jwtHandler.ParseToken("aaaa" + jwtToken);
//            // Assert
//            Assert.IsNull(results);
//        }
//    }
//}