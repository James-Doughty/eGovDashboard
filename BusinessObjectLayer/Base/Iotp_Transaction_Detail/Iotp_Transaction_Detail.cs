using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class Iotp_Transaction_Detail: IIotp_Transaction_Detail
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.IIotp_Transaction_Detail _iotp_Transaction_Detail;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public Iotp_Transaction_Detail(DataAccessLayer.IIotp_Transaction_Detail _iotp_Transaction_Detail)
		{
			// Assign the local variable with the reference
			this._iotp_Transaction_Detail = _iotp_Transaction_Detail;
		}

		public async Task<Model.Iotp_Transaction_Detail> By_Id(
		int? user_id,
		int? iotp_Transaction_Id
		)
		{
			return await this._iotp_Transaction_Detail.By_Id(
			user_id:user_id,
			iotp_Transaction_Id:iotp_Transaction_Id
			);
		}
	}
}
