using BusinessObjectLayer.Security;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Model;
using Org.BouncyCastle.Pqc.Crypto.Lms;

namespace BusinessObjectLayer
{
    public partial class Device : IDevice
    {
        private readonly ILogger<Device>? logger; // Add logger
        // Add a reference to the interface
        private readonly IUserToken? userToken;
        private readonly IAccount_Type? accountType;
        private readonly TerminalDevice.IDevice device;
        /// <summary>
        /// Create the constructor with dependency injection
        /// </summary>
        // Constructor to initialize dependencies with ActivatorUtilitiesConstructor attribute
        [ActivatorUtilitiesConstructor]
        public Device(DataAccessLayer.IDevice _device,
            IUserToken userToken,
            IAccount_Type account_Type,
            TerminalDevice.IDevice device,
            ILogger<Device> logger)
        {
            // Assign the local variable with the reference
            this._device = _device;
            this.userToken = userToken;
            this.logger = logger;
            this.accountType = account_Type;
            this.device = device;
        }

        /// <summary>
        /// Saves a device.
        /// </summary>
        /// <param name="__data">The device data to save.</param>
        /// <returns>The result of the save operation.</returns>
        public async Task<Model.Action_Result> Save(Model.Device __data)
        {
            try
            {
                // Log the start of the Save operation.
                logger?.LogInformation("Starting Save operation for device.");

                // Retrieve the user information.
                var user = await this.userToken!.GetUser();

                if (user != null)
                {
                    Model.Action_Result action_Result = new();

                    // Set the user ID stamp on the device data.
                    __data.User_Id_Stamp = user.Id;

                    // Call the Save method from the data access layer.
                    var result = await this._device.Save(__data: __data);

                    action_Result.Object = result;
                    action_Result.Valid = true;

                    // Log the successful completion of the Save operation.
                    logger?.LogInformation("Completed Save operation for device.");

                    return action_Result;
                }
                else
                {
                    throw new ArgumentException("Missing User");
                }
            }
            catch (Exception ex)
            {
                // Log the exception using the logger.
                logger?.LogError(ex, "An error occurred during the Save operation.");
                return new Model.Action_Result { Valid = false, Exception = ex.Message };
            }
        }


        /// <summary>
        /// Deletes a device by its ID.
        /// </summary>
        /// <param name="id">The ID of the device to delete.</param>
        /// <returns>The result of the delete operation.</returns>
        public async Task<Model.Action_Result> Delete(int? id)
        {
            try
            {
                if (id != null)
                {
                    // Log the start of the Delete operation.
                    logger?.LogInformation("Starting Delete operation for device ID: {Id}", id);

                    // Retrieve the user information.
                    var user = await this.userToken!.GetUser();

                    if (user != null)
                    {
                        Model.Action_Result action_Result = new();

                        // Call the Delete method from the data access layer.
                        var result = await this._device.Delete(id: id, user_Id_Stamp: user.Id);

                        action_Result.Valid = result;

                        // Log the successful completion of the Delete operation.
                        logger?.LogInformation("Completed Delete operation for device ID: {Id}", id);

                        return action_Result;
                    }
                    else
                    {
                        throw new Exception("Missing User");
                    }
                }
                else
                {
                    throw new Exception("Missing Id parameter");
                }
            }
            catch (Exception ex)
            {
                // Log the exception using the logger.
                logger?.LogError(ex, "An error occurred during the Delete operation for device ID: {Id}", id);
                return new Model.Action_Result { Valid = false, Exception = ex.Message };
            }
        }

