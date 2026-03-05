namespace BusinessObjectLayer
{
    public partial interface IMerchant
    {
        public Task<Model.Action_Result> Save(
        Model.Merchant __data);

        public Task<IList<Model.Merchant>?> By_User_Id();
        public Task<bool> Delete(Model.Merchant __data);
    }
}