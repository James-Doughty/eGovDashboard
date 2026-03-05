
namespace BusinessObjectLayer.Invoice_Generator
{
    public interface IReport
    {
        Task<byte[]?> Generate(string Invoice_Number);
    }
}