        /// <summary>
        /// Find all of the devices based on the account type id
        /// </summary>
        /// <param name="accountTypeId"></param>
        /// <returns></returns>
        public async Task<IList<Model.Device>?> Find_Devices(int? accountTypeId)
        {
            logger?.LogInformation("Starting Find_Devices operation for account type ID: {AccountTypeId}", accountTypeId);
            try
            {
                var devices = new List<Model.Device>();
                if (accountTypeId != null)
                {
                    // Retrieve devices linked to the account type
                    var current_devices = await this._device.By_Account_Type_Id(accountTypeId);
                    if (current_devices != null)
                    {
                        devices.AddRange(current_devices);
                    }
                    var accountType = await this.accountType!.By_Id(accountTypeId);
                    if (accountType != null)
                    {
                        if (accountType?.Processor?.Snap_Pay?.Bolt != null || accountType?.Processor?.Card_Connect?.Bolt != null)
                        {
                            // Configure SnapPay or CardConnect if applicable
                            if (accountType?.Processor?.Snap_Pay?.Bolt != null)
                            {
                                this.device.Configure(new TerminalDeviceLayer.Model.Processor.SnapPay()
                                {
                                    Account_Id = accountType.Processor.Snap_Pay.Account_Id,
                                    API_Authorization = accountType.Processor.Snap_Pay.AuthCode,
                                    API_User_Name = accountType.Processor.Snap_Pay.Api_User,
                                    API_Password = accountType.Processor.Snap_Pay.Api_Password,
                                    Base_URL = accountType.Processor.Snap_Pay.Bolt.Processor,
                                    Merchant_Id = accountType.Processor.Snap_Pay.Merchant_Id
                                });
                            }
                            if (accountType?.Processor?.Card_Connect?.Bolt != null)
                            {
                                this.device.Configure(new TerminalDeviceLayer.Model.Processor.CardConnect()
                                {
                                    Authorization = accountType.Processor.Card_Connect.Bolt.Authorization,
                                    Base_URL = accountType.Processor.Card_Connect.Bolt.Processor,
                                    Merchant_Id = accountType.Processor.Card_Connect.MerchantIdentifier
                                });
                            }
                            // Fetch available terminals
                            var terminals = await this.device.Terminals();

                            if (terminals?.Terminals != null)
                            {
                                var response = new Model.TerminalList.Response() { Terminal = [] };

                                //Add any new terminals
                                foreach (var terminal in terminals.Terminals)
                                {
                                    if (devices.FirstOrDefault(x => x.Hsn == terminal) == null)
                                    {
                                        devices.Add(new Model.Device()
                                        {
                                            Account_Type_Id = accountTypeId,
                                            Hsn = terminal,
                                            Id = null,
                                            Reference_Name = null,
                                            Merchantid = null,
                                            Terminalid = null,
                                            Time_Stamp = null,
                                            User_Id_Stamp = null,
                                        });
                                    }
                                }
                            }
                        }
                    }
                }
                logger?.LogInformation("Successfully retrieved devices for account type ID: {AccountTypeId}", accountTypeId);
                return devices;
            }
            catch (Exception ex)
            {
                // Log the exception using the logger.
                logger?.LogError(ex, "An error occurred during the Find Devices operation");
                return null;
            }
        }

