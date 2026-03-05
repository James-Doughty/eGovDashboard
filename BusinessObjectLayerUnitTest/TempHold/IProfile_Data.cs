using Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BusinessObjectLayer
{
    public interface IProfile_Data
    {
        Task<IList<Model.Profile_Details>> By_Profile_Id(string? profile_Id);
        Task<string?> CreateProfileIotpTransId(string? IOTPTransId, string? profile_Id, int? user_Id_Stamp);
        Task<string?> CreateProfilePaymentIotpTransId(string? IOTPTransId, string? profile_Id, int? user_Id_Stamp);
        Task<Default_Service_Fee> Default_Service_Fee();
        Task<bool> Delete_By_Profile_Id_Account_Id(string? profileId = null, int? account_Id = null, int? user_Id_Stamp = null);
        Task<Iotp_Transaction_Detail_Card?> Get_Card(string? iotp_Trans_Id, string? profile_Id, int? account_Id);
        Task<Iotp_Customer> Get_Customer(string? iotp_Trans_Id, string? profile_Id, int? account_Id);
        Task<IList<Model.Merchant>?> Get_Merchants(string? iotp_Trans_Id, string? profile_Id);
        Task<IList<Iotp_Transaction>> Transaction_By_Iotptrans_Id(string? iotptrans_Id = null);
        Task<Model.Iotp_Transaction_Detail> Transaction_Detail_By_Iotptrans_Id(int? user_id = null, string? iotptrans_Id = null);
    }
}