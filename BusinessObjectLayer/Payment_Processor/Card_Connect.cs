using Microsoft.Extensions.Logging;
using Model.Credit_Card_Processor.CardPointe;
using Serilog;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using Twilio.TwiML.Voice;

namespace BusinessObjectLayer.Payment_Processor
{
    public class Card_Connect : ICard_Connect
    {
        private readonly IHttpClient httpClient;
        private readonly ILogger<Card_Connect> logger; // Add logger

        public Card_Connect(IHttpClient httpClient, ILogger<Card_Connect> logger)
        {
            this.httpClient = httpClient;
            this.logger = logger;
        }

        public async Task<Model.Iotp_Processor.Payment_Response> Revenue(
            Model.Iotp_Processor.Schema.Iotp iotp,
            Model.Iotp_Processor.Revenue_Split revenue_Split)
        {
            if (iotp.Payment?.Card == null)
            {
                return new Model.Iotp_Processor.Payment_Response()
                {
                    ResponseStatus = "E"
                };
            }

            Model.Credit_Card_Processor.CardPointe.Authorize.Request authorize = new Model.Credit_Card_Processor.CardPointe.Authorize.Request();
            authorize.Account = iotp.Payment?.Card?.Token?.Substring(0, 19);
            authorize.Merchant_Id = revenue_Split?.processor?.Card_Connect?.MerchantIdentifier?.Substring(0, 16);

            authorize.Company = iotp.BillTo?.Postal?.Company?.Substring(0, 128);
            authorize.Name = (iotp.BillTo?.Postal.Name.First + " " + iotp.BillTo?.Postal.Name.Last + " " + iotp.BillTo?.Postal.Name.Prefix).Substring(0, 30);
            authorize.Address = iotp.BillTo?.Postal?.Street?.Line1?.Substring(0, 30);
            authorize.Address_2 = iotp.BillTo?.Postal?.Street?.Line2?.Substring(0, 30);
            authorize.City = iotp.BillTo?.Postal?.City?.Substring(0, 30);
            authorize.Postal = iotp.BillTo?.Postal?.PostalCode?.Substring(0, 9);
            authorize.Email = iotp.BillTo?.Email?.Substring(0, 128);
            authorize.Phone = iotp.BillTo?.Phone?.Substring(0, 15);
            if (iotp.Payment?.Card?.ExpDate != null)
            {
                authorize.Expiry = iotp.Payment.Card.ExpDate.ToString("MMyy");
            }
            authorize.Amount = revenue_Split?.Amount;
            authorize.Order_Id = iotp.IOTPTransId?.Substring(0, 19);

            if (iotp.BillTo?.Postal?.CountryCode == "US")
            {
                authorize.Region = iotp.BillTo?.Postal?.StateProv?.Substring(0, 20);
            }

            if (iotp.Payment?.Card?.Profile?.Id == "Y")
            {
                authorize.Profile = "Y";
            }
            else if (iotp.Payment?.Card?.Profile?.Id != "N")
            {
                authorize.Profile = iotp.Payment?.Card?.Profile?.Id;
                authorize.Ecommerce_Indicator = "R";
                if (iotp.Payment?.Card?.Profile?.Account_Id != null)
                {
                    authorize.Profile = authorize.Profile + "/" + iotp.Payment?.Card?.Profile?.Account_Id;
                }
            }

            if (revenue_Split?.processor?.Action == "SETL")
            {
                authorize.Capture = "Y";
            }
            else if (revenue_Split?.processor?.Action == "PASS")
            {
                authorize.Capture = "N";
            }
            else
            {
                authorize.Capture = "Y";
            }
            authorize.Tokenize = "Y";

            authorize.User_Fields = new Dictionary<string, string>
            {
                { "iotptransid", iotp.IOTPTransId ?? "" },
                { "custommerchant", iotp.Payment?.Card?.Merchant?.Substring(0, 12) ?? "" },
                { "customphone", iotp.Payment?.Card?.Phone?.Substring(0, 10) ?? "" },
                { "customproduct", iotp.Payment?.Card?.Product?.Substring(0, 12) ?? "" }
            };

            var response = await this.Post(Newtonsoft.Json.JsonConvert.SerializeObject(authorize), authorize.Method, authorize.httpMethod, revenue_Split.processor.Card_Connect);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                if (content != null)
                {
                    var authorize_Response = Newtonsoft.Json.JsonConvert.DeserializeObject<Model.Credit_Card_Processor.CardPointe.Authorize.Response>(content);
                    if (authorize_Response != null)
                    {
                        if (authorize_Response.Profile_Id != null)
                        {
                            iotp.Payment.Card.Profile.Id = authorize_Response.Profile_Id;
                            iotp.Payment.Card.Profile.Account_Id = int.Parse(authorize_Response.Account_Id);
                        }
                        if (iotp?.Payment?.Card?.ExpDate == null)
                        {
                            string? Month;
                            string? Year;
                            if (authorize_Response.Expiry != null)
                            {
                                Month = authorize_Response.Expiry.Substring(0, 2);
                                Year = authorize_Response.Expiry.Substring(2);
                                if (iotp.Payment.Card.ExpDate == null)
                                {
                                    iotp.Payment.Card.ExpDate = new Model.Iotp_Processor.Schema.ExpDate();
                                }
                                iotp.Payment.Card.ExpDate.Month = int.Parse(Month);
                                iotp.Payment.Card.ExpDate.Year = int.Parse(Year);
                            }
                        }
                        
                        iotp.Payment.Card.Number = iotp.Payment.Card.Token.Substring(1, 2) + new string('X', iotp.Payment.Card.Token.Length - 6) + iotp.Payment.Card.Token.Substring(iotp.Payment.Card.Token.Length - 4);

                        var payment_response = new Model.Iotp_Processor.Payment_Response()
                        {
                            Account = authorize_Response.Account,
                            Amount = authorize_Response.Amount != null ? decimal.Parse(authorize_Response.Amount) : null,
                            Account_Id = authorize_Response.Account_Id,
                            Authorization_Code = authorize_Response.Authorization_Code != null ? authorize_Response.Authorization_Code.ToString() : null,
                            Batch_Id = authorize_Response.Batch_Id,
                            CVV_Response = authorize_Response.CVV_Response,
                            Expiry = authorize_Response.Expiry,
                            Merchant_Id = authorize_Response.Merchant_Id,
                            Profile_Id = authorize_Response.Profile_Id,
                            Retrieval_Reference = authorize_Response.Retrieval_Reference,
                            ResponseStatus = authorize_Response.ResponseStatus,
                            Response_Code = authorize_Response.Response_Code,
                            Response_Text = authorize_Response.Response_Text,
                            Response_Processor = authorize_Response.Response_Processor,
                            Token = authorize_Response.Token,
                            Card_On_File = authorize_Response.Card_On_File,
                            AVS_Response = authorize_Response.AVS_Response,
                            BIN_Info = authorize_Response.BIN_Info,
                            BIN_Type = authorize_Response.BIN_Type,
                            Entry_Mode = authorize_Response.Entry_Mode,
                            Decline_Category = authorize_Response.Decline_Category,
                            Decline_Category_Text = authorize_Response.Decline_Category_Text,
                            Merchant_Advice_Code = authorize_Response.Merchant_Advice_Code,
                            Merchant_Advice_Text = authorize_Response.Merchant_Advice_Text,
                            Signature = authorize_Response.Signature,
                            EMV = authorize_Response.EMV,
                            EMV_Tag_Data = authorize_Response.EMV_Tag_Data,
                            User_Fields = authorize_Response.User_Fields
                        };

                        if (payment_response.Response_Status == ResponseStatus.Retry)
                        {
                            var orderIds = await this.Inquire_By_Order_Id(authorize.Order_Id ?? "", revenue_Split.processor.Card_Connect);

                            if (orderIds != null)
                            {
                                foreach(var orderIdsItem in orderIds)
                                {
                                    if (orderIdsItem.User_Fields != null && orderIdsItem.User_Fields.ContainsKey("iotptransid") &&
                                         iotp?.IOTPTransId != null && orderIdsItem.User_Fields["iotptransid"] == iotp.IOTPTransId)
                                    {
                                        payment_response = new Model.Iotp_Processor.Payment_Response()
                                        {
                                            Account = orderIdsItem.Account,
                                            Amount = orderIdsItem.Amount,
                                            Account_Id = orderIdsItem.Account_Id,
                                            Authorization_Code = null,
                                            Batch_Id = orderIdsItem.Batch_Id,
                                            CVV_Response = null,
                                            Expiry = orderIdsItem.Expiry,
                                            Merchant_Id = orderIdsItem.Merchant_Id,
                                            Profile_Id = orderIdsItem.Profile_Id,
                                            Retrieval_Reference = orderIdsItem.Retrieval_Reference,
                                            ResponseStatus = orderIdsItem.ResponseStatus,
                                            Response_Code = orderIdsItem.Response_Code,
                                            Response_Text = orderIdsItem.Response_Text,
                                            Response_Processor = orderIdsItem.Response_Processor,
                                            Token = orderIdsItem.Token,
                                            Card_On_File = null,
                                            AVS_Response = null,
                                            BIN_Info = null,
                                            BIN_Type = orderIdsItem.BIN_Type,
                                            Entry_Mode = orderIdsItem.Entry_Mode,
                                            Decline_Category = orderIdsItem.Decline_Category,
                                            Decline_Category_Text = orderIdsItem.Decline_Category_Text,
                                            Merchant_Advice_Code = orderIdsItem.Merchant_Advice_Code,
                                            Merchant_Advice_Text = orderIdsItem.Merchant_Advice_Text,
                                            Signature = orderIdsItem.Signature,
                                            EMV = null,
                                            EMV_Tag_Data = orderIdsItem.EMV_Tag_Data,
                                            User_Fields = orderIdsItem.User_Fields
                                        };
                                        break;
                                    }
                                }

                            }
                        }
                        return payment_response;
                    }
                }
            }
            return new Model.Iotp_Processor.Payment_Response()
            {
                ResponseStatus = "B"
            };
        }

