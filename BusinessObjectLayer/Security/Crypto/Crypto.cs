using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using TerminalDeviceLayer.Model.Session;
using System.Collections.Generic;
using Microsoft.Extensions.Options;

namespace BusinessObjectLayer.Security
{
    public class Crypto : ICrypto
    {
        private static readonly int KeySize = 256; // bits
        private static readonly int BlockSize = 128; // bits

        private readonly DataAccessLayer.IToken token;
        private readonly IMemoryCache cache;
        private readonly IOptions<Model.Encryption.Crypto> crypto;

        public Crypto(DataAccessLayer.IToken token, IMemoryCache cache,
            IOptions<Model.Encryption.Crypto> crypto)
        {
            this.token = token;
            this.cache = cache;
            this.crypto = crypto;
        }

        public async Task<string?> Encrypt(string data)
        {
            Model.Encryption.Crypto crypto = new Model.Encryption.Crypto();
            try
            {
                var today = DateTime.UtcNow.Date;
                var cacheKey = $"crypto-key-{today:yyyy-MM-dd}";

                // Get key from cache or DB if not cached
                if (!cache.TryGetValue(cacheKey, out Model.Token? keyModel))
                {
                    try
                    {
                        keyModel = await token.Current();
                        if (keyModel == null) return null;

                        var expiresAt = today.AddDays(1); // expire at next midnight
                        cache.Set(cacheKey, keyModel, new MemoryCacheEntryOptions
                        {
                            AbsoluteExpiration = expiresAt
                        });
                    }
                    catch
                    {

                    }
                }

                if (keyModel == null)
                {
                    crypto.Key = this.crypto.Value.Key;
                    crypto.Data = this.crypto.Value.Data;
                }
                else
                {
                    if (keyModel.Time_Stamp != null)
                    {
                        crypto.Key = keyModel.Time_Stamp.Value.ToShortDateString();
                    }
                    else
                    {
                        crypto.Key = DateTime.MinValue.ToShortDateString();
                    }
                    crypto.Data = keyModel.Key;
                }

                if (crypto.Data == null)
                {
                    return null;
                }


                using var aes = Aes.Create();
                aes.KeySize = KeySize;
                aes.BlockSize = BlockSize;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using var sha = SHA256.Create();
                aes.Key = sha.ComputeHash(Encoding.UTF8.GetBytes(crypto.Data));
                aes.GenerateIV();
                var iv = aes.IV;

                using var encryptor = aes.CreateEncryptor();
                var plainBytes = Encoding.UTF8.GetBytes(data);
                var cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

                var result = iv.Concat(cipherBytes).ToArray();

                return Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Encryption.Crypto()
                {
                    Key = crypto.Key,
                    Data = Convert.ToBase64String(result)
                });
            }
            catch (Exception ex)
            {
                // Log if needed
                return null;
            }
        }

        public async Task<string?> Decrypt(Model.Encryption.Crypto encryptedData)
        {
            try
            {
                Model.Encryption.Crypto crypto = new Model.Encryption.Crypto();

                if (encryptedData.Key == this.crypto.Value.Key)
                {
                    crypto.Key = this.crypto.Value.Data;
                }
                else
                {
                    DateTime result;
                    if (DateTime.TryParse(encryptedData.Key, out result))
                    {
                        var key = await this.token.By_Date(result);
                        if (key == null) return null;
                        crypto.Key = key.Key;
                    }
                }

                if (encryptedData.Data == null || crypto.Key == null)
                {
                    return null;
                }

                var fullCipher = Convert.FromBase64String(encryptedData.Data);

                using var aes = Aes.Create();
                aes.KeySize = KeySize;
                aes.BlockSize = BlockSize;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using var sha = SHA256.Create();
                aes.Key = sha.ComputeHash(Encoding.UTF8.GetBytes(crypto.Key));

                var iv = fullCipher.Take(16).ToArray();
                var cipherBytes = fullCipher.Skip(16).ToArray();
                aes.IV = iv;

                using var decryptor = aes.CreateDecryptor();
                var plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);

                return Encoding.UTF8.GetString(plainBytes);
            }
            catch (Exception ex)
            {
                // Log if needed
                return null;
            }
        }
    }
}
