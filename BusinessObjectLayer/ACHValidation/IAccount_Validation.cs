using Model.ACHValidation;

namespace BusinessObjectLayer.ACHValidation
{
    public interface IAccount_Validation
    {
        Task<Account_Validation_Response> Validate(string Account_Number, string Routing_Number);
    }
}