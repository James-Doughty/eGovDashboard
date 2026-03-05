using Microsoft.Extensions.Options;

namespace BusinessObjectLayer
{
    /// <summary>
    /// Represents the configuration settings and provides methods to retrieve them.
    /// Implements the <see cref="IConfiguration"/> interface.
    /// </summary>
    public partial class Configuration : IConfiguration
    {
        /// <summary>
        /// Retrieves the default service fee configuration asynchronously.
        /// </summary>
        /// <returns>
        /// A <see cref="Task"/> that resolves to a <see cref="Model.Default_Service_Fee"/> object 
        /// if the configuration is found, otherwise returns null.
        /// </returns>
        public async Task<Model.Default_Service_Fee?> Default_Service_Fee()
        {
            // Retrieve the configuration value from the data source
            var configuration = await this._configuration.Default_Service_Fee();

            // Check if the configuration value exists
            if (configuration?.Value == null)
            {
                return null; // Return null if the configuration is missing or empty
            }
            else
            {
                // Deserialize the JSON string into a Default_Service_Fee object and return it
                return Newtonsoft.Json.JsonConvert.DeserializeObject<Model.Default_Service_Fee>(configuration.Value);
            }
        }

        /// <summary>
        /// Retrieves the default service fee configuration asynchronously.
        /// </summary>
        /// <returns>
        /// A <see cref="Task"/> that resolves to a <see cref="Model.Default_Service_Fee"/> object 
        /// if the configuration is found, otherwise returns null.
        /// </returns>
        public async Task<Model.Inactivity_Timeout?> Inactivity_Timeout()
        {
            // Retrieve the configuration value from the data source
            var configuration = await this._configuration.Inactivity_Timeout();

            // Check if the configuration value exists
            if (configuration?.Value == null)
            {
                return null; // Return null if the configuration is missing or empty
            }
            else
            {
                // Deserialize the JSON string into a Default_Service_Fee object and return it
                return new Model.Inactivity_Timeout()
                    {
                        Timeout = int.Parse(configuration.Value)
                    };
            }
        }
    }
}
