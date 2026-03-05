namespace BusinessObjectLayer
{
    public partial interface IGridMerchantTerminal
    {
        Task<IList<Model.GridMerchantTerminal>?> Search(Model.GridMerchantTerminal_Search gridTransactionResults_Search);
    }
}