namespace BusinessObjectLayer
{
    public partial interface IRole
    {
        public Task<IList<Model.Role>?> By_User_Id();
    }
}