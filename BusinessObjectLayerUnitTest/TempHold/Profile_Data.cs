using DataAccessLayer;

namespace BusinessObjectLayer
{
    public class Profile_Data : IProfile_Data
    {
        private readonly DataAccessLayer.IIotp_Customer iotp_Customer;
        private readonly DataAccessLayer.IIotp_Country iotp_Country;
        private readonly IIotp_Trans_Id_Generation iotp_Trans_Id_Generation;
        private readonly DataAccessLayer.IIotp_Transaction_Detail_Card iotp_Card;
        private readonly DataAccessLayer.IMerchant merchant;
        private readonly DataAccessLayer.IIotp_Profile profile;
        private readonly BusinessObjectLayer.IProfile_Details profile_Details;
        private readonly DataAccessLayer.IIotp_Transaction_Detail iotp_Transaction_Detail;
        private readonly DataAccessLayer.IIotp_Transaction iotp_Transaction;
        private readonly BusinessObjectLayer.IConfiguration configuration;

        Profile_Data(
            /*DataAccessLayer.IIotp_Customer iotp_Customer,
            DataAccessLayer.IIotp_Country iotp_Country,
            DataAccessLayer.IIotp_Transaction_Detail_Card iotp_Card,
            DataAccessLayer.IMerchant merchant,
            DataAccessLayer.IIotp_Profile profile,
            BusinessObjectLayer.IProfile_Details profile_Details,
            DataAccessLayer.IIotp_Transaction_Detail iotp_Transaction_Detail,
            DataAccessLayer.IIotp_Transaction iotp_Transaction,
            BusinessObjectLayer.IConfiguration configuration,
            IIotp_Trans_Id_Generation iotp_Trans_Id_Generation*/)
        {
            this.iotp_Customer = iotp_Customer;
            this.iotp_Country = iotp_Country;
            this.iotp_Trans_Id_Generation = iotp_Trans_Id_Generation;
            this.iotp_Card = iotp_Card;
            this.merchant = merchant;
            this.profile = profile;
            this.profile_Details = profile_Details;
            this.iotp_Transaction_Detail = iotp_Transaction_Detail;
            this.iotp_Transaction = iotp_Transaction;
            this.configuration = configuration;
        }

        // Retrieve customer information based on the provided parameters
        public async Task<Model.Iotp_Customer> Get_Customer(string? iotp_Trans_Id, string? profile_Id, int? account_Id)
        {
            // Initialize a new instance of the Iotp_Customer model
            Model.Iotp_Customer customer = new();

            // Declare a temporary variable to hold customer information fetched from the database
            Model.Iotp_Customer _customer = new();

            // Check if IOTP transaction ID is provided
            if (iotp_Trans_Id != null)
            {
                // If provided, retrieve customer by IOTP transaction ID
                _customer = await this.iotp_Customer.By_Iotp_Trans_Id(iotp_Trans_Id);
            }
            // If IOTP transaction ID is not provided but profile ID is provided
            else if (profile_Id != null)
            {
                // Retrieve customer by profile ID and account ID
                _customer = await this.iotp_Customer.By_Profile_Id_Account_Id(profile_Id, account_Id);
            }

            // Check if customer information is fetched successfully
            if (_customer != null)
            {
                // Populate the customer object with fetched information
                customer.Id = _customer.Id;
                customer.Address_1 = _customer.Address_1;
                customer.Address_2 = _customer.Address_2;
                customer.Address_3 = _customer.Address_3;
                customer.Suffix = _customer.Suffix;
                customer.First_Name = _customer.First_Name;
                customer.City = _customer.City;
                customer.Company = _customer.Company;
                customer.Email = _customer.Email;
                customer.Iotp_Country_Id = _customer.Iotp_Country_Id;
                customer.Last_Name = _customer.Last_Name;
                customer.Middle_Name = _customer.Middle_Name;
                customer.Phone = _customer.Phone;
                customer.Prefix = _customer.Prefix;
                customer.State = _customer.State;
                customer.Zip = _customer.Zip;

                // If the customer has a country ID, retrieve the corresponding country code
                if (customer.Iotp_Country_Id != null)
                {
                    var country = await this.iotp_Country.By_Id(customer.Iotp_Country_Id);
                    if (country != null)
                    {
                        customer.Country = country.Alpha2code;
                    }
                }

                // If the country code is empty, set it to "US" by default
                if (customer.Country == "")
                {
                    customer.Country = "US";
                }
            }

            // Return the populated customer object
            return customer;
        }


