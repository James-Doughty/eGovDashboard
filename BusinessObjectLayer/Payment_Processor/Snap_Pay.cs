using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjectLayer.Payment_Processor
{
    public class Snap_Pay
    {
        private readonly IHttpClient httpClient;

        public Snap_Pay(IHttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<Model.Credit_Card_Processor.SnapPay.Capture.Response?> Revenue(decimal? Amount, string IOTP_Transaction_Id, int Customer_Id, string Retref, Model.SnapPay snapPay)
        {
            Model.Credit_Card_Processor.SnapPay.Capture.Request request = new Model.Credit_Card_Processor.SnapPay.Capture.Request()
            {
                Account_Id = snapPay.Account_Id,
                Reference_Transaction_Id = Retref,
                Transaction_Amount = Amount,
                Customer_Id = Customer_Id.ToString(),
                Company_Code = snapPay.Company_Code,
                Currency = snapPay.CurrencyCode,
                Order_Id = IOTP_Transaction_Id,
                Invoice_Id = IOTP_Transaction_Id,
                User_Id = snapPay.User_Id,
                Purchase_Order = IOTP_Transaction_Id,
            };

            var response = await Post(Newtonsoft.Json.JsonConvert.SerializeObject(request), request.Method, snapPay);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                if (content != null)
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<Model.Credit_Card_Processor.SnapPay.Capture.Response>(content);
                }
            }

            return new Model.Credit_Card_Processor.SnapPay.Capture.Response()
            {
                Status = "N",
                Message = "Error with Processor"
            };
        }

        public async Task<Model.Credit_Card_Processor.SnapPay.Refund.Response?> Refund(decimal? Amount, string Retref, int Customer_Id, Model.SnapPay snapPay)
        {
            Model.Credit_Card_Processor.SnapPay.Refund.Request request = new Model.Credit_Card_Processor.SnapPay.Refund.Request()
            {
                Account_Id = snapPay?.Account_Id,
                Company_Code = snapPay?.Company_Code,
                Customer_Id = Customer_Id.ToString(),
                User_Id = snapPay?.User_Id,
                Reference_Transaction_Id = Retref,
                Transaction_Amount = Amount
            };

            if (snapPay != null)
            {
                var response = await Post(Newtonsoft.Json.JsonConvert.SerializeObject(request), request.Method, snapPay);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    if (content != null)
                    {
                        return Newtonsoft.Json.JsonConvert.DeserializeObject<Model.Credit_Card_Processor.SnapPay.Refund.Response>(content);
                    }
                }
            }
            return new Model.Credit_Card_Processor.SnapPay.Refund.Response()
            {
                Status = "N",
                Message = "Error with Processor"
            };
        }

        public async Task<Model.Credit_Card_Processor.SnapPay.Void.Response> Void(decimal? Amount, string Retref, int Customer_Id, Model.SnapPay snapPay)
        {
            Model.Credit_Card_Processor.SnapPay.Void.Request request = new Model.Credit_Card_Processor.SnapPay.Void.Request()
            {
                Account_Id = snapPay?.Account_Id,
                Company_Code = snapPay?.Company_Code,
                Customer_Id = Customer_Id.ToString(),
                User_Id = snapPay?.User_Id,
                Reference_Transaction_Id = Retref,
            };

            if (snapPay == null)
            {
                return new Model.Credit_Card_Processor.SnapPay.Void.Response()
                {
                    Status = "N",
                    Message = "Error with Processor"
                };
            }

            var response = await Post(Newtonsoft.Json.JsonConvert.SerializeObject(request), request.Method, snapPay);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                if (content != null)
                {
                    var results = Newtonsoft.Json.JsonConvert.DeserializeObject<Model.Credit_Card_Processor.SnapPay.Void.Response>(content);
                    if (results != null)
                    { 
                        return results;
                    }
                }
            }

            return new Model.Credit_Card_Processor.SnapPay.Void.Response()
            {
                Status = "N",
                Message = "Error with Processor"
            };

        }


        private string Create_Credentials(Model.SnapPay snapPay)
        {
            return Convert.ToBase64String(Encoding.ASCII.GetBytes(snapPay.Api_User + ":" + snapPay.Api_Password));
        }

        private async Task<HttpResponseMessage> Post(string json, string method, Model.SnapPay snapPay)
        {
            var credentials = Create_Credentials(snapPay);
            var url = snapPay.Processor + method;
            this.httpClient.Client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue($"Basic", $"{credentials}");
            this.httpClient.Client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json")); ;

            return await this.httpClient.PostAsync(url, new StringContent(json));
        }

    }
}
