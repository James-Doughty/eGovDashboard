using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class Account_Type: IAccount_Type
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.IAccount_Type _account_Type;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public Account_Type(DataAccessLayer.IAccount_Type _account_Type)
		{
			// Assign the local variable with the reference
			this._account_Type = _account_Type;
		}

		public async Task<Model.Account_Type> By_Id(
		int? id
		)
		{
			return await this._account_Type.By_Id(
			id:id
			);
		}
		public async Task<IList<Model.Account_Type>> List(
		bool? onlyActive
		)
		{
			return await this._account_Type.List(
			onlyActive:onlyActive
			);
		}
	}
}
