using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System.Configuration;

namespace BusinessObjectLayer.Security.JWT
{
    public class Azure_OpenId : IAzure_OpenId
    {
        private readonly IConfigurationManager<OpenIdConnectConfiguration> configurationManager;

        public Azure_OpenId(
            IConfigurationManager<OpenIdConnectConfiguration> configurationManager)
        {
            //this.configuration = configuration;
            this.configurationManager = configurationManager;
        }

        public async Task<OpenIdConnectConfiguration> Create()
        {
            return await configurationManager.GetConfigurationAsync(new CancellationToken()); 
        }

        public JwtSecurityTokenHandler JwtSecurityTokenHandler()
        {
            return new JwtSecurityTokenHandler();
        }
    }
}