        public async Task<string?> CreateProfileIotpTransId(string? IOTPTransId, string? profile_Id, int? user_Id_Stamp)
        {
            var iotp_Trans_Id_Generation = await this.iotp_Trans_Id_Generation.Profile(iotptrans_Id: IOTPTransId, profile_Id: profile_Id, user_Id_Stamp: user_Id_Stamp);
            return iotp_Trans_Id_Generation.Iotptrans_Id;
        }

        public async Task<string?> CreateProfilePaymentIotpTransId(string? IOTPTransId, string? profile_Id, int? user_Id_Stamp)
        {
            var iotp_Trans_Id_Generation = await this.iotp_Trans_Id_Generation.Payment(iotptrans_Id: IOTPTransId, profile_Id: profile_Id, user_Id_Stamp: user_Id_Stamp);
            return iotp_Trans_Id_Generation.Iotptrans_Id;
        }

        // Retrieve card details based on the parameters
        public async Task<Model.Iotp_Transaction_Detail_Card?> Get_Card(string? iotp_Trans_Id, string? profile_Id, int? account_Id)
        {
            // Check if IOTP transaction ID is provided
            if (iotp_Trans_Id != null)
            {
                // If so, retrieve card details by IOTP transaction ID
                return await this.iotp_Card.By_Iotp_Trans_Id(iotp_Trans_Id);
            }
            // If IOTP transaction ID is not provided but profile ID and account ID are provided
            else if (profile_Id != null)
            {
                // Retrieve card details by profile ID and account ID
                return await this.iotp_Card.By_Profile_Id_Account_Id(profile_Id, account_Id);
            }
            // If none of the parameters are provided, return null
            else
            {
                return null;
            }
        }

        // Retrieve a list of merchants based on the parameters
        public async Task<IList<Model.Merchant>?> Get_Merchants(string? iotp_Trans_Id, string? profile_Id)
        {
            // Check if IOTP transaction ID is provided
            if (iotp_Trans_Id != null)
            {
                // If so, retrieve merchants by IOTP transaction ID
                return await this.merchant.By_Iotp_Trans_Id(iotp_Trans_Id, false);
            }
            // If IOTP transaction ID is not provided but profile ID is provided
            else if (profile_Id != null)
            {
                // Retrieve merchants by profile ID
                return await this.merchant.By_Profile_Id(profile_Id);
            }
            // If none of the parameters are provided, return null
            else
            {
                return null;
            }
        }

        public Task<bool> Delete_By_Profile_Id_Account_Id(string? profileId = null,
        int? account_Id = null,
        int? user_Id_Stamp = null)
        {
            return profile.Delete_By_Profile_Id_Account_Id(profileId, account_Id, user_Id_Stamp);
        }

        public Task<IList<Model.Profile_Details>> By_Profile_Id(
        string? profile_Id
        )
        {
            return this.profile_Details.By_Profile_Id(profile_Id);
        }

        public Task<IList<Model.Iotp_Transaction>> Transaction_By_Iotptrans_Id(
        string? iotptrans_Id = null
        )
        {
            return this.iotp_Transaction.By_Iotptrans_Id(iotptrans_Id);
        }

        public Task<Model.Iotp_Transaction_Detail> Transaction_Detail_By_Iotptrans_Id(
        int? user_id = null,
        string? iotptrans_Id = null
        )
        {
            return this.iotp_Transaction_Detail.By_IotpTrans_Id(user_id, iotptrans_Id);
        }

        public Task<Model.Default_Service_Fee> Default_Service_Fee()
        {
            return this.configuration.Default_Service_Fee();
        }
    }
}
