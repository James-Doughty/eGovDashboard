using Microsoft.Extensions.Options;
using Model;
using System.Xml.Linq;

namespace BusinessObjectLayer
{
    public partial class Profile_XML(
        BusinessObjectLayer.Security.IUserToken userToken,
        DataAccessLayer.IUser user,
        IProfile_Data profile_Data,
        IOptions<Model.Egov_Configuration> egovConfiguration,
        IHttpClient httpClient
            ) : IProfile_XML
    {
        private readonly BusinessObjectLayer.Security.IUserToken userToken = userToken;
        private readonly DataAccessLayer.IUser user = user;
        private readonly IProfile_Data profile_Data = profile_Data;
        private readonly IOptions<Model.Egov_Configuration> egovConfiguration = egovConfiguration;
        private readonly IHttpClient httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));

        /// <summary>
        /// Process the unstore XML request
        /// </summary>
        /// <param name="profileId"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<Model.Action_Result?> ProcessUnStoreXml(string? profileId, int? accountId)
        {
            // Load the XML document for unstore operation
            XDocument? egov = GetEgovUnStoreXDocument();

            // Retrieve user token
            var user_token = await userToken.GetUser();
            if (user_token != null)
            {
                // Retrieve user details
                var user = await this.user.By_Id(user_token.Id);

                // Create IOTP transaction ID
                var Iotp_Trans_Id = await profile_Data.CreateProfileIotpTransId(null, profileId, user.Id);

                // Generate XML for unstore profile
                var unstore_profile_XML = Generate_Egov_UnStoreProfile(egov, profileId, accountId, user_token.Id, Iotp_Trans_Id);

                // Send request and get response
                var profileResponse = await SendRequestXDocument(document: unstore_profile_XML);

                // Parse XML response
                var parsedProfileResponse = ParseProfileDeleteResponse(response: profileResponse);

                // Create action result object
                var action_Result = new Model.Action_Result();
                if (parsedProfileResponse.ProcessState == "CompletedOk")
                {
                    // Delete profile if unstore operation is successful
                    //await profile.Delete_By_Profile_Id_Account_Id(profileId, accountId, user.Id);
                    await profile_Data.Delete_By_Profile_Id_Account_Id(profileId, accountId, user.Id);
                    action_Result.Valid = true;
                    action_Result.Object = await profile_Data.By_Profile_Id(profileId); //await this.profile_Details.By_Profile_Id(profileId);
                }
                else
                {
                    action_Result.Message = "Could not delete profile";
                }
                return action_Result;
            }
            return null;
        }


        /// <summary>
        /// Make payment XML request
        /// </summary>
        /// <param name="profile_Request"></param>
        /// <returns></returns>
        public async Task<Model.Action_Result?> Make_PaymentXml(Profile_Payment_Request profile_Request)
        {
            // Load the XML document for payment operation
            XDocument? egov = GetEgovPaymentXDocument();

            // Retrieve user token
            var user_token = await userToken.GetUser();
            if (user_token != null)
            {
                // Retrieve user details
                var user = await this.user.By_Id(user_token.Id);
                if (user != null)
                {
                    // Retrieve customer details if not provided
                    profile_Request.Customer ??= await profile_Data.Get_Customer(null, profile_Request.Profile_Id, profile_Request.Account_Id);

                    // Retrieve card details if not provided
                    //if (profile_Request.Card is null)
                    //{
                    profile_Request.Card = await profile_Data.Get_Card(null, profile_Request.Profile_Id, profile_Request.Account_Id);
                    //}

                    // Create IOTP transaction ID
                    var Iotp_Trans_Id = await profile_Data.CreateProfilePaymentIotpTransId(profile_Request.Iotp_Trans_Id, profile_Request.Profile_Id, user.Id);

                    // Generate XML for payment profile
                    var profileXML = await Generate_Egov_ProfilePayment(egov, profile_Request, Iotp_Trans_Id);

                    // Send request and get response
                    var profileResponse = await SendRequestXDocument(document: profileXML);

                    // Parse XML response
                    var parsedProfileResponse = ParseProfileResponse(response: profileResponse);

                    // Create action result object
                    var action_Result = new Model.Action_Result();
                    // Set action result based on process state
                    action_Result.Valid = parsedProfileResponse.ProcessState == "CompletedOk";
                    action_Result.Message = parsedProfileResponse.StatusDesc;

                    return action_Result;
                }
            }
            return null;
        }


        // Process XML type profile requests
        // Process storing XML request
        public async Task<Model.Action_Result?> ProcessStoreXml(Profile_Request profile_Request)
        {
            // Load the XML document for storing operation
            XDocument? egov = GetEgovStoreXDocument();

            // Retrieve user token
            var user_token = await userToken.GetUser();
            if (user_token != null)
            {
                // Retrieve user details
                var user = await this.user.By_Id(user_token.Id);
                if (user != null)
                {
                    // Retrieve customer details if not provided
                    profile_Request.Customer ??= await profile_Data.Get_Customer(profile_Request.Iotp_Trans_Id, profile_Request.Profile_Id, profile_Request.Account_Id);

                    // Retrieve card details if not provided
                    profile_Request.Card ??= await profile_Data.Get_Card(profile_Request.Iotp_Trans_Id, profile_Request.Profile_Id, profile_Request.Account_Id);

                    // Retrieve merchants if not provided
                    if (profile_Request.Profile_Merchant_Terminal is null)
                    {
                        var merchants = await profile_Data.Get_Merchants(profile_Request.Iotp_Trans_Id, profile_Request.Profile_Id);
                        if (merchants != null)
                        {
                            profile_Request.Profile_Merchant_Terminal = [];
                            foreach (var merchant in merchants)
                            {
                                profile_Request.Profile_Merchant_Terminal.Add(new Profile_Merchant()
                                {
                                    MID = merchant.Mid
                                });
                            }
                        }
                    }

                    // Create IOTP transaction ID
                    var Iotp_Trans_Id = await profile_Data.CreateProfileIotpTransId(profile_Request.Iotp_Trans_Id, profile_Request.Profile_Id, user.Id);

                    // Generate XML for storing profile
                    var profileXML = Generate_Egov_Profile(egov, profile_Request, Iotp_Trans_Id, user_token.Id);

                    // Send request and get response
                    var profileResponse = await SendRequestXDocument(document: profileXML);
                    var parsedProfileResponse = ParsePayResponse(response: profileResponse);

                    // Create action result object
                    var action_Result = new Model.Action_Result();

                    if (parsedProfileResponse.ProcessState == "CompletedOk")
                    {
                        var hasValue = false;
                        var offsetCount = 0;
                        // Wait until the transaction is stored
                        while (!hasValue && offsetCount < 3000)
                        {
                            IList<Model.Iotp_Transaction> search = await profile_Data.Transaction_By_Iotptrans_Id(Iotp_Trans_Id);
                            hasValue = search.Count > 0;
                            System.Threading.Thread.Sleep(1000);
                            offsetCount++;
                        }
                        // Set action result validity
                        action_Result.Valid = hasValue;
                        if (action_Result.Valid)
                        {
                            // Set action result object based on requested returns
                            if (profile_Request.Returns == Profile_Returns.Iotp_Transaction_Detail)
                            {
                                action_Result.Object = new Model.Iotp_Transaction_Detail_Result(
                                    await profile_Data.Transaction_Detail_By_Iotptrans_Id(user.Id, profile_Request.Iotp_Trans_Id));
                            }
                            else if (profile_Request.Returns == Profile_Returns.Profile_Details)
                            {
                                action_Result.Object = await profile_Data.By_Profile_Id(profile_Request.Profile_Id);
                            }
                        }
                    }
                    else
                    {
                        action_Result.Message = "Could not create profile";
                    }
                    return action_Result;
                }
            }
            return null;
        }

        /// <summary>
        /// Generate a profile payment for eGov
        /// </summary>
        /// <param name="egov"></param>
        /// <param name="request"></param>
        /// <param name="IOTPTransId"></param>
        /// <returns></returns>
        private async Task<XDocument?> Generate_Egov_ProfilePayment(XDocument? egov, Model.Profile_Payment_Request request, string? IOTPTransId)
        {
            if (egov != null)
            {
                SetTransRefBlk(egov, IOTPTransId);
                var card = egov.Descendants("IotpMessage")
                        .Elements("PayReqBlk")
                        .Elements("PaySchemeData")
                        .Descendants("Payment")
                        .Elements("Card")
                        .FirstOrDefault();

                if (request.Account_Id != null)
                {
                    card?.SetAttributeValue("AccountId", request.Account_Id);
                }

                if (request.Merchant_Descriptor != null)
                {
                    card?.SetAttributeValue("Merchant", request.Merchant_Descriptor);
                }

                if (request.Phone != null)
                {
                    card?.SetAttributeValue("Phone", request.Phone);
                }

                if (request.Profile_Id != null)
                {
                    card?.SetAttributeValue("Profile", request.Profile_Id);
                }

                card?.SetAttributeValue("Name", request.Card?.Card_Holder_Name);

                SetCustomer(egov, request.Customer);

                decimal amount = 0;

                if (request.Merchant_Terminals != null)
                {
                    foreach (var merchant in request.Merchant_Terminals)
                    {
                        if (merchant.Amount != null)
                        {
                            SetRevenue(egov, merchant.MID, merchant.TID, (decimal)merchant.Amount);
                            amount += (decimal)merchant.Amount;
                        }
                    }
                }
                request.Service_Fee ??= false;

                if ((bool)request.Service_Fee)
                {
                    var serviceFee = await profile_Data.Default_Service_Fee();
                    if (serviceFee?.Charge != null)
                    {
                        var fee = (serviceFee.Charge / 100) * amount;
                        SetRevenue(egov, serviceFee.MID, serviceFee.TID, (decimal)fee);
                        amount += Math.Round((decimal)fee, 2);
                    }
                }

                egov
                    .Descendants("IotpMessage")
                    .Elements("PayReqBlk")
                    .Elements("BrandList")
                    .Elements("CurrencyAmount")
                    .FirstOrDefault()
                    ?.SetAttributeValue("Amount", amount);

                return egov;
            }
            return null;
        }

        /// <summary>
        /// Generate a profile for eGov
        /// </summary>
        /// <param name="egov"></param>
        /// <param name="request"></param>
        /// <param name="IOTPTransId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        private static XDocument? Generate_Egov_Profile(XDocument? egov, Model.Profile_Request request, string? IOTPTransId,int? userId)
        {
            if (egov != null)
            {
                SetTransRefBlk(egov, IOTPTransId);
                SetBrandSelection(egov, request.Card?.Token);
                SetCardDetails(egov, request.Card, request.Default_Account);
                SetCustomer(egov, request.Customer);
                SetProfile(egov, request.Profile_Id, request.Account_Id, userId);
                if (request.Profile_Merchant_Terminal != null)
                {
                    foreach (var merchant in request.Profile_Merchant_Terminal)
                    {
                        if (merchant.MID != null)
                        {
                            var account_node = new XElement("Account");
                            var merchant_node = new XElement("Merchant");

                            account_node.Add(merchant_node);
                            merchant_node.Add(new XAttribute("ID", merchant.MID));

                            egov.Descendants("IotpMessage")
                                .Elements("PayReqBlk")
                                .Elements("PaySchemeData")
                                .Descendants("Profile")
                                .FirstOrDefault()
                                ?.Add(account_node);
                        }
                    }
                }

                return egov;
            }
            return null;
        }

        /// <summary>
        /// Generate a un-store for eGov
        /// </summary>
        /// <param name="egov"></param>
        /// <param name="profileId"></param>
        /// <param name="accountId"></param>
        /// <param name="userId"></param>
        /// <param name="IOTPTransId"></param>
        /// <returns></returns>
        private static XDocument? Generate_Egov_UnStoreProfile(XDocument? egov, string? profileId, int? accountId, int? userId, string? IOTPTransId)
        {
            if (egov != null)
            {
                SetTransRefBlk(egov, IOTPTransId);
                SetProfile(egov, profileId, accountId, userId);
                return egov;
            }
            return egov;
        }

        /// <summary>
        /// Load eGov xml
        /// </summary>
        /// <returns></returns>
        private XDocument? GetEgovStoreXDocument()
        {
            XDocument? egov = null;
            if (egovConfiguration.Value.XML?.Store != null)
            {
                egov = XDocument.Load(egovConfiguration.Value.XML.Store);
            }
            return egov;
        }

        /// <summary>
        /// Load eGov xml
        /// </summary>
        /// <returns></returns>
        private XDocument? GetEgovPaymentXDocument()
        {
            XDocument? egov = null;
            if (egovConfiguration.Value.XML?.Payment != null)
            {
                egov = XDocument.Load(egovConfiguration.Value.XML.Payment);
            }
            return egov;
        }

        /// <summary>
        /// Load eGov xml
        /// </summary>
        /// <returns></returns>
        private XDocument? GetEgovUnStoreXDocument()
        {
            XDocument? egov = null;
            if (egovConfiguration.Value.XML?.Unstore != null)
            {
                egov = XDocument.Load(egovConfiguration.Value.XML.Unstore);
            }
            return egov;
        }

        /// <summary>
        /// Set the eGov section
        /// </summary>
        /// <param name="egov"></param>
        /// <param name="IOTPTransId"></param>
        private static void SetTransRefBlk(XDocument egov, string? IOTPTransId)
        {
            // Get current date and time
            DateTimeOffset currentDateTimeOffset = DateTimeOffset.Now;
            string formattedDateTime = currentDateTimeOffset.ToString("yyyy-MM-ddTHH:mm:sszzz");
            string offsetString = currentDateTimeOffset.Offset.ToString("hh':'mm");

            // Update attributes for transaction reference block
            egov.Descendants("IotpMessage")
                .Elements("TransRefBlk")
                .Elements("TransId")
                .FirstOrDefault()
                ?.SetAttributeValue("IOTPTransId", IOTPTransId);

            // Set transaction timestamp
            egov.Descendants("IotpMessage")
                .Elements("TransRefBlk")
                .Elements("TransId")
                .FirstOrDefault()
                ?.SetAttributeValue("TransTimestamp", formattedDateTime);

            // Set message ID timestamp
            egov.Descendants("IotpMessage")
                .Elements("TransRefBlk")
                .Elements("MsgId")
                .FirstOrDefault()
                ?.SetAttributeValue("Timestamp", formattedDateTime + offsetString);

            // Set payment request block attributes
            egov.Descendants("IotpMessage")
                .Elements("PayReqBlk")
                .Elements("Payment")
                .FirstOrDefault()
                ?.SetAttributeValue("OkFrom", formattedDateTime);

            egov.Descendants("IotpMessage")
                .Elements("PayReqBlk")
                .Elements("Payment")
                .FirstOrDefault()
                ?.SetAttributeValue("OkTo", formattedDateTime + offsetString);
        }

        /// <summary>
        /// Set the eGov section
        /// </summary>
        /// <param name="egov"></param>
        /// <param name="profileId"></param>
        /// <param name="accountId"></param>
        /// <param name="userId"></param>
        private static void SetProfile(XDocument egov, string? profileId, int? accountId, int? userId)
        {
            var profileType = egov.Descendants("IotpMessage")
                    .Elements("PayReqBlk")
                    .Elements("PaySchemeData")
                    .Descendants("Payment")
                    .Elements("Card")
                    .FirstOrDefault();

            // Set the Profile attribute within ProfileType element
            profileType?.SetAttributeValue("Profile", profileId);
            if (profileId == null && profileType?.Attribute("Profile") != null)
            {
                profileType.SetAttributeValue("Profile", profileType.Attribute("Profile"));
            }

            // Set the AccountId attribute if it's not null
            if (accountId != null)
            {
                profileType?.SetAttributeValue("AccountId", accountId);
            }

            // Set the UserId attribute
            profileType?.SetAttributeValue("UserId", userId);
        }

        /// <summary>
        /// Set the brand selection
        /// </summary>
        /// <param name="egov"></param>
        /// <param name="token"></param>
        private static void SetBrandSelection(XDocument egov, string? token)
        {
            var Brand = token?.Substring(1, 1); // Extract the brand digit from the token
            string BrandRef = "";

            if (Brand != null)
            {
                // Determine the corresponding BrandRef based on the brand digit
                switch (Brand)
                {
                    case "2":
                        BrandRef = "M1.8";
                        break;
                    case "3":
                        BrandRef = "M1.5";
                        break;
                    case "4":
                        BrandRef = "M1.9";
                        break;
                    case "5":
                        BrandRef = "M1.8";
                        break;
                    case "6":
                        BrandRef = "M1.7";
                        break;
                }
            }

            // Set the BrandRef attribute within the BrandSelection element
            egov.Descendants("IotpMessage")
                .Elements("PayReqBlk")
                .Elements("BrandSelection")
                .FirstOrDefault()
                ?.SetAttributeValue("BrandRef", BrandRef);
        }

        /// <summary>
        /// Set the card details
        /// </summary>
        /// <param name="egov"></param>
        /// <param name="card"></param>
        /// <param name="Default_Account"></param>
        private static void SetCardDetails(XDocument? egov, Model.Iotp_Transaction_Detail_Card? card, bool? Default_Account)
        {
            if (egov != null && card != null)
            {
                // Find the first "Card" element within the XML document
                var cardElement = egov.Descendants("IotpMessage")
                    .Elements("PayReqBlk")
                    .Elements("PaySchemeData")
                    .Descendants("Payment")
                    .Elements("Card")
                    .FirstOrDefault();

                if (cardElement != null)
                {
                    // Set the attributes of the card element using the card object's properties
                    cardElement.SetAttributeValue("Token", card.Token);
                    cardElement.SetAttributeValue("Name", card.Card_Holder_Name);
                    cardElement.SetAttributeValue("Number", card.Number);

                    // Set the expiration date attributes if expiration date is not null
                    if (card.Expiration != null)
                    {
                        cardElement.Elements("ExpDate")
                            .FirstOrDefault()
                            ?.SetAttributeValue("Day", card.Expiration.Value.Day);
                        cardElement.Elements("ExpDate")
                            .FirstOrDefault()
                            ?.SetAttributeValue("Month", card.Expiration.Value.Month);
                        cardElement.Elements("ExpDate")
                            .FirstOrDefault()
                            ?.SetAttributeValue("Year", card.Expiration.Value.Year);
                    }

                    // Set the "DefaultAccount" attribute based on the Default_Account boolean value
                    if (Default_Account != null)
                    {
                        if ((bool)Default_Account)
                        {
                            cardElement.SetAttributeValue("DefaultAccount", "Y");
                        }
                        else
                        {
                            cardElement.SetAttributeValue("DefaultAccount", "N");
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Sets customer details within the provided XML document.
        /// </summary>
        /// <param name="egov">The XML document where customer details will be set.</param>
        /// <param name="customer">The customer object containing the details to be set.</param>
        private static void SetCustomer(XDocument? egov, Model.Iotp_Customer? customer)
        {
            // Check if both the XML document and customer object are not null
            if (egov != null && customer != null)
            {
                var billTo = egov.Descendants("IotpMessage")
                    .Elements("PayReqBlk")
                    .Elements("PaySchemeData")
                    .Descendants("BillTo")
                    .FirstOrDefault();

                var postal = billTo?.Elements("Postal").FirstOrDefault();

                if (customer.Country is null || customer.Country == "")
                {
                    customer.Country = "US";
                }

                // Set customer's country code and postal code
                postal?.SetAttributeValue("CountryCode", customer.Country);

                postal?.SetAttributeValue("PostalCode", customer.Zip);

                // Set company name, name prefix, first name, last name, middle name, and suffix
                postal?.Elements("Company")
                    .Elements("Name")
                    .FirstOrDefault()
                    ?.SetAttributeValue("Name", customer.Company);

                postal?.Elements("Name")
                    .FirstOrDefault()
                    ?.SetAttributeValue("Prefix", customer.Prefix);

                postal?.Elements("Name")
                    .FirstOrDefault()
                    ?.SetAttributeValue("First", customer.First_Name);

                postal?.Elements("Name")
                    .FirstOrDefault()
                    ?.SetAttributeValue("Last", customer.Last_Name);

                postal?.Elements("Name")
                    .FirstOrDefault()
                    ?.SetAttributeValue("Middle", customer.Middle_Name);

                postal?.Elements("Name")
                    .FirstOrDefault()
                    ?.SetAttributeValue("Suffix", customer.Suffix);

                // Set customer's address details (street, city, state/province)
                postal?.Elements("Street")
                    .FirstOrDefault()
                    ?.SetAttributeValue("Line1", customer.Address_1);

                postal?.Elements("Street")
                    .FirstOrDefault()
                    ?.SetAttributeValue("Line2", customer.Address_2);

                postal?.Elements("City")
                    .FirstOrDefault()
                    ?.SetAttributeValue("Name", customer.City);

                postal?.Elements("StateProv")
                    .FirstOrDefault()
                    ?.SetAttributeValue("Name", customer.State);

                // Set customer's email and phone number
                billTo?.Elements("Online")
                    .Elements("Email")
                    .FirstOrDefault()
                    ?.SetAttributeValue("Address", customer.Email);

                billTo?.Elements("Telecom")
                    .Elements("Phone")
                    .FirstOrDefault()
                    ?.SetAttributeValue("Number", customer.Phone);
            }
        }

        /// <summary>
        /// Sets revenue-related details within the provided XML document.
        /// </summary>
        /// <param name="egov">The XML document where revenue details will be set.</param>
        /// <param name="MID">The Merchant ID (MID) associated with the revenue.</param>
        /// <param name="TID">The Terminal ID (TID) associated with the revenue.</param>
        /// <param name="Amount">The revenue amount to be set.</param>
        private static void SetRevenue(XDocument? egov, string? MID, string? TID, decimal? Amount)
        {
            // Check if the XML document is not null
            if (egov != null && MID != null && TID != null && Amount != null)
            {
                // Create XML nodes for account, merchant, terminal, and amount
                var account_node = new XElement("Account");
                var merchant_node = new XElement("Merchant");
                var terminal_node = new XElement("Terminal");
                var amount_node = new XElement("Split");

                // Add merchant, terminal, and amount nodes to the account node
                account_node.Add(merchant_node);
                account_node.Add(terminal_node);
                account_node.Add(amount_node);

                // Add attributes for merchant ID and terminal ID
                merchant_node.Add(new XAttribute("ID", MID));
                terminal_node.Add(new XAttribute("ID", TID));

                // Add attribute for revenue amount
                amount_node.Add(new XAttribute("Amount", Amount));

                // Add the account node to the appropriate location in the XML document
                egov.Descendants("IotpMessage")
                    .Elements("PayReqBlk")
                    .Elements("PaySchemeData")
                    .Descendants("Revenue")
                    .FirstOrDefault()
                    ?.Add(account_node);
            }
        }

        /// <summary>
        /// Send the profile request XML to the server and parse the response
        /// </summary>
        /// <param name="document"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private async Task<XDocument?> SendRequestXDocument(XDocument? document)
        {
            if (document != null)
            {
                // Convert the profileXML XDocument to a StringContent object with UTF-8 encoding and the content type "application/xml"
                using var content = new StringContent(document.ToString(), System.Text.Encoding.UTF8, "application/xml");
                try
                {
                    // Send the HTTP POST request to the server with the profileXML data as content
                    HttpResponseMessage response = await httpClient.PostAsync(egovConfiguration.Value.Processor, content);

                    // Check if the response is successful (HTTP status code 2xx)
                    if (response.IsSuccessStatusCode)
                    {
                        // Read the XML response content as a string
                        string xmlResponse = await response.Content.ReadAsStringAsync();

                        // Parse the XML response string into an XDocument
                        XDocument xmlDoc = XDocument.Parse(xmlResponse);

                        // Parse the XML response and create a ProfileResponse object with relevant information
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
            return null;
        }

        /// <summary>
        /// Parse the XML response from the server and create a ProfileResponse object
        /// </summary>
        /// <param name="response"></param>
        /// <param name="elementName"></param>
        /// <returns></returns>
        private static Model.ProfileResponse ParseResponse(XDocument? response, string elementName)
        {
            Model.ProfileResponse profileResponse = new();

            if (response == null)
            {
                // If the "Status" element is not found, set default values for the profileResponse object
                profileResponse.StatusType = "Profile";
                profileResponse.ProcessState = "Failed";
                profileResponse.StatusDesc = "Unknown";
                profileResponse.CompletionCode = "Unknown";
            }
            else
            {
                // Get the "Status" element under the specified element name in the XML response
                var returnStatus = response.Descendants(elementName).Elements("Status").FirstOrDefault();

                if (returnStatus == null)
                {
                    // If the "Status" element is not found, set default values for the profileResponse object
                    profileResponse.StatusType = "Profile";
                    profileResponse.ProcessState = "Failed";
                    profileResponse.StatusDesc = "Unknown";
                    profileResponse.CompletionCode = "Unknown";
                }
                else
                {
                    // If the "Status" element is found, extract the attributes and set them to the profileResponse object
                    profileResponse.StatusType = returnStatus.Attribute("StatusType")?.Value;
                    profileResponse.ProcessState = returnStatus.Attribute("ProcessState")?.Value;
                    profileResponse.CompletionCode = returnStatus.Attribute("CompletionCode")?.Value;
                    profileResponse.StatusDesc = returnStatus.Attribute("StatusDesc")?.Value;
                }
            }
            // Return the created ProfileResponse object with the parsed information
            return profileResponse;
        }

        /// <summary>
        /// Parse the XML response from the server and create a ProfileResponse object for Profile
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        private static Model.ProfileResponse ParseProfileResponse(XDocument? response)
        {
            return ParseResponse(response, "ProfileRespBlk");
        }

        /// <summary>
        /// Parse the XML response from the server and create a ProfileResponse object for Profile
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        private static Model.ProfileResponse ParsePayResponse(XDocument? response)
        {
            return ParseResponse(response, "PayRespBlk");
        }

        /// <summary>
        /// Parse the XML response from the server and create a ProfileResponse object for Delete
        /// </summary>
        /// <param name="response"></param>
        /// <returns></returns>
        private static Model.ProfileResponse ParseProfileDeleteResponse(XDocument? response)
        {
            return ParseResponse(response, "DeleteRespBlk");
        }
    }
}
