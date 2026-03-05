namespace BusinessObjectLayer
{
	public partial interface IIotp_Brand
	{
        public Task<Model.Action_Result> Save(
        Model.Iotp_Brand __data
        );
    }
}
