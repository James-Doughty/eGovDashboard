using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography.X509Certificates;

namespace BusinessObjectLayer
{
    [ExcludeFromCodeCoverage]
    public class SmtpClient : ISmtpClient
    {
        private bool disposed;
        private readonly System.Net.Mail.SmtpClient smtpClient;

        public SmtpClient()
        {
            smtpClient = new System.Net.Mail.SmtpClient();
        }

        public SmtpClient(string? host)
        {
            smtpClient = new System.Net.Mail.SmtpClient(host);
        }

        public SmtpClient(string? host, int port)
        {
            smtpClient = new System.Net.Mail.SmtpClient(host, port);
        }

        ~SmtpClient()
        {
            Dispose(false);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    smtpClient?.Dispose();
                }
                disposed = true;
            }
        }

        protected void CheckDisposed()
        {
            if (disposed)
            {
                throw new ObjectDisposedException(nameof(SmtpClient));
            }
        }

        public string? Host
        {
            get
            {
                return smtpClient.Host;
            }
            set
            {
                if (value != null)
                {
                    smtpClient.Host = value;
                }
            }
        }

        public int Port
        {
            get
            {
                return smtpClient.Port;
            }
            set
            {
                smtpClient.Port = value;
            }
        }

        public bool UseDefaultCredentials
        {
            get
            {
                return smtpClient.UseDefaultCredentials;
            }
            set
            {
                smtpClient.UseDefaultCredentials = value;
            }
        }

        public ICredentialsByHost? Credentials
        {
            get
            {
                return smtpClient.Credentials;
            }
            set
            {
                smtpClient.Credentials = value;
            }
        }
        public int Timeout
        {
            get
            {
                return smtpClient.Timeout;
            }
            set
            {
                smtpClient.Timeout = value;
            }
        }

        public ServicePoint ServicePoint
        {
            get
            {
                return smtpClient.ServicePoint;
            }
        }

        public SmtpDeliveryMethod DeliveryMethod
        {
            get
            {
                return smtpClient.DeliveryMethod;
            }
            set
            {
                smtpClient.DeliveryMethod = value;
            }
        }

        public SmtpDeliveryFormat DeliveryFormat
        {
            get
            {
                return smtpClient.DeliveryFormat;
            }
            set
            {
                smtpClient.DeliveryFormat = value;
            }
        }

        public string? PickupDirectoryLocation
        {
            get
            {
                return smtpClient.PickupDirectoryLocation;
            }
            set
            {
                smtpClient.PickupDirectoryLocation = value;
            }
        }

        /// <summary>
        ///    <para>Set to true if we need SSL</para>
        /// </summary>
        public bool EnableSsl
        {
            get
            {
                return smtpClient.EnableSsl;
            }
            set
            {
                smtpClient.EnableSsl = value;
            }
        }

        public X509CertificateCollection ClientCertificates
        {
            get
            {
                return smtpClient.ClientCertificates;
            }
        }

        public string? TargetName
        {
            get { return smtpClient.TargetName; }
            set { smtpClient.TargetName = value; }
        }


        public void Send(string from, string recipients, string? subject, string? body)
        {
            CheckDisposed();
            smtpClient.Send(from, recipients, subject, body);
        }

        public void Send(MailMessage message)
        {
            CheckDisposed();
            smtpClient.Send(message);
        }

        public void SendAsync(string from, string recipients, string? subject, string? body, object? userToken)
        {
            CheckDisposed();
            smtpClient.SendAsync(from, recipients, subject, body, userToken);
        }

        public void SendAsync(MailMessage message, object? userToken)
        {
            CheckDisposed();
            smtpClient.SendAsync(message, userToken);
        }


        public void SendAsyncCancel()
        {
            smtpClient.SendAsyncCancel();
        }


        //************* Task-based async public methods *************************
        public Task SendMailAsync(string from, string recipients, string? subject, string? body)
        {
            return smtpClient.SendMailAsync(from, recipients, subject, body);
        }

        public Task SendMailAsync(MailMessage message)
        {
            return smtpClient.SendMailAsync(message);
        }

        public Task SendMailAsync(string from, string recipients, string? subject, string? body, CancellationToken cancellationToken)
        {
            return smtpClient.SendMailAsync(from, recipients, subject, body, cancellationToken);
        }

        public Task SendMailAsync(MailMessage message, CancellationToken cancellationToken)
        {
            return smtpClient.SendMailAsync(message, cancellationToken);
        }

    }
}