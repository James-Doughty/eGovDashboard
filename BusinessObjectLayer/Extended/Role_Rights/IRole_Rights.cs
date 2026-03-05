using Model;

namespace BusinessObjectLayer
{
    public interface IRole_Rights
    {
        Task<Model.Role_Rights_Access> By_Role_Id(int? roleId);
        Task<Model.Action_Result> Save(Model.Role_Rights_Access __data);
    }
}