        /// <summary>
        /// Connect to a device 
        /// </summary>
        /// <param name="hsn"></param>
        /// <returns></returns>
        public async Task<Model.Session?> Connect(string? hsn)
        {
            try
            {
                if (hsn != null)
                {
                    //See if the device is configured for the hsn
                    var configured = await this.Configure_Device(hsn);

                    if (configured)
                    {
                        //Connect to the device
                        var session = await this.device.Connect(hsn, true);
                        //Get the result from the connect attempt
                        if (session != null)
                        {
                            logger?.LogInformation("Successfully connect to device: {hsn}", hsn);
                            return new Model.Session()
                            {
                                Expires = session.Expires,
                                SessionKey = session.SessionKey,
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception using the logger.
                logger?.LogError(ex, "An error occurred during the Connect operation");
            }
            return null;
        }

        /// <summary>
        /// Disconnect from the device
        /// </summary>
        /// <param name="device_Disconnect"></param>
        /// <returns></returns>
        public async Task<bool?> Disconnect(Model.Disconnect? device_Disconnect)
        {
            try
            {
                if (device_Disconnect?.Device_Session?.SessionKey != null && device_Disconnect?.HSN != null)
                {
                    if (await this.Configure_Device(device_Disconnect.HSN))
                    {
                        logger?.LogInformation("Successfully disconnected from device: {hsn}", device_Disconnect.HSN);
                        return await this.device.Disconnect(hsn: device_Disconnect.HSN, session_key: device_Disconnect.Device_Session.SessionKey);
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception using the logger.
                logger?.LogError(ex, "An error occurred during the Disconnect operation");
            }
            return false;
        }

        /// <summary>
        /// Ping the device
        /// </summary>
        /// <param name="device_ping"></param>
        /// <returns></returns>
        public async Task<Model.Pinged?> Ping(Model.Ping? device_ping)
        {
            try
            {
                if (device_ping?.Device_Session?.SessionKey != null && device_ping?.HSN != null)
                {
                    if (await this.Configure_Device(device_ping.HSN))
                    {
                        var ping = await this.device.Ping(hsn: device_ping.HSN, session_key: device_ping.Device_Session.SessionKey);
                        //Get the result from the ping
                        if (ping != null)
                        {
                            return new Pinged()
                            {
                                Connected = ping.Connected
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception using the logger.
                logger?.LogError(ex, "An error occurred during the Ping operation");
            }
            return null;
        }

        /// <summary>
        /// Get the device details
        /// </summary>
        /// <param name="hsn"></param>
        /// <returns></returns>
        public async Task<Model.Terminal_Detail?> TerminalDetails(string? hsn)
        {
            try
            {
                if (hsn != null)
                {
                    if (await this.Configure_Device(hsn))
                    {
                        //Get the result from all of the terminals 
                        var terminalDetails = await this.device.Terminal_Details();
                        if (terminalDetails?.Terminal_Details != null)
                        {
                            foreach (var t in terminalDetails.Terminal_Details)
                            {
                                if (t != null)
                                {
                                    //Find the matching terminal
                                    if (t.HSN == hsn)
                                    {
                                        //Return the results from the terminal
                                        return new Terminal_Detail()
                                        {
                                            Connected = t.Connected,
                                            DeviceType = t.Device_Type,
                                            Environment = t.Environment,
                                            HSN = hsn,
                                            Name = t.Name,
                                            DeviceCapabilities = new Capabilities()
                                            {
                                                EMV = t.Device_Capabilities?.EMV,
                                                MSR = t.Device_Capabilities?.MSR,
                                                NFC = t.Device_Capabilities?.NFC,
                                                PinPad = t.Device_Capabilities?.Pin_Pad,
                                                Printer = t.Device_Capabilities?.Printer,
                                                ScreenDimensionX = t.Device_Capabilities?.Screen_Dimension_X,
                                                ScreenDimensionY = t.Device_Capabilities?.Screen_Dimension_Y,
                                                Signature = t.Device_Capabilities?.Signature,
                                            }
                                        };
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception using the logger.
                logger?.LogError(ex, "An error occurred during the Terminal Details operation");
            }
            return null;
        }

        /// <summary>
        /// Display text on the terminal
        /// </summary>
        /// <param name="device_Display"></param>
        /// <returns></returns>
        public async Task<bool?> Display(Model.Display? device_Display)
        {
            try
            {
                if (device_Display?.Device_Session?.SessionKey != null && device_Display?.HSN != null && device_Display?.Text != null)
                {
                    if (await this.Configure_Device(device_Display.HSN))
                    {
                        return await this.device.Display(hsn: device_Display.HSN, text: device_Display.Text, session_key: device_Display.Device_Session.SessionKey);
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception using the logger.
                logger?.LogError(ex, "An error occurred during the Display operation");
            }
            return null;
        }

        /// <summary>
        /// Clear the display
        /// </summary>
        /// <param name="device_Clear_Display"></param>
        /// <returns></returns>
        public async Task<bool?> Clear_Display(Model.Clear_Display? device_Clear_Display)
        {
            try
            {
                if (device_Clear_Display?.Device_Session?.SessionKey != null && device_Clear_Display?.HSN != null)
                {
                    if (await this.Configure_Device(device_Clear_Display.HSN))
                    {
                        return await this.device.Clear_Display(hsn: device_Clear_Display.HSN, session_key: device_Clear_Display.Device_Session.SessionKey);
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception using the logger.
                logger?.LogError(ex, "An error occurred during the Clear Display operation");
            }
            return null;
        }

        /// <summary>
        /// Read a card from the device
        /// </summary>
        /// <param name="device_Read_Card"></param>
        /// <returns></returns>
        public async Task<Model.Card_Read?> Read_Card(Model.Read_Card device_Read_Card)
        {
            try
            {
                if (device_Read_Card.Device_Session?.SessionKey != null && device_Read_Card.HSN != null)
                {
                    if (await this.Configure_Device(device_Read_Card.HSN))
                    {
                        var read = await this.device.Read_Card(new TerminalDeviceLayer.Model.Read_Card.Request()
                        {
                            HSN = device_Read_Card.HSN,
                            Include_PIN = device_Read_Card.IncludePIN,
                            AID = device_Read_Card.AID,
                            Amount = device_Read_Card.Amount,
                            Beep = device_Read_Card.Beep,
                            Confirm_Amount = device_Read_Card.ConfirmAmount,
                            Gzip_Signature = device_Read_Card.GzipSignature,
                            Include_Amount_Display = device_Read_Card.IncludeAmountDisplay,
                            Include_Signature = device_Read_Card.IncludeSignature,
                            Signature_Dimensions = device_Read_Card.SignatureDimensions,
                            Signature_Format = device_Read_Card.SignatureFormat,
                            Signature_Image_Type = device_Read_Card.SignatureImageType,

                        }, session_key: device_Read_Card.Device_Session.SessionKey);
                        //Get the result from the card read
                        if (read != null)
                        {
                            return new Card_Read()
                            {
                                Expiry = read.Expiry,
                                Fee_Amount = read.Fee_Amount,
                                Fee_AuthCode = read.Fee_Authorization_Code,
                                Fee_Format = read.Fee_Format,
                                Fee_Type = read.Fee_Type,
                                Fee_MerchantId = read.Fee_Merchant_Id,
                                Fee_Retref = read.Fee_Retrieval_Reference,
                                Fee_Value = read.Fee_Value,
                                Name = read.Name,
                                Signature = read.Signature,
                                SingleUseToken = read.Single_Use_Token,
                                Token = read.Token
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception using the logger.
                logger?.LogError(ex, "An error occurred during the Read Card operation");
            }
            return null;
        }

        /// <summary>
        /// Read a confirmation from the device
        /// </summary>
        /// <param name="device_Read_Confirmation"></param>
        /// <returns></returns>
        public async Task<Model.Confirmation_Read?> Read_Confirmation(Model.Read_Confirmation? device_Read_Confirmation)
        {
            try
            {
                if (device_Read_Confirmation?.Device_Session?.SessionKey != null && device_Read_Confirmation?.HSN != null &&
                    device_Read_Confirmation.Prompt != null)
                {
                    if (await this.Configure_Device(device_Read_Confirmation.HSN))
                    {
                        var read = await this.device.Read_Confirmation(hsn: device_Read_Confirmation.HSN, prompt: device_Read_Confirmation.Prompt,
                        session_key: device_Read_Confirmation.Device_Session.SessionKey, device_Read_Confirmation.Beep);
                        //Get the result from the confirmation
                        if (read != null)
                        {
                            return new Confirmation_Read()
                            {
                                Confirmed = read.Confirmed
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception using the logger.
                logger?.LogError(ex, "An error occurred during the Read Confirmation operation");
            }
            return null;
        }

        /// <summary>
        /// Read input from the device
        /// </summary>
        /// <param name="device_Read_Input"></param>
        /// <returns></returns>
        public async Task<Model.Input_Read?> Read_Input(Model.Read_Input? device_Read_Input)
        {
            try
            {
                if (device_Read_Input?.Device_Session?.SessionKey != null && device_Read_Input?.HSN != null && device_Read_Input?.Prompt != null)
                {
                    if (await this.Configure_Device(device_Read_Input.HSN))
                    {
                        var read = await this.device.Read_Input(hsn: device_Read_Input.HSN, prompt: device_Read_Input.Prompt,
                        session_key: device_Read_Input.Device_Session.SessionKey, format: device_Read_Input.Format, device_Read_Input.Beep);
                        //Get the result from the read
                        if (read != null)
                        {
                            return new Input_Read()
                            {
                                Input = read.Input
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception using the logger.
                logger?.LogError(ex, "An error occurred during the Read Input operation");
            }
            return null;
        }

        /// <summary>
        /// Read the a credit card manually from the device
        /// </summary>
        /// <param name="device_Read_Manual"></param>
        /// <returns></returns>
        public async Task<Model.Manual_Read?> Read_Manual(Model.Read_Manual device_Read_Manual)
        {
            try
            {
                if (device_Read_Manual.Device_Session?.SessionKey != null && device_Read_Manual.HSN != null)
                {
                    if (await this.Configure_Device(device_Read_Manual.HSN))
                    {
                        var read = await this.device.Read_Manual(new TerminalDeviceLayer.Model.Read_Manual.Request()
                        {
                            HSN = device_Read_Manual.HSN,
                            Amount = device_Read_Manual.Amount,
                            Beep = device_Read_Manual.Beep,
                            Gzip_Signature = device_Read_Manual.GzipSignature,
                            Include_Signature = device_Read_Manual.IncludeSignature,
                            Signature_Dimensions = device_Read_Manual.SignatureDimensions,
                            Signature_Format = device_Read_Manual.SignatureFormat,
                            Signature_Image_Type = device_Read_Manual.SignatureImageType,
                            Include_Expiration_Date = device_Read_Manual.IncludeExpirationDate

                        }, session_key: device_Read_Manual.Device_Session.SessionKey);
                        //Get the result from the read
                        if (read != null)
                        {
                            return new Manual_Read()
                            {
                                Expiry = read.Expiry,
                                Fee_Amount = read.Fee_Amount,
                                Fee_AuthCode = read.Fee_Authorization_Code,
                                Fee_Format = read.Fee_Format,
                                Fee_Type = read.Fee_Type,
                                Fee_MerchantId = read.Fee_Merchant_Id,
                                Fee_Retref = read.Fee_Retrieval_Reference,
                                Fee_Value = read.Fee_Value,
                                Signature = read.Signature,
                                Token = read.Token
                            };
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception using the logger.
                logger?.LogError(ex, "An error occurred during the Read Manual operation");
            }
            return null;
        }

        /// <summary>
        /// Cancel the current action of the device
        /// </summary>
        /// <param name="device_Cancel"></param>
        /// <returns></returns>
        public async Task<bool?> Cancel(Model.Cancel? device_Cancel)
        {
            try
            {
                if (device_Cancel?.Device_Session?.SessionKey != null && device_Cancel?.HSN != null)
                {
                    if (await this.Configure_Device(device_Cancel.HSN))
                    {
                        return await this.device.Cancel(hsn: device_Cancel.HSN, session_key: device_Cancel.Device_Session.SessionKey);
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception using the logger.
                logger?.LogError(ex, "An error occurred during the Cancel operation");
            }
            return null;
        }

        /// <summary>
        /// Configure the device based on the hsn
        /// </summary>
        /// <param name="hsn"></param>
        /// <returns></returns>
        private async Task<bool> Configure_Device(string? hsn)
        {
            try
            {
                if (hsn != null)
                {
                    //Get the device by HSN
                    var device = await this._device.By_HSN(hsn);
                    if (device != null)
                    {
                        //Get the account type configuration
                        var accountType = await this.accountType!.By_Id(device.Account_Type_Id);
                        if (accountType != null)
                        {
                            if (accountType?.Processor?.Snap_Pay?.Bolt != null || accountType?.Processor?.Card_Connect?.Bolt != null)
                            {
                                if (accountType?.Processor?.Snap_Pay?.Bolt != null)
                                {
                                    //Configure for SnapPay
                                    this.device.Configure(new TerminalDeviceLayer.Model.Processor.SnapPay()
                                    {
                                        Account_Id = accountType.Processor.Snap_Pay.Account_Id,
                                        API_Authorization = accountType.Processor.Snap_Pay.AuthCode,
                                        API_User_Name = accountType.Processor.Snap_Pay.Api_User,
                                        API_Password = accountType.Processor.Snap_Pay.Api_Password,
                                        Base_URL = accountType.Processor.Snap_Pay.Bolt.Processor,
                                        Merchant_Id = accountType.Processor.Snap_Pay.Merchant_Id
                                    });
                                    return true;
                                }
                                if (accountType?.Processor?.Card_Connect?.Bolt != null)
                                {
                                    //Configure for CardConnect
                                    this.device.Configure(new TerminalDeviceLayer.Model.Processor.CardConnect()
                                    {
                                        Authorization = accountType.Processor.Card_Connect.Bolt.Authorization,
                                        Base_URL = accountType.Processor.Card_Connect.Bolt.Processor,
                                        Merchant_Id = accountType.Processor.Card_Connect.MerchantIdentifier
                                    });
                                    return true;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception using the logger.
                logger?.LogError(ex, "An error occurred during the Configure Device operation");
            }
            return false;
        }

    }
}
