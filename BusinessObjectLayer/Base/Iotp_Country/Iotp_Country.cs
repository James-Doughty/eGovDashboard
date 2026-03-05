using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class Iotp_Country: IIotp_Country
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.IIotp_Country _iotp_Country;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public Iotp_Country(DataAccessLayer.IIotp_Country _iotp_Country)
		{
			// Assign the local variable with the reference
			this._iotp_Country = _iotp_Country;
		}

		public async Task<Model.Iotp_Country> By_Id(
		int? id
		)
		{
			return await this._iotp_Country.By_Id(
			id:id
			);
		}
		public async Task<IList<Model.Iotp_Country>> List()
		{
			return await this._iotp_Country.List();
		}
	}
}
