using Twilio.Rest.Verify.V2.Service;

namespace BusinessObjectLayer
{
    public interface ITwilioClient
    {
        Task<VerificationResource> Create(string to, string channel, string pathServiceSid);
        void Init(string username, string password);
        Task<VerificationCheckResource> Validate(string to, string code, string pathServiceSid);
    }
}