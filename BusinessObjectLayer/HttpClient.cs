using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BusinessObjectLayer
{
    public class HttpClient : IHttpClient
    {
        public System.Net.Http.HttpClient Client { get; set; }
        public HttpClient()
        {
            Client = new System.Net.Http.HttpClient();
        }

        public HttpClient(HttpClientHandler httpClientHandler)
        {
            Client = new System.Net.Http.HttpClient(httpClientHandler);
        }

        public void AddHandler(HttpClientHandler httpClientHandler)
        {
            Client = new System.Net.Http.HttpClient(httpClientHandler);
        }

        public Task<string> GetStringAsync([StringSyntax(StringSyntaxAttribute.Uri)] string? requestUri) =>
            Client.GetStringAsync(requestUri);

        public Task<string> GetStringAsync(Uri? requestUri) =>
            Client.GetStringAsync(requestUri);

        public Task<string> GetStringAsync([StringSyntax(StringSyntaxAttribute.Uri)] string? requestUri, CancellationToken cancellationToken) =>
            Client.GetStringAsync(requestUri, cancellationToken);

        public Task<string> GetStringAsync(Uri? requestUri, CancellationToken cancellationToken) =>
            Client.GetStringAsync(requestUri, cancellationToken);

        public Task<byte[]> GetByteArrayAsync([StringSyntax(StringSyntaxAttribute.Uri)] string? requestUri) =>
            Client.GetByteArrayAsync(requestUri);

        public Task<byte[]> GetByteArrayAsync(Uri? requestUri) =>
            Client.GetByteArrayAsync(requestUri);

        public Task<byte[]> GetByteArrayAsync([StringSyntax(StringSyntaxAttribute.Uri)] string? requestUri, CancellationToken cancellationToken) =>
            Client.GetByteArrayAsync(requestUri, cancellationToken);

        public Task<byte[]> GetByteArrayAsync(Uri? requestUri, CancellationToken cancellationToken) =>
            Client.GetByteArrayAsync(requestUri, cancellationToken);

        public Task<Stream> GetStreamAsync([StringSyntax(StringSyntaxAttribute.Uri)] string? requestUri) =>
            Client.GetStreamAsync(requestUri);

        public Task<Stream> GetStreamAsync([StringSyntax(StringSyntaxAttribute.Uri)] string? requestUri, CancellationToken cancellationToken) =>
            Client.GetStreamAsync(requestUri, cancellationToken);

        public Task<Stream> GetStreamAsync(Uri? requestUri) =>
            Client.GetStreamAsync(requestUri);

        public Task<Stream> GetStreamAsync(Uri? requestUri, CancellationToken cancellationToken) =>
            Client.GetStreamAsync(requestUri, cancellationToken);

        public Task<HttpResponseMessage> GetAsync([StringSyntax(StringSyntaxAttribute.Uri)] string? requestUri) =>
            Client.GetAsync(requestUri);

        public Task<HttpResponseMessage> GetAsync(Uri? requestUri) =>
            Client.GetAsync(requestUri);

        public Task<HttpResponseMessage> GetAsync([StringSyntax(StringSyntaxAttribute.Uri)] string? requestUri, HttpCompletionOption completionOption) =>
            Client.GetAsync(requestUri, completionOption);

        public Task<HttpResponseMessage> GetAsync(Uri? requestUri, HttpCompletionOption completionOption) =>
            Client.GetAsync(requestUri, completionOption);

        public Task<HttpResponseMessage> GetAsync([StringSyntax(StringSyntaxAttribute.Uri)] string? requestUri, CancellationToken cancellationToken) =>
            Client.GetAsync(requestUri, cancellationToken);

        public Task<HttpResponseMessage> GetAsync(Uri? requestUri, CancellationToken cancellationToken) =>
            Client.GetAsync(requestUri, cancellationToken);

        public Task<HttpResponseMessage> GetAsync([StringSyntax(StringSyntaxAttribute.Uri)] string? requestUri, HttpCompletionOption completionOption, CancellationToken cancellationToken) =>
            Client.GetAsync(requestUri, completionOption, cancellationToken);

        public Task<HttpResponseMessage> GetAsync(Uri? requestUri, HttpCompletionOption completionOption, CancellationToken cancellationToken) =>
            Client.GetAsync(requestUri, completionOption, cancellationToken);

        public Task<HttpResponseMessage> PostAsync([StringSyntax(StringSyntaxAttribute.Uri)] string? requestUri, HttpContent? content) =>
            Client.PostAsync(requestUri, content);

        public Task<HttpResponseMessage> PostAsync(Uri? requestUri, HttpContent? content) =>
            Client.PostAsync(requestUri, content);

        public Task<HttpResponseMessage> PostAsync([StringSyntax(StringSyntaxAttribute.Uri)] string? requestUri, HttpContent? content, CancellationToken cancellationToken) =>
            Client.PostAsync(requestUri, content, cancellationToken);

        public Task<HttpResponseMessage> PostAsync(Uri? requestUri, HttpContent? content, CancellationToken cancellationToken) =>
            Client.PostAsync(requestUri, content, cancellationToken);

        public Task<HttpResponseMessage> PutAsync([StringSyntax(StringSyntaxAttribute.Uri)] string? requestUri, HttpContent? content) =>
            Client.PutAsync(requestUri, content);

        public Task<HttpResponseMessage> PutAsync(Uri? requestUri, HttpContent? content) =>
            Client.PutAsync(requestUri, content);

        public Task<HttpResponseMessage> PutAsync([StringSyntax(StringSyntaxAttribute.Uri)] string? requestUri, HttpContent? content, CancellationToken cancellationToken) =>
            Client.PutAsync(requestUri, content, cancellationToken);

        public Task<HttpResponseMessage> PutAsync(Uri? requestUri, HttpContent? content, CancellationToken cancellationToken) =>
            Client.PutAsync(requestUri, content, cancellationToken);

        public Task<HttpResponseMessage> PatchAsync([StringSyntax(StringSyntaxAttribute.Uri)] string? requestUri, HttpContent? content) =>
            Client.PutAsync(requestUri, content);

        public Task<HttpResponseMessage> PatchAsync(Uri? requestUri, HttpContent? content) =>
            Client.PutAsync(requestUri, content);

        public Task<HttpResponseMessage> PatchAsync([StringSyntax(StringSyntaxAttribute.Uri)] string? requestUri, HttpContent? content, CancellationToken cancellationToken) =>
            Client.PatchAsync(requestUri, content, cancellationToken);

        public Task<HttpResponseMessage> PatchAsync(Uri? requestUri, HttpContent? content, CancellationToken cancellationToken) =>
            Client.PatchAsync(requestUri, content, cancellationToken);

        public Task<HttpResponseMessage> DeleteAsync([StringSyntax(StringSyntaxAttribute.Uri)] string? requestUri) =>
            Client.DeleteAsync(requestUri);

        public Task<HttpResponseMessage> DeleteAsync(Uri? requestUri) =>
            Client.DeleteAsync(requestUri);

        public Task<HttpResponseMessage> DeleteAsync([StringSyntax(StringSyntaxAttribute.Uri)] string? requestUri, CancellationToken cancellationToken) =>
            Client.DeleteAsync(requestUri, cancellationToken);

        public Task<HttpResponseMessage> DeleteAsync(Uri? requestUri, CancellationToken cancellationToken) =>
            Client.DeleteAsync(requestUri, cancellationToken);

        public HttpResponseMessage Send(HttpRequestMessage request) =>
            Client.Send(request);

        public HttpResponseMessage Send(HttpRequestMessage request, HttpCompletionOption completionOption) =>
            Client.Send(request, completionOption);

        public HttpResponseMessage Send(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Client.Send(request, cancellationToken);

        public HttpResponseMessage Send(HttpRequestMessage request, HttpCompletionOption completionOption, CancellationToken cancellationToken) =>
            Client.Send(request, completionOption, cancellationToken);

        public Task<HttpResponseMessage> SendAsync(HttpRequestMessage request) =>
            Client.SendAsync(request);

        public Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Client.SendAsync(request, cancellationToken);

        public Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, HttpCompletionOption completionOption) =>
            Client.SendAsync(request, completionOption);

        public Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, HttpCompletionOption completionOption, CancellationToken cancellationToken) =>
            Client.SendAsync(request, completionOption, cancellationToken);

        public void CancelPendingRequests() =>
            Client.CancelPendingRequests();
    }
}
