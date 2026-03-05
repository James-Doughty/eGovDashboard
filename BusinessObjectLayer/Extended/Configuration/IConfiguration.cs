namespace BusinessObjectLayer
{
	public partial interface IConfiguration
	{
		Task<Model.Default_Service_Fee?> Default_Service_Fee();
		Task<Model.Inactivity_Timeout?> Inactivity_Timeout();

    }
}
