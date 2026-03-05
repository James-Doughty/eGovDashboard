using DataAccessLayer;
using Microsoft.Extensions.Options;
using Model;
using System.Xml.Linq;

namespace BusinessObjectLayer
{
    public class Refund : IRefund
    {
        private readonly BusinessObjectLayer.Security.IUserToken userToken;
        private readonly IOptions<Model.Egov_Configuration> egovConfiguration;
        private readonly IIotp_Trans_Id_Generation iotp_Trans_Id_Generation;
        private readonly IHttpClient httpClient;
        private readonly DataAccessLayer.IUser user;
        private readonly DataAccessLayer.IIotp_Transaction_Comments iotp_Transaction_Comments;
        private readonly DataAccessLayer.IImport import;
        private readonly DataAccessLayer.IContact contact;
        // Constructor to inject dependencies
        public Refund(IOptions<Model.Egov_Configuration> egovConfiguration,
            IIotp_Trans_Id_Generation iotp_Trans_Id_Generation,
            IHttpClient httpClient,
            BusinessObjectLayer.Security.IUserToken userToken,
            DataAccessLayer.IUser user,
            DataAccessLayer.IIotp_Transaction_Comments iotp_Transaction_Comments,
            DataAccessLayer.IImport import,
            DataAccessLayer.IContact contact)
        {
            this.user = user;
            this.userToken = userToken;
            this.egovConfiguration = egovConfiguration;
            this.iotp_Trans_Id_Generation = iotp_Trans_Id_Generation;
            this.httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            this.iotp_Transaction_Comments = iotp_Transaction_Comments;
            this.import = import;
            this.contact=contact;
        }

