using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net.Mail;

namespace BusinessObjectLayer.Invoice_Generator
{
    public class EmailGeneration(
        DataAccessLayer.IInvoice invoice,
        IReport report,
        IOptions<Model.Invoice_Generator.AppSettings> appSettings,
        ISmtpClient client,
        DataAccessLayer.IConfiguration configuration,
        DataAccessLayer.IInvoice_Email_Pending invoice_Email_Pending,
        DataAccessLayer.IInvoice_Group invoice_Group,
        ILogger<EmailGeneration> logger
    ) : IEmailGeneration
    {
        /// <summary>
        /// Email any pending invoice
        /// </summary>
        /// <returns></returns>
        public async Task Email_Invoices()
        {
            logger.LogInformation("Starting pending invoice email process...");
            var pending = await invoice_Email_Pending.Pending();
            logger.LogInformation("Found {Count} pending invoices.", pending.Count);

            var serviceAccount = await configuration.Service_Account();
            var fromEmail = await configuration.Invoicing_From_Email_Address();
            var smtpServer = await configuration.Smtp_Server();
            // Use these cached values in the loop

            foreach (var invoiceItem in pending)
            {
                logger.LogInformation("Processing Invoice_Email_Pending ID: {InvoiceEmailPendingId}, InvoiceId: {InvoiceId}", invoiceItem.Id, invoiceItem.Invoice_Id);
                await ProcessInvoiceAsync(invoiceItem, serviceAccount, fromEmail, smtpServer);
            }

            logger.LogInformation("Completed processing all pending invoices.");
        }

        // Process a single invoice
        private async Task ProcessInvoiceAsync(Model.Invoice_Email_Pending invoiceItem, Model.Configuration serviceAccount, Model.Configuration fromEmail, Model.Configuration smtpServer)
        {
            var _invoice = await invoice.By_Id(invoiceItem.Invoice_Id);
            var sent = false;
            if (_invoice != null)
            {
                logger.LogInformation("Loaded invoice {InvoiceId}.", _invoice.Id);

                if (_invoice.Invoice_Number != null && _invoice.Invoice_Group_Id != null)
                {
                    var invoice_group = await invoice_Group.By_Id(_invoice.Invoice_Group_Id);
                    if (invoice_group != null)
                    {
                        logger.LogInformation("Loaded invoice group {InvoiceGroupId}.", invoice_group.Id);

                        if (invoice_group.Email_Address != null && invoiceItem.Subject != null && invoiceItem.Message != null && fromEmail.Value != null && smtpServer.Value != null)
                        {
                            var pdf = await report.Generate(_invoice.Invoice_Number);
                            if (pdf != null)
                            {
                                logger.LogInformation("Attempting to send email for Invoice {InvoiceId} to {EmailAddress}.", _invoice.Id, invoice_group.Email_Address);
                                sent = await SendEmailWithAttachment(invoice_group.Email_Address, invoiceItem.Subject, invoiceItem.Message, pdf, $"{_invoice.Invoice_Number}.pdf", fromEmail.Value, smtpServer.Value);
                            }
                            else
                            {
                                logger.LogError(
                                    "Missing data for sending email. InvoiceId: {InvoiceId}, EmailAddress: {EmailAddress}, Subject: {Subject}, MessagePresent: {MessagePresent}",
                                    _invoice.Id,
                                    invoice_group.Email_Address,
                                    invoiceItem.Subject,
                                    !string.IsNullOrEmpty(invoiceItem.Message)
                                );
                            }
                        }
                        else
                        {
                            logger.LogError("Invoice Group with ID {InvoiceGroupId} not found for Invoice ID {InvoiceId}.", _invoice.Invoice_Group_Id, _invoice.Id);
                        }
                    }
                    else
                    {
                        logger.LogError("Invoice Group with ID {InvoiceGroupId} not found for Invoice ID {InvoiceId}.", _invoice.Invoice_Group_Id, _invoice.Id);
                    }
                }
                else
                {
                    logger.LogError("Invoice with ID {InvoiceId} is missing Invoice_Number or Invoice_Group_Id.", invoiceItem.Invoice_Id);
                }
            }
            else
            {
                logger.LogError("Invoice with ID {InvoiceId} not found.", invoiceItem.Invoice_Id);
            }
            invoiceItem.Sent = sent;
            invoiceItem.Date_Sent = DateTime.UtcNow;
            if (serviceAccount.Value != null && int.TryParse(serviceAccount.Value, out var userId))
            {
                invoiceItem.User_Id_Stamp = userId;
            }
            await invoice_Email_Pending.Save(invoiceItem);

            logger.LogInformation("Invoice_Email_Pending ID: {InvoiceEmailPendingId} processed. Sent: {Sent}", invoiceItem.Id, sent);
        }

        // Method to send an email with an attachment
        private async Task<bool> SendEmailWithAttachment(string recipientEmail, string subject, string body, byte[] attachmentData, string attachmentFileName, string senderEmail, string smtpServer)
        {
            try
            {
                if (appSettings.Value.Test_Mode && appSettings.Value.Test_Email_Destination != null)
                {
                    logger.LogInformation("Test mode enabled. Overriding recipient email to {TestEmail}.", appSettings.Value.Test_Email_Destination);
                    recipientEmail = appSettings.Value.Test_Email_Destination;
                }

                if (!MailAddress.TryCreate(recipientEmail, out _) || !MailAddress.TryCreate(senderEmail, out _))
                {
                    logger.LogError("Invalid email address. Sender: {Sender}, Recipient: {Recipient}", senderEmail, recipientEmail);
                    return false;
                }
                if (attachmentData == null || attachmentData.Length == 0)
                {
                    logger.LogError("Attachment data is missing or empty for {Recipient}", recipientEmail);
                    return false;
                }
                using var message = new MailMessage(senderEmail, recipientEmail, subject, body);
                using var attachment = new Attachment(new MemoryStream(attachmentData), attachmentFileName);
                message.Attachments.Add(attachment);
                client.Host = smtpServer;
                // Set other SMTP properties as needed
                await client.SendMailAsync(message);

                logger.LogInformation("Email sent to {Recipient}", recipientEmail);

                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to send email");
                return false;
            }
        }
    }
}
