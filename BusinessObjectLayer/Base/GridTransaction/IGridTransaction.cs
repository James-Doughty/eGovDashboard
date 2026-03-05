namespace BusinessObjectLayer
{
	public partial interface IGridTransaction
	{
		public Task<IList<Model.GridTransaction>> Search(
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
		);
	}
}
