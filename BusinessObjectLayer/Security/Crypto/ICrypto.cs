
namespace BusinessObjectLayer.Security
{
    public interface ICrypto
    {
        Task<string?> Encrypt(string data);
        Task<string?> Decrypt(Model.Encryption.Crypto encryptedData);
    }
}