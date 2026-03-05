using Model;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;

namespace BusinessObjectLayer
{
    public class ePay(DataAccessLayer.IePay ePay,
        DataAccessLayer.IConfiguration configuration,
        DataAccessLayer.IIotp_Transaction iotpTransaction,
        Security.IUserToken userToken,
        IePayServiceClientFactory ePayServiceClientFactory,
        IDelay delay,
        ILogger<ePay> logger) : IePay
    {
        private readonly DataAccessLayer.IePay _ePay = ePay;
        private readonly DataAccessLayer.IConfiguration _configuration = configuration;
        private readonly DataAccessLayer.IIotp_Transaction _iotpTransaction = iotpTransaction;
        private readonly BusinessObjectLayer.Security.IUserToken _userToken = userToken;
        private readonly IePayServiceClientFactory _ePayServiceClientFactory = ePayServiceClientFactory;
        private readonly IDelay delay = delay;
        private readonly ILogger<ePay> _logger = logger;

        public async Task<Action_Result> Process_Profile(string? id)
        {
            Action_Result actionResult = new();
            _logger.LogInformation("Starting to process profile with ID: {ProfileId}", id);
            try
            {
                // Get user token
                var userToken = await _userToken.GetUser();
                if (userToken != null)
                {
                    _logger.LogInformation("User token retrieved successfully for User_Id: {UserId}", userToken.Id);
                    // Get ePay service URL
                    var ePayServiceUrl = await _configuration.ePay_Service_URL();
                    if (ePayServiceUrl?.Value == null)
                    {
                        _logger.LogError("ePay service URL is not configured.");
                        actionResult.Valid = false;
                        actionResult.Message = "ePay service URL is not configured.";
                        return actionResult;
                    }
                    var ePayServiceSoapClient = _ePayServiceClientFactory.CreateClient(serviceUrl: ePayServiceUrl.Value);

                    // Retrieve cached data
                    var data = await ePayServiceSoapClient.RetrieveCachedDataAsync(GroupID: id);
                    if (data != null)
                    {
                        _logger.LogInformation("Cached data retrieved successfully for GroupID: {GroupID}", id);

                        // Extract necessary information from the XML
                        var transIdNd = data.SelectSingleNode("//*/TransId");
                        var statusNd = data.SelectSingleNode("//*/Status");
                        var profile = data.SelectSingleNode("//*/Payment/Card");

                        if (profile?.Attributes == null || transIdNd?.Attributes == null || statusNd?.Attributes == null)
                        {
                            _logger.LogError("Could not retrieve required data from ePay XML for GroupID: {GroupID}", id);
                            actionResult.Valid = false;
                            actionResult.Message = "Could not retrieve data from ePay. Transaction needs to be manually checked.";
                        }
                        else
                        {
                            _logger.LogInformation("ePay service URL retrieved: {ePayServiceUrl}", ePayServiceUrl.Value);

                            string? profileId = profile?.Attributes["Profile"]?.Value;
                            string? iotpTransId = transIdNd?.Attributes["IOTPTransId"]?.Value;
                            string? iotpStatus = statusNd?.Attributes["ProcessState"]?.Value;

                            _logger.LogInformation("Extracted Profile ID: {ProfileId}, IOTP Transaction ID: {IotpTransId}, Status: {IotpStatus}", profileId, iotpTransId, iotpStatus);

                            if (iotpStatus == "CompletedOk")
                            {
                                bool hasValue = false;
                                int offsetCount = 0;

                                // Check transaction status in a loop with a max of 300 iterations
                                while (!hasValue && offsetCount < 300)
                                {
                                    var search = await _iotpTransaction.By_Iotptrans_Id(iotptrans_Id: iotpTransId);
                                    hasValue = search.Count > 0;
                                    await delay.Wait(1000);
                                    offsetCount++;
                                }

                                _logger.LogInformation("Transaction status check completed. HasValue: {HasValue}, OffsetCount: {OffsetCount}", hasValue, offsetCount);

                                // Set result
                                actionResult.Object = profileId;
                                actionResult.Valid = hasValue;
                            }
                        }
                    }
                    else
                    {
                        _logger.LogWarning("No cached data found for GroupID: {GroupID}", id);
                        actionResult.Valid = false;
                    }
                }
                else {
                    _logger.LogWarning("User token is null. Cannot process profile.");
                    actionResult.Valid = false;
                    actionResult.Message = "User token is null.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing profile with id: {Id}", id);
                actionResult.Valid = false;
                actionResult.Message = "An error occurred while processing the profile.";
            }

            return actionResult;
        }

        public async Task<Action_Result> Generate_ePay_Link(Model.Profile_Payment profilePayment)
        {
            Action_Result actionResult = new();
            _logger.LogInformation("Starting to generate ePay link for profile payment.");

            try
            {
                // Generate ePay document
                var ePayGenerate = await _ePay.Generate( returnPage: profilePayment.Return_Page, page: profilePayment.Page, profileId: profilePayment.Profile_Id);
                var ePayServiceUrl = await _configuration.ePay_Service_URL();
                var ePayRedirect = await _configuration.ePay_Redirect();

                if (ePayServiceUrl?.Value == null)
                {
                    _logger.LogError("ePay service URL is not configured.");
                    actionResult.Valid = false;
                    actionResult.Message = "ePay service URL is not configured.";
                    return actionResult;
                }
                if (ePayGenerate.Epay_Document == null)
                {
                    _logger.LogError("Could not generate ePay Document.");
                    actionResult.Valid = false;
                    actionResult.Message = "Could not generate ePay Document.";
                    return actionResult;
                }

                _logger.LogInformation("ePay document generated successfully.");

                var ePayServiceSoapClient = _ePayServiceClientFactory.CreateClient( serviceUrl: ePayServiceUrl.Value);

                if (profilePayment.Profile_Id != null)
                {
                    // Parse and update the ePay document with profile ID
                    XDocument ePayDoc = XDocument.Parse(text: ePayGenerate.Epay_Document);
                    ePayDoc
                        .Descendants("XMLPayment")
                        .Elements("ePayOptions")
                        .FirstOrDefault()?
                        .SetAttributeValue("Profile", profilePayment.Profile_Id);
                    ePayGenerate.Epay_Document = ePayDoc.ToString();

                    _logger.LogInformation("Updated ePay document with Profile ID: {ProfileId}", profilePayment.Profile_Id);
                }

                if (profilePayment.Merchants_Terminals != null)
                {
                    decimal amount = 0;
                    XDocument ePayDoc = XDocument.Parse(text: ePayGenerate.Epay_Document);
                    var profile = new XElement("Revenue");
                    ePayDoc
                        .Descendants("XMLPayment")
                        .FirstOrDefault()?
                        .Add(profile);

                    foreach (var merchantTerminal in profilePayment.Merchants_Terminals)
                    {
                        var account = new XElement("Account");
                        var merchant = new XElement("Merchant");
                        var terminal = new XElement("Terminal");
                        var split = new XElement("Split");
                        terminal.SetAttributeValue("ID", merchantTerminal.MID);
                        merchant.SetAttributeValue("ID", merchantTerminal.MID);
                        split.SetAttributeValue("Amount", 0);
                        account.Add(terminal);
                        account.Add(merchant);
                        account.Add(split);
                        profile.Add(account);
                    }

                    ePayDoc
                        .Descendants("XMLPayment")
                        .Elements("Agency")
                        .FirstOrDefault()?
                        .SetAttributeValue("Amount", amount);

                    ePayGenerate.Epay_Document = ePayDoc.ToString();

                    _logger.LogInformation("Updated ePay document with merchant terminals.");
                }

                // Send the updated ePay document to the service
                var result = await ePayServiceSoapClient.XMLPaymentAsync( XMLNd: ePayGenerate.Epay_Document);
                XDocument xmlDoc = XDocument.Parse( text: result);

                _logger.LogInformation("Received response from ePay service.");

                // Process the response
                if (xmlDoc?.Root?.Element("Validation") != null)
                {
                    XElement? validationElement = xmlDoc.Root.Element("Validation");
                    if (validationElement != null)
                    {
                        string? status = validationElement?.Attribute("Status")?.Value;
                        string? uid = validationElement?.Attribute("UID")?.Value;

                        if (status == "Valid")
                        {
                            _logger.LogInformation("ePay link generated successfully. UID: {UID}", uid);
                            actionResult.Valid = true;
                            actionResult.Object = ePayRedirect.Value + uid;
                        }
                        else
                        {
                            _logger.LogWarning("ePay link generation failed. Status: {Status}", status);
                            actionResult.Valid = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating ePay link for profile payment.");
                actionResult.Valid = false;
                actionResult.Message = "An error occurred while generating the ePay link.";
            }

            return actionResult;
        }
    }
}
