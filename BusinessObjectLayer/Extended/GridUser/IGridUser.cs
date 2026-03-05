using Model;

namespace BusinessObjectLayer
{
    public partial interface IGridUser
    {
        Task<IList<Model.GridUser>?> Search(Model.GridUser_Search gridUser_Search);
    }
}