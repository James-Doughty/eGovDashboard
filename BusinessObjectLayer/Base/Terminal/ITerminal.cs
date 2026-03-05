namespace BusinessObjectLayer
{
	public partial interface ITerminal
	{
		public Task<Model.Terminal> By_Id(
		int? id
		);
		public Task<IList<Model.Terminal>> By_Merchant_Id(
		int? merchant_Id
		);
		public Task<Model.Terminal> By_TID(
		string? tid
		);
		Task<IList<Model.Terminal>> List();
	}
}
