using Microsoft.Extensions.Options;
using Model.ACHValidation;
using System.Text;

namespace BusinessObjectLayer.ACHValidation
{
    public class Token : IToken
    {
        #region injection
        private readonly IOptions<Model.ACHValidation.US_Bank_Configuration> __configuration;
        private readonly IMerchant_Web_Client merchantCertificate;
        private readonly IHttpClient httpClient;
        private readonly Bearer_Token_Request bearer_Token_Request = new Bearer_Token_Request();
        #endregion


        #region constructor
        public Token(IMerchant_Web_Client merchantCertificate, IHttpClient httpClient, IOptions<Model.ACHValidation.US_Bank_Configuration> __configuration)
        {
            this.__configuration = __configuration;
            this.merchantCertificate = merchantCertificate;
            this.httpClient = httpClient;
        }
        #endregion


        public async Task<Bearer_Token_Response?> GenerateToken()
        {
            if (this.__configuration.Value != null)
            {
                var credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes(this.__configuration.Value.UserName + ":" + this.__configuration.Value.Password));
                if (this.__configuration.Value.Thumbprint != null)
                {
                    var certificate = this.merchantCertificate.GetCertificate(this.__configuration.Value.Thumbprint);

                    if (certificate != null)
                    {
                        var clientHandler = new HttpClientHandler();
                        clientHandler.ClientCertificates.Add(certificate);
                        httpClient.AddHandler(clientHandler);
                        HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, this.__configuration.Value.Token);
                        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials);
                        request.Content = new StringContent(bearer_Token_Request.Grant_Type);
                        request.Headers.TryAddWithoutValidation("Content-Type", "application/x-www-form-urlencoded");
                        request.Headers.TryAddWithoutValidation("Accept", "application/json");
                        request.Headers.TryAddWithoutValidation("Correlation-Id", Guid.NewGuid().ToString());
                        HttpResponseMessage httpResponseMessage = await httpClient.SendAsync(request);
                        if (httpResponseMessage.IsSuccessStatusCode)
                        {
                            var stringContent = await httpResponseMessage.Content.ReadAsStringAsync();
                            if (stringContent != "")
                            {
                                return Newtonsoft.Json.JsonConvert.DeserializeObject<Bearer_Token_Response>(stringContent);
                            }
                        }
                    }
                }
            }
            return null;
        }
    }
}