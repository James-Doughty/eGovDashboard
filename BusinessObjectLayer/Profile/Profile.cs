using Microsoft.Extensions.Options;
using Model;

namespace BusinessObjectLayer
{
    public partial class Profile : IProfile
    {
        private readonly IOptions<Model.Egov_Configuration> egovConfiguration;
        private readonly IProfile_XML profile_XML;

        // Constructor to inject dependencies
        public Profile(
            IOptions<Model.Egov_Configuration> egovConfiguration,
            IProfile_XML profile_XML
            )
        {
            this.profile_XML = profile_XML;
            this.egovConfiguration = egovConfiguration;
        }

        /// <summary>
        /// Store the profile in eGov
        /// </summary>
        /// <param name="profile_Request"></param>
        /// <returns></returns>
        public async Task<Model.Action_Result?> Store(Model.Profile_Request profile_Request)
        {
            if (egovConfiguration.Value.Type == "XML")
            {
                return await this.profile_XML.ProcessStoreXml(profile_Request);
            }
            else
            {
                return new Action_Result()
                {
                    Valid = false,
                    Exception = null,
                    Message = "Not Implemented",
                    Object = null
                };
            }
        }

        /// <summary>
        /// Unstore the profile
        /// </summary>
        /// <param name="profileId"></param>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<Model.Action_Result?> UnStore(string? profileId, int? accountId)
        {
            if (egovConfiguration.Value.Type == "XML")
            {
                return await this.profile_XML.ProcessUnStoreXml(profileId, accountId);
            }
            else
            {
                return new Action_Result()
                {
                    Valid = false,
                    Exception = null,
                    Message = "Not Implemented",
                    Object = null
                };
            }
        }

        /// <summary>
        /// Make a payment with the profile
        /// </summary>
        /// <param name="profile_Request"></param>
        /// <returns></returns>
        public async Task<Model.Action_Result?> Make_Payment(Model.Profile_Payment_Request profile_Request)
        {
            if (egovConfiguration.Value.Type == "XML")
            {
                return await this.profile_XML.Make_PaymentXml(profile_Request);
            }
            else
            {
                return new Action_Result()
                {
                    Valid = false,
                    Exception = null,
                    Message = "Not Implemented",
                    Object = null
                };
            }
        }
    }
}
