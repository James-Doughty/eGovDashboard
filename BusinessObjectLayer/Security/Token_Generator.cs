using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjectLayer.Security
{
    public class TokenGenerator : ITokenGenerator
    {
        public string GenerateToken(string accountNumber, string routingNumber)
        {
            string combined = $"{routingNumber}:{accountNumber}";
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(combined));
                return Convert.ToHexString(hashBytes); // .NET 5+; or use BitConverter.ToString().Replace("-", "").ToLower()
            }
        }
    }
}
