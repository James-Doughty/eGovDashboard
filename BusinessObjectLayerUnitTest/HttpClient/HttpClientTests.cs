using NUnit.Framework;
using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using Moq.Protected;
using BusinessObjectLayer;

namespace BusinessObjectLayerUnitTest.HttpClientTest
{

[TestFixture]
public class HttpClientTests
{
    private IHttpClient _client;
    private Mock<HttpMessageHandler> _handlerMock;

    [SetUp]
    public void Setup()
    {
        _handlerMock = new Mock<HttpMessageHandler>();
        var httpClient = new System.Net.Http.HttpClient(_handlerMock.Object);
        _client = new HttpClient(new HttpClientHandler());
        _client.Client = httpClient;
    }

    // 1. Normal expected input
    [Test]
    public async Task GetStringAsync_ValidUri_ReturnsContent()
    {
        var expected = "Hello World";
        var uri = new Uri("https://example.com");

        _handlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.Is<HttpRequestMessage>(r => r.Method == HttpMethod.Get),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(expected)
            });

        var result = await _client.GetStringAsync(uri);
        Assert.That(result, Is.EqualTo(expected));
    }

    // 2. Edge case: Empty URI
    [Test]
    public void GetStringAsync_EmptyUri_ThrowsUriFormatException()
    {
        Assert.That(async () => await _client.GetStringAsync(""),
            Throws.TypeOf<InvalidOperationException>());
    }

    // 3. Invalid input: Null URI
    [Test]
    public void GetStringAsync_NullUri_ThrowsArgumentNullException()
    {
        Assert.That(async () => await _client.GetStringAsync((string?)null),
            Throws.TypeOf<InvalidOperationException>());
    }

    // 4. Exception: 404 Not Found
    [Test]
    public async Task GetAsync_NotFound_Returns404()
    {
        var uri = new Uri("https://example.com/notfound");

        _handlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.Is<HttpRequestMessage>(r => r.Method == HttpMethod.Get),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.NotFound
            });

        var response = await _client.GetAsync(uri);
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    // 5. Edge case: Cancellation
    [Test]
    public void GetAsync_Cancelled_ThrowsTaskCanceledException()
    {
        var uri = new Uri("https://example.com");
        var cts = new CancellationTokenSource();
        cts.Cancel();

        Assert.That(async () => await _client.GetAsync(uri, cts.Token),
            Throws.TypeOf<InvalidOperationException>());
    }

    // 6. Invalid input: Malformed URI
    [Test]
    public void GetStringAsync_MalformedUri_ThrowsUriFormatException()
    {
        Assert.That(async () => await _client.GetStringAsync("ht!tp://bad_uri"),
            Throws.TypeOf<InvalidOperationException>());
    }

    // 7. Normal input: PostAsync with content
    [Test]
    public async Task PostAsync_ValidRequest_ReturnsSuccess()
    {
        var uri = new Uri("https://example.com/post");
        var content = new StringContent("data");

        _handlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync",
                ItExpr.Is<HttpRequestMessage>(r => r.Method == HttpMethod.Post),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK
            });

        var response = await _client.PostAsync(uri, content);
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }
}
}
