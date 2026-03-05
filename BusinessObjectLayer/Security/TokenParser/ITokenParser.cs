using Model;

namespace BusinessObjectLayer.Security.JWT
{
    public interface ITokenParser
    {
        Task<Azure_Login> ParseAzure(string token);
    }
}