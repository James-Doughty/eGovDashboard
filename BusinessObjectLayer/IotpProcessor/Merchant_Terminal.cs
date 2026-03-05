using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Xml.Linq;
using System.Xml.XPath;

namespace BusinessObjectLayer.IotpProcessor
{
    public class Merchant_Terminal : IMerchant_Terminal
    {
        private readonly IOptions<Model.Iotp_Processor.Configuration.PathSettings> paths;

        public Merchant_Terminal(IOptions<Model.Iotp_Processor.Configuration.PathSettings> paths)
        {
            this.paths = paths;
        }

        public IList<Model.Iotp_Processor.Merchant> Load()
        {
            string? filePath = this.paths.Value?.MerchantTerminal;

            if (string.IsNullOrWhiteSpace(filePath) || !System.IO.File.Exists(filePath))
            {
                return new List<Model.Iotp_Processor.Merchant>();
            }

            try
            {
                string extension = Path.GetExtension(filePath);

                switch (extension.ToLowerInvariant())
                {
                    case ".xml":
                        return Parse_MerchantTerminal_XML(filePath);

                    case ".json":
                        using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                        {
                            return JsonSerializer.Deserialize<IList<Model.Iotp_Processor.Merchant>>(stream,
                                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Model.Iotp_Processor.Merchant>();
                        }

                    default:
                        return new List<Model.Iotp_Processor.Merchant>();
                }
            }
            catch (Exception ex)
            {
                // Optional: log the error or rethrow
                Console.Error.WriteLine($"Error loading merchant terminal file: {ex.Message}");
                return new List<Model.Iotp_Processor.Merchant>();
            }
        }

        private IList<Model.Iotp_Processor.Merchant> Parse_MerchantTerminal_XML(string file)
        {
            var merchants = new List<Model.Iotp_Processor.Merchant>();

            using (var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            {
                XDocument xDocument = XDocument.Load(stream);

                foreach (var merchant_Node in xDocument.XPathSelectElements("//merchant"))
                {
                    string? merchantId = merchant_Node.Attribute("mid")?.Value;
                    if (string.IsNullOrWhiteSpace(merchantId)) continue;

                    var merchant = merchants.FirstOrDefault(m => m.Merchant_Id == merchantId);
                    if (merchant == null)
                    {
                        merchant = new Model.Iotp_Processor.Merchant
                        {
                            Merchant_Id = merchantId,
                            Merchant_Name = merchant_Node.Attribute("name")?.Value
                        };
                        merchants.Add(merchant);
                    }

                    foreach (var terminal_Node in merchant_Node.XPathSelectElements("terminal"))
                    {
                        var terminal = new Model.Iotp_Processor.Terminal
                        {
                            Terminal_Id = terminal_Node.Attribute("tid")?.Value,
                            Terminal_Name = terminal_Node.Attribute("name")?.Value,
                            Account_Type = int.TryParse(terminal_Node.Attribute("accttype")?.Value, out int acctType) ? acctType : 0,
                            Lock_Credit_Card = bool.TryParse(terminal_Node.Attribute("lock_cc")?.Value, out bool lockCC) && lockCC,
                            Lock_ACH = bool.TryParse(terminal_Node.Attribute("lock_ach")?.Value, out bool lockACH) && lockACH,
                            Service_Fee = bool.TryParse(terminal_Node.Attribute("servicefee")?.Value, out bool serviceFee) && serviceFee
                        };

                        merchant.Terminals.Add(terminal);
                    }
                }
            }

            return merchants;
        }
    }
}
