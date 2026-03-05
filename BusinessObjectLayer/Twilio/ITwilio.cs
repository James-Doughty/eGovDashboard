using Model;

namespace BusinessObjectLayer
{
    public interface ITwilio
    {
        Task<Model.VerificationResource?> SendVerificationCode(string to, string channel);
        Task<Model.VerificationCheckResource> VerifyCode(string to, string code, string sid);
    }
}