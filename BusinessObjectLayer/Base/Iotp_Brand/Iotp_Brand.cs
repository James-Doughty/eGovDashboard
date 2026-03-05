using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class Iotp_Brand: IIotp_Brand
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.IIotp_Brand _iotp_Brand;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public Iotp_Brand(DataAccessLayer.IIotp_Brand _iotp_Brand)
		{
			// Assign the local variable with the reference
			this._iotp_Brand = _iotp_Brand;
		}

		public async Task<Model.Iotp_Brand> By_Id(
		int? id
		)
		{
			return await this._iotp_Brand.By_Id(
			id:id
			);
		}
		public async Task<bool> Delete(
		int? id,
		int? user_Id_Stamp
		)
		{
			return await this._iotp_Brand.Delete(
			id:id,
			user_Id_Stamp:user_Id_Stamp
			);
		}
		public async Task<IList<Model.Iotp_Brand>> List()
		{
			return await this._iotp_Brand.List();
		}
	}
}
