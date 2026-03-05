namespace BusinessObjectLayer.IotpProcessor
{
    public interface IFile
    {
        void checkDupTransaction_File(string IotpTransId);
        bool storeTransaction_FileIn(string strEnc);
        bool storeTransaction_FileOut(string strEnc, string? IOTPTransId);
        bool storeTransaction_Queue(string IOTPTransId, string strEnc);
    }
}