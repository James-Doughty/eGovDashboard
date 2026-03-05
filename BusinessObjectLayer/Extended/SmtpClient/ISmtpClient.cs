using System.Net;
using System.Net.Mail;
using System.Security.Cryptography.X509Certificates;

namespace BusinessObjectLayer
{
    public interface ISmtpClient : IDisposable
    {
        X509CertificateCollection ClientCertificates { get; }
        ICredentialsByHost? Credentials { get; set; }
        SmtpDeliveryFormat DeliveryFormat { get; set; }
        SmtpDeliveryMethod DeliveryMethod { get; set; }
        bool EnableSsl { get; set; }
        string? Host { get; set; }
        string? PickupDirectoryLocation { get; set; }
        int Port { get; set; }
        ServicePoint ServicePoint { get; }
        string? TargetName { get; set; }
        int Timeout { get; set; }
        bool UseDefaultCredentials { get; set; }

        new void Dispose();
        void Send(MailMessage message);
        void Send(string from, string recipients, string? subject, string? body);
        void SendAsync(MailMessage message, object? userToken);
        void SendAsync(string from, string recipients, string? subject, string? body, object? userToken);
        void SendAsyncCancel();
        Task SendMailAsync(MailMessage message);
        Task SendMailAsync(MailMessage message, CancellationToken cancellationToken);
        Task SendMailAsync(string from, string recipients, string? subject, string? body);
        Task SendMailAsync(string from, string recipients, string? subject, string? body, CancellationToken cancellationToken);
    }
}