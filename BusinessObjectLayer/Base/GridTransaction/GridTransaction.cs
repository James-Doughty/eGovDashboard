using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class GridTransaction: IGridTransaction
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.IGridTransaction _gridTransaction;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public GridTransaction(DataAccessLayer.IGridTransaction _gridTransaction)
		{
			// Assign the local variable with the reference
			this._gridTransaction = _gridTransaction;
		}

		public async Task<IList<Model.GridTransaction>> Search(
		DateTime? capture_date_start,
		DateTime? capture_date_end,
		string? sort,
		int? page,
		int? pagesize,
		int? user_id,
		string? merchant_filter,
		string? terminal_filter,
		string? data_filter,
		decimal? from_amount,
		decimal? to_amount,
		string? iotp_Transaction_Status_Id,
		int? id
		)
		{
			return await this._gridTransaction.Search(
			capture_date_start:capture_date_start,
			capture_date_end:capture_date_end,
			sort:sort,
			page:page,
			pagesize:pagesize,
			user_id:user_id,
			merchant_filter:merchant_filter,
			terminal_filter:terminal_filter,
			data_filter:data_filter,
			from_amount:from_amount,
			to_amount:to_amount,
			iotp_Transaction_Status_Id:iotp_Transaction_Status_Id,
			id:id
			);
		}
	}
}
