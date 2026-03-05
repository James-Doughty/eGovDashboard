using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class Device: IDevice
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.IDevice _device;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public Device(DataAccessLayer.IDevice _device)
		{
			// Assign the local variable with the reference
			this._device = _device;
		}

		public async Task<IList<Model.Device>> By_Account_Type_Id(
		int? account_Type_Id
		)
		{
			return await this._device.By_Account_Type_Id(
			account_Type_Id:account_Type_Id
			);
		}
		public async Task<Model.Device> By_HSN(
		string? hsn
		)
		{
			return await this._device.By_HSN(
			hsn:hsn
			);
		}
		public async Task<Model.Device> By_Id(
		int? id
		)
		{
			return await this._device.By_Id(
			id:id
			);
		}
		public async Task<IList<Model.Device>> By_Reference_Name(
		string? reference_Name
		)
		{
			return await this._device.By_Reference_Name(
			reference_Name:reference_Name
			);
		}
	}
}
