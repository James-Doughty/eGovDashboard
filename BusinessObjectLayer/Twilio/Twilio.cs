using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace BusinessObjectLayer
{
    public class Twilio(ITwilioClient twilioClient, DataAccessLayer.IConfiguration configuration) : ITwilio
    {
        private readonly  DataAccessLayer.IConfiguration configuration = configuration;
        private readonly ITwilioClient twilioClient = twilioClient;

        /// <summary>
        /// Send a verification code to twilio
        /// </summary>
        /// <param name="to"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<Model.VerificationResource?> SendVerificationCode(string to, string channel)
        {
            try
            {
                // Ensure the phone number starts with a plus sign (+) and a country code (1)
                if (channel == "sms")
                {
                    if (!to.StartsWith("+"))
                    {
                        to = "+1" + to;
                    }
                    else if (to.StartsWith("+") && !to.StartsWith("+1"))
                    {
                        to = "+1" + to[1..];
                    }
                }

                var configuration = await this.configuration.Two_Factor_Authentication();
                if (configuration?.Value != null)
                {
                    var Two_Factor_Authentication = Newtonsoft.Json.JsonConvert.DeserializeObject<Model.Two_Factor_Authentication>(configuration.Value);

                    if (Two_Factor_Authentication?.AuthToken != null && Two_Factor_Authentication?.AccountSID != null
                        && Two_Factor_Authentication?.ServiceSID != null)
                    {
                        twilioClient.Init(Two_Factor_Authentication.AccountSID, Two_Factor_Authentication.AuthToken);

                        var result = await twilioClient.Create(
                            to: to,
                            channel: channel,
                            pathServiceSid: Two_Factor_Authentication.ServiceSID
                            );

                        return new Model.VerificationResource()
                        {
                            AccountSid = result.AccountSid,
                            Amount = result.Amount,
                            Channel = channel,
                            DateCreated = result.DateCreated,
                            DateUpdated = result.DateUpdated,
                            Lookup = result.Lookup,
                            Payee = result.Payee,
                            SendCodeAttempts = result.SendCodeAttempts,
                            ServiceSid = result.ServiceSid,
                            Sid = result.Sid,
                            Sna = result.Sna,
                            Status = result.Status,
                            To = result.To,
                            Url = result.Url.AbsoluteUri,
                            Valid = result.Valid
                        };
                    }
                    else
                    {
                        throw new Exception("2FA not set up");
                    }
                }
                else
                {
                    throw new Exception("2FA not set up");
                }
            }
            catch (Exception ex)
            {
                return new Model.VerificationResource()
                {
                    Valid = false,
                    Status = ex.Message
                };
            }
        }

        /// <summary>
        /// Verify the 2FA
        /// </summary>
        /// <param name="to"></param>
        /// <param name="code"></param>
        /// <param name="sid"></param>
        /// <returns></returns>
        public async Task<Model.VerificationCheckResource> VerifyCode(string to, string code, string sid)
        {
            try
            {
                // Ensure the phone number starts with a plus sign (+) and a country code (1)
                if (!to.Contains("@"))
                {
                    if (!to.StartsWith("+"))
                    {
                        to = "+1" + to;
                    }
                    else if (to.StartsWith("+") && !to.StartsWith("+1"))
                    {
                        to = "+1" + to[1..];
                    }
                }


                var configuration = await this.configuration.Two_Factor_Authentication();
                if (configuration.Value != null)
                {
                    var Two_Factor_Authentication = Newtonsoft.Json.JsonConvert.DeserializeObject<Model.Two_Factor_Authentication>(configuration.Value);

                    if (Two_Factor_Authentication!.AccountSID != null && Two_Factor_Authentication!.AuthToken != null)
                    {
                        twilioClient.Init(Two_Factor_Authentication.AccountSID, Two_Factor_Authentication.AuthToken);

                        var result = await twilioClient.Validate(
                            to: to,
                            code: code,
                            pathServiceSid: sid);

                        return new Model.VerificationCheckResource()
                        {
                            AccountSid = result.AccountSid,
                            Amount = result.Amount,
                            Channel = result.Channel.ToString(),
                            DateCreated = result.DateCreated,
                            DateUpdated = result.DateUpdated,
                            Payee = result.Payee,
                            ServiceSid = result.ServiceSid,
                            Sid = result.Sid,
                            SnaAttemptsErrorCodes = result.SnaAttemptsErrorCodes,
                            Status = result.Status,
                            To = result.To,
                            Valid = result.Valid
                        };
                    }
                }
                return new Model.VerificationCheckResource()
                {
                    Valid = false
                };
            }
            catch
            {
                return new Model.VerificationCheckResource()
                {
                    Valid = false
                };
            }
        }
    }
}