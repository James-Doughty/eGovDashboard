namespace BusinessObjectLayer
{
	public partial interface IControl_Page_Access
	{
        Task<Model.Action_Result> Save(Model.Role_Control_Page_Access data);
        Task<Model.Role_Control_Page_Access> By_Role_Id(int? role_Id);
    }
}
