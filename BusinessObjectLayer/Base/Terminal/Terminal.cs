using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class Terminal: ITerminal
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.ITerminal _terminal;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public Terminal(DataAccessLayer.ITerminal _terminal)
		{
			// Assign the local variable with the reference
			this._terminal = _terminal;
		}

		public async Task<Model.Terminal> By_Id(
		int? id
		)
		{
			return await this._terminal.By_Id(
			id:id
			);
		}
		public async Task<IList<Model.Terminal>> By_Merchant_Id(
		int? merchant_Id
		)
		{
			return await this._terminal.By_Merchant_Id(
			merchant_Id:merchant_Id
			);
		}
		public async Task<Model.Terminal> By_TID(
		string? tid
		)
		{
			return await this._terminal.By_TID(
			tid:tid
			);
		}
		public async Task<IList<Model.Terminal>> List()
		{
			return await this._terminal.List();
		}
	}
}
