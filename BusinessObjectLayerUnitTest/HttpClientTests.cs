using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using BusinessObjectLayer;
using Moq;
using Moq.Protected;
using NUnit.Framework;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class HttpClientTests
    {
        private Mock<HttpMessageHandler> _mockHandler;
        private IHttpClient _client;

        [SetUp]
        public void Setup()
        {
            _mockHandler = new Mock<HttpMessageHandler>(MockBehavior.Strict);
            var httpClient = new System.Net.Http.HttpClient(_mockHandler.Object);
            _client = new HttpClient();
            _client.Client = httpClient;
        }

        // 1. Normal expected input
        [Test]
        public async Task GetStringAsync_WithValidUrl_ReturnsExpectedContent()
        {
            var expected = "Hello, world!";
            var requestUri = "https://example.com";

            _mockHandler
                .Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.Method == HttpMethod.Get),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent(expected)
                });

            var result = await _client.GetStringAsync(requestUri);

            Assert.That(result, Is.EqualTo(expected));
        }

        //// 2. Edge case: null URI
        //[Test]
        //public void GetStringAsync_WithNullUri_ThrowsArgumentNullException()
        //{
        //    Assert.That(async () => await _client.GetStringAsync((string)null),
        //        Throws.TypeOf<ArgumentNullException>());
        //}

        //// 3. Edge case: cancellation
        //[Test]
        //public void GetStringAsync_WithCancelledToken_ThrowsTaskCanceledException()
        //{
        //    var requestUri = "https://example.com";
        //    var cts = new CancellationTokenSource();
        //    cts.Cancel();

        //    Assert.That(async () => await _client.GetStringAsync(requestUri, cts.Token),
        //        Throws.TypeOf<TaskCanceledException>());
        //}

        //// 4. Invalid input: malformed URI
        //[Test]
        //public void GetStringAsync_WithMalformedUri_ThrowsUriFormatException()
        //{
        //    var malformedUri = "ht!tp://bad_url";

        //    Assert.That(async () => await _client.GetStringAsync(malformedUri),
        //        Throws.TypeOf<UriFormatException>());
        //}

        // 5. Normal: GetByteArrayAsync returns expected bytes
        [Test]
        public async Task GetByteArrayAsync_ReturnsExpectedBytes()
        {
            var expectedBytes = new byte[] { 1, 2, 3 };
            var requestUri = "https://example.com";

            _mockHandler
                .Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.Method == HttpMethod.Get),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new ByteArrayContent(expectedBytes)
                });

            var result = await _client.GetByteArrayAsync(requestUri);

            Assert.That(result, Is.EqualTo(expectedBytes));
        }

        // 6. Normal: GetStreamAsync returns stream
        [Test]
        public async Task GetStreamAsync_ReturnsStream()
        {
            var content = "stream content";
            var requestUri = "https://example.com";
            var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(content));

            _mockHandler
                .Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.Method == HttpMethod.Get),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StreamContent(stream)
                });

            var result = await _client.GetStreamAsync(requestUri);

            using var reader = new StreamReader(result);
            var resultContent = await reader.ReadToEndAsync();

            Assert.That(resultContent, Is.EqualTo(content));
        }
    }
}
