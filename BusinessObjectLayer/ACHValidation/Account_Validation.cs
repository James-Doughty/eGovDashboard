using Microsoft.Extensions.Options;
using Model.ACHValidation;
using System.Text;

namespace BusinessObjectLayer.ACHValidation
{
    public class Account_Validation : IAccount_Validation
    {
        private readonly IOptions<Model.ACHValidation.US_Bank_Configuration> __configuration;
        private readonly IToken token;
        private readonly IMerchant_Web_Client merchant_Web_Client;
        private readonly IHttpClient httpClient;
        private readonly Bearer_Token_Request bearer_Token_Request = new Bearer_Token_Request();

        public Account_Validation(IToken token,
            IMerchant_Web_Client merchant_Web_Client,
            IOptions<Model.ACHValidation.US_Bank_Configuration> __configuration,
            IHttpClient httpClient)
        {
            this.__configuration = __configuration;
            this.merchant_Web_Client = merchant_Web_Client;
            this.token = token;
            this.httpClient = httpClient;
        }

        public async Task<Model.ACHValidation.Account_Validation_Response> Validate(string Account_Number, string Routing_Number)
        {
            if (__configuration.Value != null && this.__configuration.Value.Thumbprint != null)
            {
                if (__configuration.Value.Validate)
                {
                    var token = await this.token.GenerateToken();

                    if (token?.Access_Token != null)
                    {
                        Account_Validation_Request account_Validation_Request = new Account_Validation_Request()
                        {
                            AccountNumber = Account_Number,
                            RoutingNumber = Routing_Number
                        };
                        var certificate = this.merchant_Web_Client.GetCertificate(this.__configuration.Value.Thumbprint);
                        var credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes(this.__configuration.Value.UserName + ":" + this.__configuration.Value.Password));
                        var correlationID = Guid.NewGuid().ToString();
                        if (certificate != null)
                        {
                            var clientHandler = new HttpClientHandler();
                            clientHandler.ClientCertificates.Add(certificate);
                            //HttpClient httpClient = new HttpClient(clientHandler);
                            this.httpClient.AddHandler(clientHandler);
                            HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, this.__configuration.Value.Account_Validation);

                            request.Headers.Add("Accept", "application/json");
                            //request.Headers.Add("Content-Type", "application/x-www-form-urlencoded");
                            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue($"Basic", $"{credentials}");
                            request.Headers.Add("Correlation-ID", correlationID);
                            request.Content = new StringContent(bearer_Token_Request.Grant_Type, Encoding.UTF8, "application/x-www-form-urlencoded");

                            HttpResponseMessage httpResponseMessage = await httpClient.SendAsync(request);
                            if (httpResponseMessage.IsSuccessStatusCode)
                            {
                                var stringContent = await httpResponseMessage.Content.ReadAsStringAsync();
                                if (stringContent != null)
                                {
                                    try
                                    {
                                        var results = Newtonsoft.Json.JsonConvert.DeserializeObject<Model.ACHValidation.Account_Validation_Response>(stringContent);
                                        if (results != null)
                                        {
                                            return results;
                                        }
                                    }
                                    catch
                                    {
                                    }
                                }
                            }
                        }
                    }
                }
            }
            var accountValidationResponse = new Account_Validation_Response()
            {
                DebitRecommendation = new Recommendation()
                {
                    Recommend = "ACCEPT"
                }
            };
            return accountValidationResponse;
        }

    }
}
