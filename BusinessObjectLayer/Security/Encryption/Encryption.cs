using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjectLayer.Security
{
    public class Encryption : IEncryption
    {
        readonly IOptions<Model.Encryption.Configuration.EncryptionSettings> encryptionSettings;
        readonly IHttpClient httpClient;
        public Encryption(IOptions<Model.Encryption.Configuration.EncryptionSettings> encryptionSettings,
             IHttpClient httpClient)
        {
            this.encryptionSettings = encryptionSettings;
            this.httpClient = httpClient;
        }

        public async Task<string?> Encrypt(string data)
        {
            if (this.encryptionSettings.Value.Encrypted != null && this.encryptionSettings.Value.DecryptService != null)
            {
                if ((bool)this.encryptionSettings.Value.Encrypted)
                {
                    using var content = new StringContent(data, System.Text.Encoding.UTF8, "application/text");
                    HttpResponseMessage response = await this.httpClient.PostAsync(this.encryptionSettings.Value.DecryptService,
                        content);
                    // Check if the response is successful (HTTP status code 2xx)
                    if (response.IsSuccessStatusCode)
                    {
                        // Read the response content as a string
                        return await response.Content.ReadAsStringAsync();
                    }
                }
                else
                {
                    return data;
                }
            }
            return null;
        }

        public async Task<string?> Decrypt(string data)
        {
            if (this.encryptionSettings.Value.Encrypted != null && this.encryptionSettings.Value.DecryptService != null)
            {
                if ((bool)this.encryptionSettings.Value.Encrypted)
                {
                    using var content = new StringContent(data, System.Text.Encoding.UTF8, "application/text");
                    HttpResponseMessage response = await this.httpClient.PostAsync(this.encryptionSettings.Value.DecryptService,
                        content);
                    // Check if the response is successful (HTTP status code 2xx)
                    if (response.IsSuccessStatusCode)
                    {
                        // Read the response content as a string
                        return await response.Content.ReadAsStringAsync();
                    }
                }
                else
                {
                    return data;
                }
            }
            return null;
        }
    }
}
