using Model.ACHValidation;

namespace BusinessObjectLayer.ACHValidation
{
    public interface IToken
    {
        Task<Bearer_Token_Response?> GenerateToken();
    }
}