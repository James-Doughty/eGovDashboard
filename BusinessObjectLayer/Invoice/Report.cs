using DataAccessLayer;
using Microsoft.Extensions.Options;
using System.Data;
using System.Net;

namespace BusinessObjectLayer.Invoice_Generator
{
    public class Report(DataAccessLayer.IConfiguration configuration,
        IUser_Reporting_Service reporting_Service,
        IHttpClient httpClient) : IReport
    {
        readonly DataAccessLayer.IConfiguration configuration = configuration;
        readonly IUser_Reporting_Service reporting_Service = reporting_Service;
        readonly IHttpClient httpClient = httpClient;

        /// <summary>
        /// Generate the PDF
        /// </summary>
        /// <param name="InvoiceNumber"></param>
        /// <returns></returns>
        public async Task<byte[]?> Generate(string InvoiceNumber)
        {
            try
            {
                //Get the report server
                var reportServer = await this.configuration.Report_Server_Url();
                //Get the invoice report
                var invoiceReport = await this.configuration.Invoice_Report();
                //
                var serviceAccount = await this.configuration.Service_Account();
                if (serviceAccount.Value != null)
                {
                    var user = await this.reporting_Service.Encryption(int.Parse(serviceAccount.Value));
                    if (reportServer != null && invoiceReport != null)
                    {
                        if (reportServer.Value != null && invoiceReport.Value != null)
                        {
                            var result = await httpClient.GetAsync($"{reportServer.Value}?{invoiceReport.Value}&rs:Format=PDF&InvoiceNumber={InvoiceNumber}&UserName={user.Encryptedvalue}");
                            if (result != null)
                            {
                                if (result.StatusCode == HttpStatusCode.OK)
                                {
                                    System.IO.Stream stream = result.Content.ReadAsStream();
                                    stream.Position = 0;
                                    MemoryStream memoryStream = new();
                                    stream.CopyTo(memoryStream);
                                    return memoryStream.ToArray();
                                }
                            }
                        }
                    }
                }
                return null;
            }
            catch
            {
                throw;
            }
        }
    }
}
