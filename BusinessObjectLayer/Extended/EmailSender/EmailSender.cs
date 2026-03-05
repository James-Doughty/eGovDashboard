using BusinessObjectLayer.Security;
using Microsoft.Extensions.Logging;
using MimeKit;

namespace BusinessObjectLayer
{
    public class EmailSender(
        DataAccessLayer.IConfiguration configuration,
        MailKit.Net.Smtp.ISmtpClient smtpClient,
        DataAccessLayer.IApplication_Email_Sent applicationEmailSent,
        IUserToken userToken,
        ILogger<EmailSender> logger) : IEmailSender
    {
        // Declare and initialize readonly fields for dependencies
        private readonly DataAccessLayer.IConfiguration _configuration = configuration;
        private readonly MailKit.Net.Smtp.ISmtpClient _smtpClient = smtpClient;
        private readonly DataAccessLayer.IApplication_Email_Sent _applicationEmailSent = applicationEmailSent;
        private readonly IUserToken _userToken = userToken;
        private readonly ILogger<EmailSender> _logger = logger;

        // Method to send email with added error handling and logging
        public async Task<bool> SendEmail(IList<Model.EmailAddress> to, string subject, string body, IList<Model.EmailAddress>? cc = null, int? userId = null)
        {
            try
            {
                // Retrieve email configuration
                var configuration = await _configuration.Email();
                if (configuration?.Value != null)
                {
                    var _to = "";
                    var emailConfiguration = Newtonsoft.Json.JsonConvert.DeserializeObject<Model.EmailConfiguration>(configuration.Value);

                    if (emailConfiguration?.From != null)
                    {
                        // Retrieve user ID if not provided
                        if (userId == null)
                        {
                            var user = await _userToken.GetUser();
                            userId = user?.Id;
                        }

                        // Configure SMTP client
                        _smtpClient.Connect(emailConfiguration.SmtpServer, emailConfiguration.Port);

                        // If in test mode, adjust headers and recipients
                        if (emailConfiguration.Test)
                        {
                            var header = "To:";
                            foreach (var email in to)
                            {
                                if (!string.IsNullOrEmpty(email.Name))
                                {
                                    header += $"{email.Name} ({email.Email});";
                                }
                                else
                                {
                                    header += $"{email.Email};";
                                }
                            }
                            header = header.TrimEnd(';');

                            if (cc != null)
                            {
                                header += "<br />CC:";
                                foreach (var email in cc)
                                {
                                    if (!string.IsNullOrEmpty(email.Name))
                                    {
                                        header += $"{email.Name} ({email.Email})";
                                    }
                                    else
                                    {
                                        header += email.Email;
                                    }
                                }
                            }
                            header = header.TrimEnd(';');

                            header += "<br /><br />";
                            body = header + body;
                            to.Clear();
                            to.Add(new Model.EmailAddress() { Email = emailConfiguration.TestDestination });
                            cc?.Clear();
                        }

                        // Create the email message
                        var message = new MimeMessage();
                        message.From.Add(new MailboxAddress("", emailConfiguration.From));

                        foreach (var item in to)
                        {
                            message.To.Add(new MailboxAddress(item.Name, item.Email));
                            _to += $"{item.Email};";
                        }

                        if (cc != null)
                        {
                            foreach (var item in cc)
                            {
                                message.Cc.Add(new MailboxAddress(item.Name, item.Email));
                                _to += $"{item.Email};";
                            }
                        }

                        message.Subject = subject;

                        var bodyBuilder = new BodyBuilder
                        {
                            HtmlBody = body
                        };
                        message.Body = bodyBuilder.ToMessageBody();

                        // Save the sent email in the application's records
                        await _applicationEmailSent.Save(__data: new Model.Application_Email_Sent()
                        {
                            From = emailConfiguration.From,
                            Message = body,
                            Subject = subject,
                            To = _to.TrimEnd(';'),
                            User_Id_Stamp = userId,
                            Time_Stamp = DateTime.Now
                        });

                        // Send the email
                        await _smtpClient.SendAsync(message);

                        return true;
                    }
                    else
                    {
                        _logger.LogError("Email configuration is missing 'From' address.");
                        throw new Exception("Email not configured");
                    }
                }
                else
                {
                    _logger.LogError("Email configuration value is null.");
                    throw new Exception("Email not configured");
                }
            }
            catch (Exception ex)
            {
                // Log the exception
                _logger.LogError(ex, "An error occurred while sending an email.");
                throw;
            }
        }
    }
}
