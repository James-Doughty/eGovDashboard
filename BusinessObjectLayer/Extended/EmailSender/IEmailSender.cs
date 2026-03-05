namespace BusinessObjectLayer
{
    public interface IEmailSender
    {
        Task<bool> SendEmail(IList<Model.EmailAddress> to, string subject, string body, IList<Model.EmailAddress>? cc = null, int? userId = null);
    }
}