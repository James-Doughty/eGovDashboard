
namespace BusinessObjectLayer.Payment_Processor
{
    public interface ICard_Connect
    {
        Task<Model.Credit_Card_Processor.CardPointe.Inquire.Response?> Inquire(string Retrieval_Reference, Model.CardConnect cardConnect);
        Task<Model.Iotp_Processor.Payment_Response> Revenue(Model.Iotp_Processor.Schema.Iotp iotp, Model.Iotp_Processor.Revenue_Split revenue_Split);
        Task<Model.Credit_Card_Processor.CardPointe.Refund.Response?> Refund(decimal? Amount, string Retrieval_Reference, Model.CardConnect cardConnect);
        Task<Model.Credit_Card_Processor.CardPointe.Void.Response?> Void(decimal? Amount, string Retrieval_Reference, Model.CardConnect cardConnect);
    }
}