using System.Text.RegularExpressions;

namespace BusinessObjectLayer.Invoice_Generator
{
    public partial class FileGeneration(DataAccessLayer.IInvoice invoice,
            IReport report,
            DataAccessLayer.IConfiguration configuration,
            DataAccessLayer.IInvoice_Generation_Pending invoice_Generation_Pending,
            DataAccessLayer.IInvoices_PDF_Generation invoices) : IFileGeneration
    {
        private readonly DataAccessLayer.IInvoice invoice = invoice;
        private readonly DataAccessLayer.IInvoices_PDF_Generation invoices = invoices;
        private readonly DataAccessLayer.IInvoice_Generation_Pending invoice_Generation_Pending = invoice_Generation_Pending;
        private readonly IReport report = report;
        private readonly DataAccessLayer.IConfiguration configuration = configuration;

        // Method to sanitize a file or directory name
        private static string? Sanitize(string? name)
        {
            if (name != null)
            {
                // Define a regular expression pattern to match invalid characters
                string invalidCharsPattern = string.Join("", Path.GetInvalidFileNameChars());

                // Replace invalid characters with an empty string
                name = Regex.Replace(name, "[" + Regex.Escape(invalidCharsPattern) + "]", "");

                // Remove anything that isn't a space, character, or number
                name = PathFileExpression().Replace(name, "");
            }
            return name;
        }

        // Generate all pending invoices
        public async Task Generate_Invoices()
        {
            //Get the pending invoice
            var pending = await invoice_Generation_Pending.Pending();
            var serviceAccount =  await configuration.Service_Account();

            foreach (var invoice in pending)
            {
                var _invoice = await this.invoice.By_Id(invoice.Invoice_Id);
                if (_invoice != null)
                {
                    if (_invoice.Invoice_Number != null)
                    {
                        await Generate_Invoice(_invoice.Invoice_Number);
                    }
                }
                invoice.Pending = false;
                invoice.Date_Generated = DateTime.Now;
                if (serviceAccount.Value != null)
                {
                    invoice.User_Id_Stamp = int.Parse(serviceAccount.Value);
                }
                await this.invoice_Generation_Pending.Save(invoice);
            }
        }

        /// <summary>
        /// Generate the invoice based on the invoice number
        /// </summary>
        /// <param name="Invoice_Number"></param>
        /// <returns></returns>
        public async Task Generate_Invoice(string Invoice_Number)
        {
            var pdf = await this.report.Generate(Invoice_Number);
            Console.WriteLine($"Generating Invoice {Invoice_Number}");
            if (pdf != null)
            {
                var invoice = await this.invoices.By_Invoice_Number(Invoice_Number);

                if (invoice != null)
                {
                    if (invoice.Invoice_Number != null && invoice.Year != null & invoice.Groupname != null
                    && invoice.Base_Invoice_Path != null && invoice.Month != null)
                    {
                        //Save the file to the destination location
                        var path = (invoice.Base_Invoice_Path + "\\" + invoice.Year + "\\" + invoice.Month + "\\" + Sanitize(invoice.Groupname)).Trim();
                        System.IO.Directory.CreateDirectory(path);
                        System.IO.File.WriteAllBytes($"{path}\\{invoice.Invoice_Number}.pdf", pdf);
                        Console.WriteLine($"Generated Invoice {Invoice_Number}");
                    }
                }
            }
        }

        [GeneratedRegex(@"[^a-zA-Z0-9\s]")]
        private static partial Regex PathFileExpression();
    }
}
