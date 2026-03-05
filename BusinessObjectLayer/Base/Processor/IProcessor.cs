namespace BusinessObjectLayer
{
	public partial interface IProcessor
	{
		public Task<Model.Processor> By_Id(
		int? id
		);
		Task<IList<Model.Processor>> List();
	}
}
