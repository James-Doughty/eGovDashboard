namespace BusinessObjectLayer.Security
{
    public interface ITokenGenerator
    {
        string GenerateToken(string accountNumber, string routingNumber);
    }
}