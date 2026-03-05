namespace BusinessObjectLayer
{
	public partial interface IConfiguration
	{
		Task<Model.Configuration> Report_Render();
		Task<Model.Configuration> Report_Viewer();
	}
}
