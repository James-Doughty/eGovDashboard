using DataAccessLayer;
using Microsoft.Extensions.Options;
using Model;
using System.Xml.Linq;

namespace BusinessObjectLayer
{
    public class Dispute : IDispute
    {
        private readonly BusinessObjectLayer.Security.IUserToken userToken;
        private readonly IOptions<Model.Egov_Configuration> egovConfiguration;
        private readonly DataAccessLayer.IIotp_Trans_Id_Generation iotp_Trans_Id_Generation;
        private readonly IHttpClient httpClient;
        private readonly DataAccessLayer.IUser user;
        private readonly DataAccessLayer.IIotp_Transaction_Comments iotp_Transaction_Comments;
        private readonly DataAccessLayer.IImport import;
        private readonly DataAccessLayer.IContact contact;
        // Constructor to inject dependencies
        public Dispute(IOptions<Model.Egov_Configuration> egovConfiguration,
            DataAccessLayer.IIotp_Trans_Id_Generation iotp_Trans_Id_Generation,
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
        /// Send a dispute
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Model.DisputeResponse?> Process(Model.DisputeRequests request)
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
        /// Cancel the dispute
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Model.DisputeResponse?> Cancel(Model.DisputeCancelRequest request)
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
        /// Process XML type dispute requests
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<Model.DisputeResponse?> CancelXml(Model.DisputeCancelRequest request)
        {
            // Load the XML document based on the request type
            XDocument? egov = GetEgovCancelXDocument();
            Model.DisputeResponse DisputeResponse = new();
            var successful = false;

            // Get the user information for constructing the dispute XML
            var user_token = await userToken.GetUser();
            if (user_token != null)
            {
                var user = await this.user.By_Id(user_token.Id);
                if (user == null) return null;
                var contact = await this.contact.By_User_Id(user.Id);
                if (request.Iotptrans_Id != null && request.MID != null && request.TID != null && egov != null)
                {
                    var disputeXML = await CreateDisputeCancelXDocument(egov: egov, IOTPTransId: request.Iotptrans_Id,
                        MID: request.MID, TID: request.TID, UserID: $"{contact.First} {contact.Last}",
                        userId: user.Id);

                    try
                    {
                        var disputeResponse = await SendRequestXDocument(disputeXML: disputeXML);
                        var parsedDisputeResponse = ParseDisputeCancelResponse(response: disputeResponse);
                        if (parsedDisputeResponse != null)
                        {
                            DisputeResponse = parsedDisputeResponse;
                            await this.import.By_Iotptrans_Id(iotptrans_Id: request.Iotptrans_Id);
                            successful = true;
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
                    catch
                    {
                    }
                }
            }

            if (!successful)
            {
                DisputeResponse.StatusType = "Dispute";
                DisputeResponse.ProcessState = "Failed";
                DisputeResponse.StatusDesc = "Unknown";
                DisputeResponse.CompletionCode = "Unknown";
            }

            return DisputeResponse;
        }

        /// <summary>
        /// Process XML type dispute requests
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<Model.DisputeResponse> ProcessXml(Model.DisputeRequests request)
        {
            // Load the XML document based on the request type
            XDocument? egov = GetEgovXDocument(request: request);
            Model.DisputeResponse disputeResponse = new();

            // Get the user information for constructing the dispute XML
            var user_token = await userToken.GetUser();
            if (user_token != null)
            {
                var user = await this.user.By_Id(user_token.Id);
                if (user != null)
                {
                    var contact = await this.contact.By_User_Id(user.Id);
                    if (request.Dispute != null) {
                        // Process each dispute request and send the XML to the server
                        if (request.Dispute.MID != null && request.Dispute.TID != null && request.Iotptrans_Id != null)
                        {
                            var iotptrans_Id = await CreateDisputeIotpTransId(request.Iotptrans_Id);
                            if (iotptrans_Id != null && egov != null)
                            {
                                var disputeXML = CreateDisputeXDocument(egov: egov, IOTPTransId: iotptrans_Id, ProcessReference: request.Iotptrans_Id,
                                    MID: request.Dispute.MID, TID: request.Dispute.TID, OriginalAmount: request.Dispute.OriginalAmount,
                                    DisputeAmount: request.Dispute.DisputeAmount,
                                    //UserID: $"{contact.First} {contact.Last} {contact.User_Id}",
                                    UserID: $"{contact.User_Id}",
                                    userId: user.Id);
                                var _disputeResponse = await SendRequestXDocument(disputeXML: disputeXML);
                                var parsedDisputeResponse = ParseDisputeResponse(response: _disputeResponse);
                                disputeResponse = parsedDisputeResponse;
                                await this.import.By_Iotptrans_Id(iotptrans_Id: iotptrans_Id);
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
            return disputeResponse;
        }

        /// <summary>
        /// Load the appropriate XML document based on the request configuration
        /// </summary>
        /// <returns></returns>
        private XDocument? GetEgovCancelXDocument()
        {
            if (egovConfiguration.Value.XML?.DisputeCancel != null)
            {
                return XDocument.Load(egovConfiguration.Value.XML.DisputeCancel);
            }
            return null;
        }

        /// <summary>
        /// Load the appropriate XML document based on the request configuration
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private XDocument? GetEgovXDocument(Model.DisputeRequests request)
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
                if (egovConfiguration.Value.XML?.DisputeNoBank != null)
                {
                    egov = XDocument.Load(egovConfiguration.Value.XML.DisputeNoBank);
                }
            }
            else
            {
                if (egovConfiguration.Value.XML?.Dispute != null)
                {
                    egov = XDocument.Load(egovConfiguration.Value.XML.Dispute);
                }
            }
            return egov;
        }

        /// <summary>
        /// Create the dispute XML document
        /// </summary>
        /// <param name="egov"></param>
        /// <param name="IOTPTransId"></param>
        /// <param name="ProcessReference"></param>
        /// <param name="MID"></param>
        /// <param name="TID"></param>
        /// <param name="OriginalAmount"></param>
        /// <param name="DisputeAmount"></param>
        /// <param name="UserID"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        private static XDocument CreateDisputeXDocument(XDocument egov, string IOTPTransId, string ProcessReference, string MID, string TID,
            decimal? OriginalAmount, decimal? DisputeAmount, string UserID, int? userId)
        {
            // Retrieve the Dispute element from the XML
            var dispute_return_Element = egov.Descendants("DisputeReqBlk").FirstOrDefault();
            dispute_return_Element ??= egov.Descendants("Dispute").FirstOrDefault();
            if (dispute_return_Element != null)
            {
                // Get the current date and time
                DateTimeOffset currentDateTimeOffset = DateTimeOffset.Now;
                string formattedDateTime = currentDateTimeOffset.ToString("yyyy-MM-ddTHH:mm:sszzz");
                string offsetString = currentDateTimeOffset.Offset.ToString("hh':'mm");

                // Set attributes for the Dispute element
                dispute_return_Element.SetAttributeValue("ProcessReference", ProcessReference);
                dispute_return_Element.SetAttributeValue("MID", MID);
                dispute_return_Element.SetAttributeValue("TID", TID);
                dispute_return_Element.SetAttributeValue("OriginalAmount", OriginalAmount.ToString());
                dispute_return_Element.SetAttributeValue("DisputeAmount", DisputeAmount.ToString());
                dispute_return_Element.SetAttributeValue("UserID", UserID);
                if (userId != null)
                {
                    dispute_return_Element.SetAttributeValue("UserId", userId.ToString());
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
        /// Create the dispute cancel XML document
        /// </summary>
        /// <param name="egov"></param>
        /// <param name="IOTPTransId"></param>
        /// <param name="MID"></param>
        /// <param name="TID"></param>
        /// <param name="UserID"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        private async Task<XDocument> CreateDisputeCancelXDocument(XDocument egov, string IOTPTransId, string MID, string TID,
            string UserID, int? userId)
        {
            // Retrieve the Dispute element from the XML
            var disputeElement = egov.Descendants("DisputeCancelReqBlk").FirstOrDefault();
            if (disputeElement != null)
            {
                // Get the current date and time
                DateTimeOffset currentDateTimeOffset = DateTimeOffset.Now;
                string formattedDateTime = currentDateTimeOffset.ToString("yyyy-MM-ddTHH:mm:sszzz");
                string offsetString = currentDateTimeOffset.Offset.ToString("hh':'mm");

                // Set attributes for the Dispute element
                disputeElement.SetAttributeValue("ProcessReference", IOTPTransId);
                disputeElement.SetAttributeValue("MID", MID);
                disputeElement.SetAttributeValue("TID", TID);
                disputeElement.SetAttributeValue("UserID", UserID);
                if (userId != null)
                {
                    disputeElement.SetAttributeValue("UserId", userId.ToString());
                }

                // Set attributes for the TransId and MsgId elements
                egov.Descendants("IotpMessage")
                    .Elements("TransRefBlk")
                    .Elements("TransId")
                    .FirstOrDefault()
                    ?.SetAttributeValue("IOTPTransId", await CreateDisputeCancelIotpTransId(IOTPTransId));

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
        private async Task<string?> CreateDisputeIotpTransId(string? IOTPTransId)
        {
            var iotp_Trans_Id_Generation = await this.iotp_Trans_Id_Generation.Dispute(iotptrans_Id: IOTPTransId);
            return iotp_Trans_Id_Generation.Iotptrans_Id;
        }

        /// <summary>
        /// Generate the iotp trans id
        /// </summary>
        /// <param name="IOTPTransId"></param>
        /// <returns></returns>
        private async Task<string?> CreateDisputeCancelIotpTransId(string? IOTPTransId)
        {
            var iotp_Trans_Id_Generation = await this.iotp_Trans_Id_Generation.Dispute_Cancel(iotptrans_Id: IOTPTransId);
            return iotp_Trans_Id_Generation.Iotptrans_Id;
        }

        /// <summary>
        /// Send the dispute request XML to the server and parse the response
        /// </summary>
        /// <param name="disputeXML"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private async Task<XDocument> SendRequestXDocument(XDocument disputeXML)
        {
            // Convert the disputeXML XDocument to a StringContent object with UTF-8 encoding and the content type "application/xml"
            using var content = new StringContent(disputeXML.ToString(), System.Text.Encoding.UTF8, "application/xml");
            try
            {
                // Send the HTTP POST request to the server with the disputeXML data as content
                HttpResponseMessage response = await httpClient.PostAsync(egovConfiguration.Value.Processor, content);

                if (response != null)
                {
                    // Check if the response is successful (HTTP status code 2xx)
                    if (response.IsSuccessStatusCode)
                    {
                        // Read the XML response content as a string
                        string xmlResponse = await response.Content.ReadAsStringAsync();

                        // Parse the XML response string into an XDocument
                        XDocument xmlDoc = XDocument.Parse(xmlResponse);

                        // Parse the XML response and create a DisputeResponse object with relevant information
                        return xmlDoc;
                    }
                    else
                    {
                        // Handle unexpected status codes from the server
                        throw new Exception("Unexpected response: " + response.StatusCode.ToString());
                    }
                }
                else {
                    // Handle exceptions that occurred during the HTTP request
                    throw new Exception("POST request failed.");
                }
            }
            catch (HttpRequestException e)
            {
                // Handle exceptions that occurred during the HTTP request
                throw new Exception("POST request failed.", e);
            }
        }

        /// <summary>
        /// Parse the XML response from the server and create a DisputeResponse object
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        private static Model.DisputeResponse ParseDisputeResponse(XDocument response)
        {
            Model.DisputeResponse disputeResponse = new();

            // Get the "Status" element under "DisputeRespBlk" in the XML response
            var disputeStatus = response.Descendants("DisputeRespBlk").Elements("Status").FirstOrDefault();
            var returnStatus = response.Descendants("ReturnRespBlk").Elements("Status").FirstOrDefault();

            var status = disputeStatus ?? returnStatus;

            if (status == null)
            {
                // If the "Status" element is not found, set default values for the disputeResponse object
                disputeResponse.StatusType = "Dispute";
                disputeResponse.ProcessState = "Failed";
                disputeResponse.StatusDesc = "Unknown";
                disputeResponse.CompletionCode = "Unknown";
            }
            else
            {
                // If the "Status" element is found, extract the attributes and set them to the disputeResponse object
                disputeResponse.StatusType = status.Attribute("StatusType")?.Value;
                disputeResponse.ProcessState = status.Attribute("ProcessState")?.Value;
                disputeResponse.CompletionCode = status.Attribute("CompletionCode")?.Value;
                disputeResponse.StatusDesc = status.Attribute("StatusDesc")?.Value;
            }

            // Return the created DisputeResponse object with the parsed information
            return disputeResponse;
        }

        /// <summary>
        /// Parse the XML response from the server and create a DisputeResponse object
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        private static Model.DisputeResponse ParseDisputeCancelResponse(XDocument response)
        {
            Model.DisputeResponse disputeResponse = new();

            // Get the "Status" element under "DisputeRespBlk" in the XML response
            var status = response.Descendants("DisputeCancelRespBlk").Elements("Status").FirstOrDefault();

            if (status == null)
            {
                // If the "Status" element is not found, set default values for the disputeResponse object
                disputeResponse.StatusType = "Dispute";
                disputeResponse.ProcessState = "Failed";
                disputeResponse.StatusDesc = "Unknown";
                disputeResponse.CompletionCode = "Unknown";
            }
            else
            {
                // If the "Status" element is found, extract the attributes and set them to the disputeResponse object
                disputeResponse.StatusType = status.Attribute("StatusType")?.Value;
                disputeResponse.ProcessState = status.Attribute("ProcessState")?.Value;
                disputeResponse.CompletionCode = status.Attribute("CompletionCode")?.Value;
                disputeResponse.StatusDesc = status.Attribute("StatusDesc")?.Value;
            }

            // Return the created DisputeResponse object with the parsed information
            return disputeResponse;
        }

    }
}