        public async Task<Model.Credit_Card_Processor.CardPointe.Inquire.Response?> Inquire(string Retrieval_Reference, Model.CardConnect cardConnect)
        {
            logger.LogInformation("Card Connect Inquire Retrieval_Reference:{Retrieval_Reference}", Retrieval_Reference);
            Model.Credit_Card_Processor.CardPointe.Inquire.Request request = new Model.Credit_Card_Processor.CardPointe.Inquire.Request()
            {
                Retrieval_Reference = Retrieval_Reference,
                Merchant_Id = cardConnect.MerchantIdentifier
            };

            var response = await Post(Newtonsoft.Json.JsonConvert.SerializeObject(request), request.Method, request.httpMethod, cardConnect);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                if (content != null)
                {
                    logger.LogInformation("Card Connect Inquire Content Success");
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<Model.Credit_Card_Processor.CardPointe.Inquire.Response>(content);
                }
                logger.LogInformation("Card Connect Inquire Content Null");
            }
            logger.LogInformation("Card Connect Inquire Failed:{StatusCode}", response.StatusCode);
            return new Model.Credit_Card_Processor.CardPointe.Inquire.Response()
            {
                Merchant_Id = cardConnect.MerchantIdentifier,
                Retrieval_Reference = Retrieval_Reference,
                ResponseStatus = "E",
                Response_Code = "Error with Processor",
            };
        }

        public async Task<IList<Model.Credit_Card_Processor.CardPointe.Inquire.Response>?> Inquire_By_Order_Id(string orderId, Model.CardConnect cardConnect)
        {
            var inquireByOrderidResponseList = new List<Model.Credit_Card_Processor.CardPointe.Inquire.Response>();

            logger.LogInformation("Card Connect Inquire By Order Id:{orderId}", orderId);
            Model.Credit_Card_Processor.CardPointe.Inquire_By_Orderid.Request request = new Model.Credit_Card_Processor.CardPointe.Inquire_By_Orderid.Request()
            {
                Order_Id = orderId,
                Merchant_Id = cardConnect.MerchantIdentifier
            };

            var response = await Post(Newtonsoft.Json.JsonConvert.SerializeObject(request), request.api, request.httpMethod, cardConnect);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                if (content != null)
                {
                    logger.LogInformation("Card Connect Inquire Content Success");

                    var inquireByOrderidResponse = JsonHelper.JsonParser<Model.Credit_Card_Processor.CardPointe.Inquire.Response>(content);
                    
                    if (inquireByOrderidResponse is List<Model.Credit_Card_Processor.CardPointe.Inquire.Response>)
                    {
                        inquireByOrderidResponseList = (List<Model.Credit_Card_Processor.CardPointe.Inquire.Response>)inquireByOrderidResponse;
                    }
                    else if (inquireByOrderidResponse is Model.Credit_Card_Processor.CardPointe.Inquire.Response)
                    {
                        inquireByOrderidResponseList.Add((Model.Credit_Card_Processor.CardPointe.Inquire.Response)inquireByOrderidResponse);
                    }
                    return inquireByOrderidResponseList;
                }
                logger.LogInformation("Card Connect Inquire Content Null");
            }
            logger.LogInformation("Card Connect Inquire Failed:{StatusCode}", response.StatusCode);

            inquireByOrderidResponseList.Add(new Model.Credit_Card_Processor.CardPointe.Inquire.Response()
            {
                Merchant_Id = cardConnect.MerchantIdentifier,
                Retrieval_Reference = orderId,
                ResponseStatus = "E",
                Response_Code = "Error with Processor",
            });

            return inquireByOrderidResponseList;
        }

        public async Task<Model.Credit_Card_Processor.CardPointe.Refund.Response?> Refund(decimal? Amount, string Retrieval_Reference, Model.CardConnect cardConnect)
        {
            if (Amount == null)
            {
                return new Model.Credit_Card_Processor.CardPointe.Refund.Response
                {
                    Amount = Amount,
                    Merchant_Id = cardConnect.MerchantIdentifier,
                    Retrieval_Reference = Retrieval_Reference,
                    ResponseStatus = "E",
                    Response_Code = "Error with Processor",
                };
            }

            logger.LogInformation("Card Connect Refund Amount:{Amount},Retrieval_Reference:{Retrieval_Reference}", Amount, Retrieval_Reference);
            Model.Credit_Card_Processor.CardPointe.Refund.Request request = new Model.Credit_Card_Processor.CardPointe.Refund.Request()
            {
                Merchant_Id = cardConnect.MerchantIdentifier,
                Retrieval_Reference = Retrieval_Reference,
                Amount = Amount,
            };

            var inquire = await Inquire(Retrieval_Reference, cardConnect);
            if (inquire != null)
            {
                logger.LogInformation("Card Connect Inquire Valid");
                if (inquire.Settle_Status == SettleStatus.Authorized)
                {
                    var response = await Post(Newtonsoft.Json.JsonConvert.SerializeObject(request), request.Method, request.httpMethod, cardConnect);

                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        if (content != null)
                        {
                            logger.LogInformation("Card Connect Refund Content Success");
                            return Newtonsoft.Json.JsonConvert.DeserializeObject<Model.Credit_Card_Processor.CardPointe.Refund.Response>(content);
                        }
                        else
                        {
                            logger.LogInformation("Card Connect Refund Content is null");
                        }
                    }
                    else
                    {
                        logger.LogInformation("Card Connect Refund Failed:{StatusCode}", response.StatusCode);
                    }
                }
                else
                {
                    logger.LogInformation("Card Connect Inquire Settlement Status:{Settle_Status}", inquire.Settle_Status);
                }
            }
            else
            {
                logger.LogInformation("Card Connect Inquire Null");
            }
            return new Model.Credit_Card_Processor.CardPointe.Refund.Response
            {
                Amount = Amount,
                Merchant_Id = cardConnect.MerchantIdentifier,
                Retrieval_Reference = Retrieval_Reference,
                ResponseStatus = "E",
                Response_Code = "Error with Processor",
            };
        }

        public async Task<Model.Credit_Card_Processor.CardPointe.Void.Response?> Void(decimal? Amount, string Retrieval_Reference, Model.CardConnect cardConnect)
        {
            logger.LogInformation("Card Connect Void Amount:{Amount},Retrieval_Reference:{Retrieval_Reference}", Amount, Retrieval_Reference);
            var inquire = await Inquire(Retrieval_Reference, cardConnect);

            if (inquire != null)
            {
                logger.LogInformation("Card Connect Void {IsVoidable}", inquire.IsVoidable);
                if (inquire.IsVoidable)
                {
                    Model.Credit_Card_Processor.CardPointe.Void.Request request = new Model.Credit_Card_Processor.CardPointe.Void.Request()
                    {
                        Amount = Amount,
                        Merchant_Id = cardConnect.MerchantIdentifier,
                        Retrieval_Reference = Retrieval_Reference
                    };
                    logger.LogInformation("Card Connect Void Request");
                    var response = await Post(Newtonsoft.Json.JsonConvert.SerializeObject(request), request.Method, request.httpMethod, cardConnect);

                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        if (content != null)
                        {
                            logger.LogInformation("Card Connect Void Content Success");
                            return Newtonsoft.Json.JsonConvert.DeserializeObject<Model.Credit_Card_Processor.CardPointe.Void.Response>(content);
                        }
                        else
                        {
                            logger.LogInformation("Card Connect Void Content is null");
                        }
                    }
                    else
                    {
                        logger.LogInformation("Card Connect Void Failed:{StatusCode}", response.StatusCode);
                    }
                }
                else if (inquire.Settle_Status == Model.Credit_Card_Processor.CardPointe.SettleStatus.Voided)
                {
                    logger.LogInformation("Card Connect Transaction Voided");
                    return new Model.Credit_Card_Processor.CardPointe.Void.Response()
                    {
                        Amount = inquire.Amount,
                        Response_Code = inquire.Response_Code,
                        Response_Processor = inquire.Response_Processor,
                        ResponseStatus = inquire.ResponseStatus,
                        Response_Text = inquire.Response_Text,
                        Retrieval_Reference = inquire.Retrieval_Reference
                    };
                }
            }
            else
            {
                logger.LogInformation("Card Connect Inquire Null");
            }

            return new Model.Credit_Card_Processor.CardPointe.Void.Response()
            {
                Amount = Amount,
                Merchant_Id = cardConnect.MerchantIdentifier,
                Retrieval_Reference = Retrieval_Reference,
                ResponseStatus = "E",
                Response_Code = "Error with Processor",
            };
        }

        private string Create_Credentials(Model.CardConnect cardConnect)
        {
            return Convert.ToBase64String(Encoding.ASCII.GetBytes($"{cardConnect.AccountName}:{cardConnect.Password}"));
        }

        private async Task<HttpResponseMessage> Post(string? json, string method, HttpMethod httpMethod, Model.CardConnect cardConnect)
        {
            var credentials = Create_Credentials(cardConnect);
            var url = cardConnect.Origin + method;

            // Set headers
            this.httpClient.Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
            this.httpClient.Client.DefaultRequestHeaders.Accept.Clear();
            this.httpClient.Client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));


            // Log the request body using Serilog
            Log.ForContext("Method", method)
               .Information("Request: {RequestBody}", json);

            HttpResponseMessage response;

            try
            {
                if (httpMethod == HttpMethod.Post)
                {
                    if (json != null)
                    {
                        response = await this.httpClient.PostAsync(url, new StringContent(json, Encoding.UTF8, "application/json"));
                    }
                    else
                    {
                        response = new HttpResponseMessage
                        {
                            StatusCode = System.Net.HttpStatusCode.BadRequest
                        };
                    }
                }
                else if (httpMethod == HttpMethod.Put)
                {
                    if (json != null)
                    {
                        response = await this.httpClient.PutAsync(url, new StringContent(json, Encoding.UTF8, "application/json"));
                    }
                    else
                    {
                        response = new HttpResponseMessage
                        {
                            StatusCode = System.Net.HttpStatusCode.BadRequest
                        };
                    }
                }
                else if (httpMethod == HttpMethod.Get)
                {
                    response = await this.httpClient.GetAsync(url);
                }
                else if (httpMethod == HttpMethod.Delete)
                {
                    response = await this.httpClient.DeleteAsync(url);
                }
                else
                {
                    response = new HttpResponseMessage
                    {
                        StatusCode = System.Net.HttpStatusCode.BadRequest
                    };
                }

                var responseContent = await response.Content.ReadAsStringAsync();

                // Log the response using Serilog
                Log.ForContext("Method", method)
                   .Information("Response: {ResponseBody}", responseContent);

                return response;
            }
            catch (Exception ex)
            {
                // Log exception with method context
                Log.ForContext("Method", method)
                   .Error(ex, "Error during HTTP request");

                throw;
            }
        }
    }
}