        /// <summary>
        /// Send a refund
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Model.RefundResponses?> Process(Model.RefundRequests request)
        {
            if (egovConfiguration.Value.Type == "XML")
            {
                return await ProcessXml(request: request);
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Cancel the refund
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Model.RefundResponse?> Cancel(Model.RefundCancelRequest request)
        {
            if (egovConfiguration.Value.Type == "XML")
            {
                return await CancelXml(request: request);
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Process XML type refund requests
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<Model.RefundResponse?> CancelXml(Model.RefundCancelRequest request)
        {
            // Load the XML document based on the request type
            XDocument? egov = GetEgovCancelXDocument();
            Model.RefundResponse RefundResponse = new();

            // Get the user information for constructing the refund XML
            var user_token = await userToken.GetUser();
            if (user_token != null)
            {
                var user = await this.user.By_Id(user_token.Id);
                var contact = await this.contact.By_User_Id(user.Id);
                if (request.Iotptrans_Id != null && request.MID != null && request.TID != null && egov != null)
                {
                    var refundXML = await CreateRefundCancelXDocument(egov: egov, IOTPTransId: request.Iotptrans_Id,
                        MID: request.MID, TID: request.TID, UserID: $"{contact.First} {contact.Last}",
                        userId: user.Id);

                    var refundResponse = await SendRequestXDocument(refundXML: refundXML);
                    var parsedRefundResponse = ParseRefundCancelResponse(response: refundResponse);
                    if (parsedRefundResponse != null)
                    {
                        RefundResponse = parsedRefundResponse;
                        await this.import.By_Iotptrans_Id(iotptrans_Id: request.Iotptrans_Id);

                        if (request.Comments != null)
                        {
                            await iotp_Transaction_Comments.Save(new Model.Iotp_Transaction_Comments()
                            {
                                Comments = request.Comments,
                                Id = null,
                                Iotp_Transaction_Id = request.Iotp_Transaction_Id,
                                Time_Stamp = DateTime.Now,
                                User_Id_Stamp = user_token.Id
                            });
                        }
                    }
                }
                return RefundResponse;

            }
            return null;
        }

        /// <summary>
        /// Process XML type refund requests
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<Model.RefundResponses> ProcessXml(Model.RefundRequests request)
        {
            // Load the XML document based on the request type
            XDocument? egov = GetEgovXDocument(request: request);
            Model.RefundResponses refundResponses = new();

            // Get the user information for constructing the refund XML
            var user_token = await userToken.GetUser();
            if (user_token != null)
            {
                var user = await this.user.By_Id(user_token.Id);
                if (user != null)
                {
                    var contact = await this.contact.By_User_Id(user.Id);
                    if (request.Refund != null) {
                        // Process each refund request and send the XML to the server
                        foreach (var refund in request.Refund)
                        {
                            if (refund.MID != null && refund.TID != null && request.Iotptrans_Id != null)
                            {
                                var iotptrans_Id = await CreateRefundIotpTransId(request.Iotptrans_Id);
                                if (iotptrans_Id != null && egov != null)
                                {
                                    var refundXML = CreateRefundXDocument(egov: egov, IOTPTransId: iotptrans_Id, ProcessReference: request.Iotptrans_Id,
                                        MID: refund.MID, TID: refund.TID, OriginalAmount: refund.OriginalAmount,
                                        RefundAmount: refund.RefundAmount,
                                        UserID: $"{contact.First} {contact.Last}",
                                        userId: user.Id);
                                    var refundResponse = await SendRequestXDocument(refundXML: refundXML);
                                    var parsedRefundResponse = ParseRefundResponse(response: refundResponse);
                                    refundResponses.Response.Add(parsedRefundResponse);
                                    await this.import.By_Iotptrans_Id(iotptrans_Id: iotptrans_Id);
                                }
                            }
                        }
                    }
                    if (request.Comments != null)
                    {
                        await iotp_Transaction_Comments.Save(new Model.Iotp_Transaction_Comments()
                        {
                            Comments = request.Comments,
                            Id = null,
                            Iotp_Transaction_Id = request.Iotp_Transaction_Id,
                            Time_Stamp = DateTime.Now,
                            User_Id_Stamp = user_token.Id
                        });
                    }
                }
            }
            if (refundResponses.Response.Count == 0)
            {
                // Process each refund request and send the XML to the server
                refundResponses.Response.Add(new RefundResponse()
                {
                    StatusType = "Refund",
                    ProcessState = "Failed",
                    StatusDesc = "Unknown",
                    CompletionCode = "Unknown"
                });
            }
            return refundResponses;
        }

        /// <summary>
        /// Load the appropriate XML document based on the request configuration
        /// </summary>
        /// <returns></returns>
        private XDocument? GetEgovCancelXDocument()
        {
            if (egovConfiguration.Value.XML?.RefundCancel != null)
            {
                return XDocument.Load(egovConfiguration.Value.XML.RefundCancel);
            }
            return null;
        }

        /// <summary>
        /// Load the appropriate XML document based on the request configuration
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private XDocument? GetEgovXDocument(Model.RefundRequests request)
        {
            XDocument? egov = null;

            // Check for null values and set defaults
            request.PullOff ??= false;
            request.Return ??= false;
            request.PreventBankTransmit ??= false;

            // Load the appropriate XML based on the request type
            if ((bool)request.PullOff)
            {
                if (egovConfiguration.Value.XML?.PullOff != null)
                {
                    egov = XDocument.Load(egovConfiguration.Value.XML.PullOff);
                }
            }
            else if ((bool)request.Return)
            {
                if (egovConfiguration.Value.XML?.Return != null)
                {
                    egov = XDocument.Load(egovConfiguration.Value.XML.Return);
                }
            }
            else if ((bool)request.PreventBankTransmit)
            {
                if (egovConfiguration.Value.XML?.RefundNoBank != null)
                {
                    egov = XDocument.Load(egovConfiguration.Value.XML.RefundNoBank);
                }
            }
            else
            {
                if (egovConfiguration.Value.XML?.Refund != null)
                {
                    egov = XDocument.Load(egovConfiguration.Value.XML.Refund);
                }
            }
            return egov;
        }

        /// <summary>
        /// Create the refund XML document
        /// </summary>
        /// <param name="egov"></param>
        /// <param name="IOTPTransId"></param>
        /// <param name="ProcessReference"></param>
        /// <param name="MID"></param>
        /// <param name="TID"></param>
        /// <param name="OriginalAmount"></param>
        /// <param name="RefundAmount"></param>
        /// <param name="UserID"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        private static XDocument CreateRefundXDocument(XDocument egov, string IOTPTransId, string ProcessReference, string MID, string TID,
            decimal? OriginalAmount, decimal? RefundAmount, string UserID, int? userId)
        {
            // Retrieve the Refund element from the XML
            var refund_return_Element = egov.Descendants("Refund").FirstOrDefault();
            refund_return_Element ??= egov.Descendants("Return").FirstOrDefault();
            if (refund_return_Element != null)
            {
                // Get the current date and time
                DateTimeOffset currentDateTimeOffset = DateTimeOffset.Now;
                string formattedDateTime = currentDateTimeOffset.ToString("yyyy-MM-ddTHH:mm:sszzz");
                string offsetString = currentDateTimeOffset.Offset.ToString("hh':'mm");

                // Set attributes for the Refund element
                refund_return_Element.SetAttributeValue("ProcessReference", ProcessReference);
                refund_return_Element.SetAttributeValue("MID", MID);
                refund_return_Element.SetAttributeValue("TID", TID);
                refund_return_Element.SetAttributeValue("OriginalAmount", OriginalAmount.ToString());
                refund_return_Element.SetAttributeValue("RefundAmount", RefundAmount.ToString());
                refund_return_Element.SetAttributeValue("UserID", UserID);
                if (userId != null)
                {
                    refund_return_Element.SetAttributeValue("UserId", userId.ToString());
                }

                // Set attributes for the TransId and MsgId elements
                egov.Descendants("IotpMessage")
                    .Elements("TransRefBlk")
                    .Elements("TransId")
                    .FirstOrDefault()
                    ?.SetAttributeValue("IOTPTransId", IOTPTransId);

                egov.Descendants("IotpMessage")
                    .Elements("TransRefBlk")
                    .Elements("TransId")
                    .FirstOrDefault()
                    ?.SetAttributeValue("TransTimestamp", formattedDateTime);

                egov.Descendants("IotpMessage")
                    .Elements("TransRefBlk")
                    .Elements("MsgId")
                    .FirstOrDefault()
                    ?.SetAttributeValue("Timestamp", formattedDateTime + offsetString);
            }
            return egov;
        }

        /// <summary>
        /// Create the refund cancel XML document
        /// </summary>
        /// <param name="egov"></param>
        /// <param name="IOTPTransId"></param>
        /// <param name="MID"></param>
        /// <param name="TID"></param>
        /// <param name="UserID"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        private async Task<XDocument> CreateRefundCancelXDocument(XDocument egov, string IOTPTransId, string MID, string TID,
            string UserID, int? userId)
        {
            // Retrieve the Refund element from the XML
            var refundElement = egov.Descendants("RefundCancel").FirstOrDefault();
            if (refundElement != null)
            {
                // Get the current date and time
                DateTimeOffset currentDateTimeOffset = DateTimeOffset.Now;
                string formattedDateTime = currentDateTimeOffset.ToString("yyyy-MM-ddTHH:mm:sszzz");
                string offsetString = currentDateTimeOffset.Offset.ToString("hh':'mm");

                // Set attributes for the Refund element
                refundElement.SetAttributeValue("ProcessReference", IOTPTransId);
                refundElement.SetAttributeValue("MID", MID);
                refundElement.SetAttributeValue("TID", TID);
                refundElement.SetAttributeValue("UserID", UserID);
                if (userId != null)
                {
                    refundElement.SetAttributeValue("UserId", userId.ToString());
                }

                // Set attributes for the TransId and MsgId elements
                egov.Descendants("IotpMessage")
                    .Elements("TransRefBlk")
                    .Elements("TransId")
                    .FirstOrDefault()
                    ?.SetAttributeValue("IOTPTransId", await CreateRefundCancelIotpTransId(IOTPTransId));

                egov.Descendants("IotpMessage")
                    .Elements("TransRefBlk")
                    .Elements("TransId")
                    .FirstOrDefault()
                    ?.SetAttributeValue("TransTimestamp", formattedDateTime);

                egov.Descendants("IotpMessage")
                    .Elements("TransRefBlk")
                    .Elements("MsgId")
                    .FirstOrDefault()
                    ?.SetAttributeValue("Timestamp", formattedDateTime + offsetString);
            }
            return egov;
        }

        /// <summary>
        /// Generate the iotp trans id
        /// </summary>
        /// <param name="IOTPTransId"></param>
        /// <returns></returns>
        private async Task<string?> CreateRefundIotpTransId(string? IOTPTransId)
        {
            var iotp_Trans_Id_Generation = await this.iotp_Trans_Id_Generation.Refund(iotptrans_Id: IOTPTransId);
            return iotp_Trans_Id_Generation.Iotptrans_Id;
        }

        /// <summary>
        /// Generate the iotp trans id
        /// </summary>
        /// <param name="IOTPTransId"></param>
        /// <returns></returns>
        private async Task<string?> CreateRefundCancelIotpTransId(string? IOTPTransId)
        {
            var iotp_Trans_Id_Generation = await this.iotp_Trans_Id_Generation.Refund_Cancel(iotptrans_Id: IOTPTransId);
            return iotp_Trans_Id_Generation.Iotptrans_Id;
        }

        /// <summary>
        /// Send the refund request XML to the server and parse the response
        /// </summary>
        /// <param name="refundXML"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private async Task<XDocument> SendRequestXDocument(XDocument refundXML)
        {
            // Convert the refundXML XDocument to a StringContent object with UTF-8 encoding and the content type "application/xml"
            using var content = new StringContent(refundXML.ToString(), System.Text.Encoding.UTF8, "application/xml");
            try
            {
                // Send the HTTP POST request to the server with the refundXML data as content
                HttpResponseMessage response = await httpClient.PostAsync(egovConfiguration.Value.Processor, content);

                // Check if the response is successful (HTTP status code 2xx)
                if (response.IsSuccessStatusCode)
                {
                    // Read the XML response content as a string
                    string xmlResponse = await response.Content.ReadAsStringAsync();

                    // Parse the XML response string into an XDocument
                    XDocument xmlDoc = XDocument.Parse(xmlResponse);

                    // Parse the XML response and create a RefundResponse object with relevant information
                    return xmlDoc;
                }
                else
                {
                    // Handle unexpected status codes from the server
                    throw new Exception("Unexpected response: " + response.StatusCode.ToString());
                }
            }
            catch (HttpRequestException e)
            {
                // Handle exceptions that occurred during the HTTP request
                throw new Exception("POST request failed.", e);
            }
        }

        /// <summary>
        /// Parse the XML response from the server and create a RefundResponse object
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        private static Model.RefundResponse ParseRefundResponse(XDocument response)
        {
            Model.RefundResponse refundResponse = new();

            // Get the "Status" element under "RefundRespBlk" in the XML response
            var refundStatus = response.Descendants("RefundRespBlk").Elements("Status").FirstOrDefault();
            var returnStatus = response.Descendants("ReturnRespBlk").Elements("Status").FirstOrDefault();

            var status = refundStatus ?? returnStatus;

            if (status == null)
            {
                // If the "Status" element is not found, set default values for the refundResponse object
                refundResponse.StatusType = "Refund";
                refundResponse.ProcessState = "Failed";
                refundResponse.StatusDesc = "Unknown";
                refundResponse.CompletionCode = "Unknown";
            }
            else
            {
                // If the "Status" element is found, extract the attributes and set them to the refundResponse object
                refundResponse.StatusType = status.Attribute("StatusType")?.Value;
                refundResponse.ProcessState = status.Attribute("ProcessState")?.Value;
                refundResponse.CompletionCode = status.Attribute("CompletionCode")?.Value;
                refundResponse.StatusDesc = status.Attribute("StatusDesc")?.Value;
            }

            // Return the created RefundResponse object with the parsed information
            return refundResponse;
        }

        /// <summary>
        /// Parse the XML response from the server and create a RefundResponse object
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        private static Model.RefundResponse ParseRefundCancelResponse(XDocument response)
        {
            Model.RefundResponse refundResponse = new();

            // Get the "Status" element under "RefundRespBlk" in the XML response
            var status = response.Descendants("RefundCancelRespBlk").Elements("Status").FirstOrDefault();

            if (status == null)
            {
                // If the "Status" element is not found, set default values for the refundResponse object
                refundResponse.StatusType = "Refund";
                refundResponse.ProcessState = "Failed";
                refundResponse.StatusDesc = "Unknown";
                refundResponse.CompletionCode = "Unknown";
            }
            else
            {
                // If the "Status" element is found, extract the attributes and set them to the refundResponse object
                refundResponse.StatusType = status.Attribute("StatusType")?.Value;
                refundResponse.ProcessState = status.Attribute("ProcessState")?.Value;
                refundResponse.CompletionCode = status.Attribute("CompletionCode")?.Value;
                refundResponse.StatusDesc = status.Attribute("StatusDesc")?.Value;
            }

            // Return the created RefundResponse object with the parsed information
            return refundResponse;
        }

    }
}

