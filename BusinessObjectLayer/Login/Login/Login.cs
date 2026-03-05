using Microsoft.AspNetCore.Http;
using Model.UserInstance;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjectLayer.Login
{
    public class Login : ILogin
    {
        private readonly IForms forms; // Declaring a private field to store the IForms dependency
        private readonly IAzure azure; // Declaring a private field to store the IAzure dependency
        private readonly IGoogle google; // Declaring a private field to store the IGoogle dependency

        public Login(IForms forms, IAzure azure, IGoogle google)
        {
            this.forms = forms; // Initializing the forms field with the provided IForms dependency
            this.azure = azure; // Initializing the azure field with the provided IAzure dependency
            this.google = google; // Initializing the google field with the provided IGoogle dependency
        }

        public async Task<Model.UserToken> ValidateForms(Model.Forms_Login login)
        {
            return await this.forms.Validate(login: login); // Calling the Validate method of the forms dependency and returning the result
        }

        public async Task<Model.UserToken> ValidateAzure()
        {
            return await this.azure.Validate(); // Calling the Validate method of the azure dependency and returning the result
        }

        public async Task<Model.UserToken> ValidateGoogle(Model.Google_Login login)
        {
            return await this.google.Validate(login: login); // Calling the Validate method of the google dependency and returning the result
        }
    }
}
