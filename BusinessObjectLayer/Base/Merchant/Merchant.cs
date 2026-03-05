using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class Merchant: IMerchant
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.IMerchant _merchant;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public Merchant(DataAccessLayer.IMerchant _merchant)
		{
			// Assign the local variable with the reference
			this._merchant = _merchant;
		}

		public async Task<Model.Merchant> By_Id(
		int? id
		)
		{
			return await this._merchant.By_Id(
			id:id
			);
		}
		public async Task<Model.Merchant> By_MID(
		string? mid
		)
		{
			return await this._merchant.By_MID(
			mid:mid
			);
		}
		public async Task<IList<Model.Merchant>> By_User_Id(
		int? user_Id
		)
		{
			return await this._merchant.By_User_Id(
			user_Id:user_Id
			);
		}
		public async Task<IList<Model.Merchant>> List()
		{
			return await this._merchant.List();
		}
	}
}
