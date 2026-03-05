using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class Processor: IProcessor
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.IProcessor _processor;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public Processor(DataAccessLayer.IProcessor _processor)
		{
			// Assign the local variable with the reference
			this._processor = _processor;
		}

		public async Task<Model.Processor> By_Id(
		int? id
		)
		{
			return await this._processor.By_Id(
			id:id
			);
		}
		public async Task<IList<Model.Processor>> List()
		{
			return await this._processor.List();
		}
	}
}
