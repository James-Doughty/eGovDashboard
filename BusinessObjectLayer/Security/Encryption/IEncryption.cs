
namespace BusinessObjectLayer.Security
{
    public interface IEncryption
    {
        Task<string?> Decrypt(string data);
        Task<string?> Encrypt(string data);
    }
}