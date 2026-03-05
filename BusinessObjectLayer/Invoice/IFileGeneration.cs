
namespace BusinessObjectLayer.Invoice_Generator
{
    public interface IFileGeneration
    {
        Task Generate_Invoice(string Invoice_Number);
        Task Generate_Invoices();
    }
}