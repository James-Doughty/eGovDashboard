namespace BusinessObjectLayer.UserManagement
{
    public interface IUser_Account
    {
        Task<Model.Action_Result> Save(Model.User_Account user_Account);
        Task<Model.User_Account?> By_Id(Model.User_Account user_Account);
        Task<Model.Action_Result> Reset_Password(Model.Password_Reset user_Account);
        Task<Model.User_Account?> Current();
        Task<Model.Action_Result> Sign_Up(Model.User_Account user_Account);
        Task<Model.Action_Result> Update_Password(string password);
    }
}