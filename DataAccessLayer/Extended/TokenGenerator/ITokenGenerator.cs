namespace DataAccessLayer
{
    public interface ITokenGenerator
    {
        string GenerateToken(string accountNumber, string routingNumber);
    }
}