namespace BusinessObjectLayer
{
	public partial interface IIotp_Transaction_Comments
	{
		public Task<bool> Delete(
		int? id
		);
		public Task<Model.Action_Result> Save(
		Model.Iotp_Transaction_Comments __data
		);
	}
}
