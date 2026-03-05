using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
	public partial class Configuration: IConfiguration
	{
		/// Add a reference to the interface
		private readonly DataAccessLayer.IConfiguration _configuration;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		public Configuration(DataAccessLayer.IConfiguration _configuration)
		{
			// Assign the local variable with the reference
			this._configuration = _configuration;
		}

		public async Task<Model.Configuration> Report_Render()
		{
			return await this._configuration.Report_Render();
		}
		public async Task<Model.Configuration> Report_Viewer()
		{
			return await this._configuration.Report_Viewer();
		}
	}
}
