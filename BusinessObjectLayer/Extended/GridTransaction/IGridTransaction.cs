namespace BusinessObjectLayer
{
    public partial interface IGridTransaction
    {
        Task<IList<Model.GridTransaction>?> Search(
            Model.GridTransaction_Search gridTransactionResults_Search
        );
    }
}