namespace BusinessObjectLayer
{
    public partial interface IGridTerminal
    {
        Task<IList<Model.GridTerminal>?> Search(
                    Model.GridTerminal_Search gridTerminal_Search
                );
    }
}