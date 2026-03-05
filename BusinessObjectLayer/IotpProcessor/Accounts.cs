using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BusinessObjectLayer.IotpProcessor
{
    public class Accounts : IAccounts
    {
        private readonly IOptions<Model.Iotp_Processor.Configuration.PathSettings> paths;

        public Accounts(IOptions<Model.Iotp_Processor.Configuration.PathSettings> paths)
        {
            this.paths = paths;
        }

        public IList<Model.Account_Type> Load()
        {
            string? filePath = this.paths.Value?.MerchantTerminal;

            if (string.IsNullOrWhiteSpace(filePath) || !System.IO.File.Exists(filePath))
            {
                return new List<Model.Account_Type>();
            }

            try
            {
                using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                {
                    return JsonSerializer.Deserialize<IList<Model.Account_Type>>(stream,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Model.Account_Type>();
                }
            }
            catch (Exception ex)
            {
                // Optional: log the error or rethrow
                Console.Error.WriteLine($"Error loading merchant terminal file: {ex.Message}");
                return new List<Model.Account_Type>();
            }
        }

    }
}
