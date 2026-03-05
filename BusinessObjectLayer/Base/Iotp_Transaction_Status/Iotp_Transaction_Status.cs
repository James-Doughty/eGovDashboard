using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class Iotp_Transaction_Status: IIotp_Transaction_Status
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.IIotp_Transaction_Status _iotp_Transaction_Status;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public Iotp_Transaction_Status(DataAccessLayer.IIotp_Transaction_Status _iotp_Transaction_Status)
		{
			// Assign the local variable with the reference
			this._iotp_Transaction_Status = _iotp_Transaction_Status;
		}

		public async Task<Model.Iotp_Transaction_Status> By_Id(
		int? id
		)
		{
			return await this._iotp_Transaction_Status.By_Id(
			id:id
			);
		}
		public async Task<IList<Model.Iotp_Transaction_Status>> List()
		{
			return await this._iotp_Transaction_Status.List();
		}
	}
}
