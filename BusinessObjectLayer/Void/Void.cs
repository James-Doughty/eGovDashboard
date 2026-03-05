using DataAccessLayer;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Model;
using System;
using System.Xml.Linq;

namespace BusinessObjectLayer
{
    public class Void(IOptions<Model.Egov_Configuration> egovConfiguration,
        IIotp_Trans_Id_Generation iotp_Trans_Id_Generation,
        IHttpClient httpClient,
        BusinessObjectLayer.Security.IUserToken userToken,
        DataAccessLayer.IUser user,
        DataAccessLayer.IIotp_Transaction_Comments iotp_Transaction_Comments,
        DataAccessLayer.IImport import,
        DataAccessLayer.IContact contact,
        ILogger<Void> logger) : IVoid
    {
        private readonly BusinessObjectLayer.Security.IUserToken userToken = userToken;
        private readonly IOptions<Model.Egov_Configuration> egovConfiguration = egovConfiguration;
        private readonly IIotp_Trans_Id_Generation iotp_Trans_Id_Generation = iotp_Trans_Id_Generation;
        private readonly IHttpClient httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        private readonly DataAccessLayer.IUser user = user;
        private readonly DataAccessLayer.IIotp_Transaction_Comments iotp_Transaction_Comments = iotp_Transaction_Comments;
        private readonly DataAccessLayer.IImport import = import;
        private readonly DataAccessLayer.IContact contact = contact;
        private readonly ILogger<Void> logger = logger; // Add logger

        /// <summary>
        /// Process a void
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Model.VoidResponse?> Process(Model.VoidRequest request)
        {
            if (egovConfiguration.Value.Type == "XML")
            {
                return await ProcessXml(request: request);
            }
            else
            {
                this.logger.LogCritical("EGov Configuration Not XML");
                return null;
            }
        }

        /// <summary>
        /// Cancel a void
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Model.VoidResponse?> Cancel(Model.VoidCancelRequest request)
        {
            if (egovConfiguration.Value.Type == "XML")
            {
                return await CancelXml(request: request);
            }
            else
            {
                this.logger.LogCritical("EGov Configuration Not XML");
                return null;
            }
        }

        // Process XML type Void requests
        private async Task<Model.VoidResponse?> CancelXml(Model.VoidCancelRequest request)
        {
            // Load the XML document based on the request type
            XDocument? egov = GetEgovCancelXDocument();
            Model.VoidResponse? VoidResponse = null;
            try
            {
                // Get the user information for constructing the Void XML
                var user_token = await userToken.GetUser();
                if (user_token != null)
                {
                    var user = await this.user.By_Id(user_token.Id);
                    var contact = await this.contact.By_User_Id(user_Id: user.Id);
                    if (request.Iotptrans_Id != null)
                    {
                        var iotptrans_Id = await CreateVoidIotpTransId(request.Iotptrans_Id);
                        if (iotptrans_Id != null && egov != null)
                        {
                            var VoidXML = CreateVoidCancelXDocument(egov: egov, IOTPTransId: iotptrans_Id, ProcessReference: request.Iotptrans_Id,
                                UserID: $"{contact.First} {contact.Last}",
                                userId: user.Id);

                            var voidResponse = await SendRequestXDocument(VoidXML: VoidXML);
                            var parsedVoidResponse = ParseVoidCancelResponse(response: voidResponse);
                            if (parsedVoidResponse != null)
                            {
                                VoidResponse = parsedVoidResponse;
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
                            return VoidResponse;
                        }
                        else
                        {
                            this.logger.LogCritical("Can not create void IotptransId");
                        }
                    }
                    else
                    {
                        this.logger.LogCritical("Missing IotptransId");
                    }
                }
                else
                {
                    this.logger.LogCritical("Missing user");
                }
            }
            catch (Exception e)
            {
                this.logger.LogError(e,"Error in void");
            }
            VoidResponse ??= new VoidResponse()
            {
                StatusType = "Void",
                ProcessState = "Failed",
                StatusDesc = "Unknown",
                CompletionCode = "Unknown"
            };
            return VoidResponse;
        }

        /// <summary>
        /// Process XML type Void requests
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<Model.VoidResponse> ProcessXml(Model.VoidRequest request)
        {
            // Load the XML document based on the request type
            XDocument? egov = GetEgovXDocument(request: request);
            Model.VoidResponse? VoidResponse = null;

            try
            {
                // Get the user information for constructing the Void XML
                var user_token = await userToken.GetUser();
                if (user_token != null)
                {
                    var user = await this.user.By_Id(user_token.Id);
                    var contact = await this.contact.By_User_Id(user.Id);
                    if (user != null)
                    {
                        if (request.Iotptrans_Id != null)
                        {
                            // Process each Void request and send the XML to the server
                            var iotptrans_Id = await CreateVoidIotpTransId(request.Iotptrans_Id);
                            if (iotptrans_Id != null && egov != null)
                            {
                                var VoidXML = CreateVoidXDocument(egov: egov, IOTPTransId: iotptrans_Id, ProcessReference: request.Iotptrans_Id,
                                    UserID: $"{contact.First} {contact.Last}",
                                    userId: user.Id);
                                var voidResponse = await SendRequestXDocument(VoidXML: VoidXML);
                                var parsedVoidResponse = ParseVoidResponse(response: voidResponse);
                                if (parsedVoidResponse != null)
                                {
                                    VoidResponse = parsedVoidResponse;
                                    await this.import.By_Iotptrans_Id(iotptrans_Id: iotptrans_Id);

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
                        }
                    }
                }
            }
            catch (Exception e)
            {
                this.logger.LogError(e, "Error in void");
            }
            // Process each Void request and send the XML to the server
            VoidResponse ??= new VoidResponse()
            {
                StatusType = "Void",
                ProcessState = "Failed",
                StatusDesc = "Unknown",
                CompletionCode = "Unknown"
            };
            return VoidResponse;
        }

        /// <summary>
        /// Load the appropriate XML document based on the request configuration
        /// </summary>
        /// <returns></returns>
        private XDocument? GetEgovCancelXDocument()
        {
            if (egovConfiguration.Value.XML?.VoidCancel != null)
            {
                return XDocument.Load(egovConfiguration.Value.XML.VoidCancel);
            }
            return null;
        }

        /// <summary>
        /// Load the appropriate XML document based on the request configuration
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private XDocument? GetEgovXDocument(Model.VoidRequest request)
        {
            XDocument? egov = null;

            // Check for null values and set defaults
            request.PullOff ??= false;
            request.Return ??= false;
            request.PreventBankTransmit ??= false;

            if (egovConfiguration.Value.XML != null)
            {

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
                    if (egovConfiguration.Value.XML.VoidNoBank != null)
                    {
                        egov = XDocument.Load(egovConfiguration.Value.XML.VoidNoBank);
                    }
                }
                else
                {
                    if (egovConfiguration.Value.XML.Void != null)
                    {
                        egov = XDocument.Load(egovConfiguration.Value.XML.Void);
                    }
                }
                return egov;
            }
            return null;
        }

        /// <summary>
        /// Create the Void XML document
        /// </summary>
        /// <param name="egov"></param>
        /// <param name="IOTPTransId"></param>
        /// <param name="ProcessReference"></param>
        /// <param name="UserID"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        private static XDocument CreateVoidXDocument(XDocument egov, string IOTPTransId, string ProcessReference, string UserID, int? userId)
        {
            // Retrieve the Void element from the XML
            var VoidElement = egov.Descendants("Void").FirstOrDefault();
            if (VoidElement != null)
            {
                // Get the current date and time
                DateTimeOffset currentDateTimeOffset = DateTimeOffset.Now;
                string formattedDateTime = currentDateTimeOffset.ToString("yyyy-MM-ddTHH:mm:sszzz");
                string offsetString = currentDateTimeOffset.Offset.ToString("hh':'mm");

                // Set attributes for the Void element
                VoidElement.SetAttributeValue("ProcessReference", ProcessReference);
                VoidElement.SetAttributeValue("UserID", UserID);
                if (userId != null)
                {
                    VoidElement.SetAttributeValue("UserId", userId.ToString());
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
        /// Create the Void cancel XML document
        /// </summary>
        /// <param name="egov"></param>
        /// <param name="IOTPTransId"></param>
        /// <param name="ProcessReference"></param>
        /// <param name="UserID"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        private static XDocument CreateVoidCancelXDocument(XDocument egov, string IOTPTransId, string ProcessReference, string UserID, int? userId)
        {
            // Retrieve the Void element from the XML
            var VoidElement = egov.Descendants("VoidCancel").FirstOrDefault();
            if (VoidElement != null)
            {
                // Get the current date and time
                DateTimeOffset currentDateTimeOffset = DateTimeOffset.Now;
                string formattedDateTime = currentDateTimeOffset.ToString("yyyy-MM-ddTHH:mm:sszzz");
                string offsetString = currentDateTimeOffset.Offset.ToString("hh':'mm");

                // Set attributes for the Void element
                VoidElement.SetAttributeValue("ProcessReference", ProcessReference);
                VoidElement.SetAttributeValue("UserID", UserID);
                if (userId != null)
                {
                    VoidElement.SetAttributeValue("UserId", userId.ToString());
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
        /// Create the iotptrans id for a void
        /// </summary>
        /// <param name="IOTPTransId"></param>
        /// <returns></returns>
        private async Task<string?> CreateVoidIotpTransId(string? IOTPTransId)
        {
            var iotp_Trans_Id_Generation = await this.iotp_Trans_Id_Generation.Void(iotptrans_Id: IOTPTransId);
            return iotp_Trans_Id_Generation.Iotptrans_Id;
        }

        /// <summary>
        /// Send the Void request XML to the server and parse the response
        /// </summary>
        /// <param name="VoidXML"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private async Task<XDocument> SendRequestXDocument(XDocument VoidXML)
        {
            // Convert the VoidXML XDocument to a StringContent object with UTF-8 encoding and the content type "application/xml"
            using var content = new StringContent(VoidXML.ToString(), System.Text.Encoding.UTF8, "application/xml");
            try
            {
                // Send the HTTP POST request to the server with the VoidXML data as content
                HttpResponseMessage response = await httpClient.PostAsync(egovConfiguration.Value.Processor, content);

                // Check if the response is successful (HTTP status code 2xx)
                if (response.IsSuccessStatusCode)
                {
                    // Read the XML response content as a string
                    string xmlResponse = await response.Content.ReadAsStringAsync();

                    // Parse the XML response string into an XDocument
                    XDocument xmlDoc = XDocument.Parse(xmlResponse);

                    // Parse the XML response and create a VoidResponse object with relevant information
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
        /// Parse the XML response from the server and create a VoidResponse object
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        private static Model.VoidResponse ParseVoidResponse(XDocument response)
        {
            Model.VoidResponse VoidResponse = new();

            // Get the "Status" element under "VoidRespBlk" in the XML response
            var VoidStatus = response.Descendants("VoidRespBlk").Elements("Status").FirstOrDefault();
            var returnStatus = response.Descendants("ReturnRespBlk").Elements("Status").FirstOrDefault();

            var status = VoidStatus ?? returnStatus;

            if (status == null)
            {
                // If the "Status" element is not found, set default values for the VoidResponse object
                VoidResponse.StatusType = "Void";
                VoidResponse.ProcessState = "Failed";
                VoidResponse.StatusDesc = "Unknown";
                VoidResponse.CompletionCode = "Unknown";
            }
            else
            {
                // If the "Status" element is found, extract the attributes and set them to the VoidResponse object
                VoidResponse.StatusType = status.Attribute("StatusType")?.Value;
                VoidResponse.ProcessState = status.Attribute("ProcessState")?.Value;
                VoidResponse.CompletionCode = status.Attribute("CompletionCode")?.Value;
                VoidResponse.StatusDesc = status.Attribute("StatusDesc")?.Value;
            }

            // Return the created VoidResponse object with the parsed information
            return VoidResponse;
        }

        /// <summary>
        /// Parse the XML response from the server and create a VoidResponse object
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        private static Model.VoidResponse ParseVoidCancelResponse(XDocument response)
        {
            Model.VoidResponse VoidResponse = new();

            // Get the "Status" element under "VoidRespBlk" in the XML response
            var status = response.Descendants("VoidCancelRespBlk").Elements("Status").FirstOrDefault();

            if (status == null)
            {
                // If the "Status" element is not found, set default values for the VoidResponse object
                VoidResponse.StatusType = "Void";
                VoidResponse.ProcessState = "Failed";
                VoidResponse.StatusDesc = "Unknown";
                VoidResponse.CompletionCode = "Unknown";
            }
            else
            {
                // If the "Status" element is found, extract the attributes and set them to the VoidResponse object
                VoidResponse.StatusType = status.Attribute("StatusType")?.Value;
                VoidResponse.ProcessState = status.Attribute("ProcessState")?.Value;
                VoidResponse.CompletionCode = status.Attribute("CompletionCode")?.Value;
                VoidResponse.StatusDesc = status.Attribute("StatusDesc")?.Value;
            }

            // Return the created VoidResponse object with the parsed information
            return VoidResponse;
        }

    }
}

