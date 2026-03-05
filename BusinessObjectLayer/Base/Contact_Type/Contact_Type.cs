using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class Contact_Type: IContact_Type
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.IContact_Type _contact_Type;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public Contact_Type(DataAccessLayer.IContact_Type _contact_Type)
		{
			// Assign the local variable with the reference
			this._contact_Type = _contact_Type;
		}

		public async Task<IList<Model.Contact_Type>> List()
		{
			return await this._contact_Type.List();
		}
	}
}
