using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using T = Twilio;
using S = Twilio.Rest.Verify.V2.Service;
using Twilio.Rest.Verify.V2;
using Model;
using System.Threading.Channels;
using static Org.BouncyCastle.Crypto.Engines.SM2Engine;

namespace BusinessObjectLayer
{
    public class TwilioClient : ITwilioClient
    {
        public void Init(string username, string password)
        {
            T.TwilioClient.Init(username, password);
        }

        public async Task<S.VerificationResource> Create(string to,
        string channel, string pathServiceSid)
        {
            return await S.VerificationResource.CreateAsync(
                to: to,
                channel: channel,
                pathServiceSid: pathServiceSid
            );
        }
        public async Task<S.VerificationCheckResource> Validate(string to,
                    string code, string pathServiceSid)
        {
            return await S.VerificationCheckResource.CreateAsync(to: to,
                    code: code, pathServiceSid: pathServiceSid);
        }

    }
}
