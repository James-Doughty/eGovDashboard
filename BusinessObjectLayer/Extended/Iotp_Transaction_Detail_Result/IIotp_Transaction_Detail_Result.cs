namespace BusinessObjectLayer
{
    public interface IIotp_Transaction_Detail_Result
    {
        Task<Model.Iotp_Transaction_Detail_Result?> By_Id(Model.Iotp_Transaction_Detail_Result_Search iotp_Transaction_Detail_Result_Search);                                                        
    }
}