using Model;

namespace BusinessObjectLayer
{
    public partial interface IApplication_Message
    {
        Task<Model.Application_Message> Login_Screen_Invalid_Password();
        Task<Model.Application_Message> Login_Screen_Account_Locked_Next_Attempt(string? userName);
        Task<Model.Application_Message> Login_Screen_Account_Not_Verified(string? userName);
        Task<Model.Application_Message> Login_Screen_User_Does_Not_Exists(string? userName);
        Task<Model.Application_Message> Login_Screen_User_Status_Disabled(string? userName);
        Task<Model.Application_Message> Login_Screen_Generic();
        Task<Model.Application_Message> Login_Screen_User_Status_Locked_Out(string? userName);
        Task<Model.Application_Message> Login_Screen_User_Status_Inactive(string? userName);
        Task<Model.Application_Message> Login_Screen_User_Status_Request_Pending(string? userName);


        Task<Model.Application_Message> Forgot_Password___Account_Disabled(string? userName);
        Task<Model.Application_Message> Forgot_Password___Not_Account_Found(string? userName);
        Task<Model.Application_Message> Forgot_Password___Account_Pending(string? userName);
        Task<Model.Application_Message> Forgot_Password___Account_Locked_Out(string? userName);
        Task<Model.Application_Message> Forgot_Password___Microsoft_Account(string? userName);
        Task<Model.Application_Message> Forgot_Password___Google_Account(string? userName);
        Task<Model.Application_Message> Forgot_Password___Email_Sent(string? userName);


        Task<Model.Application_Message> Password_Reset___Failure();
        Task<Model.Application_Message> Password_Reset___Success();
        Task<Model.Application_Message> Password_Reset___Invalidate();
        Task<Model.Application_Message> Password_Reset___Invalidate_Failed();
        Task<Model.Application_Message> Password_Reset___Invalid_User_Status();
        Task<Model.Application_Message> Password_Reset___Invalid_Token();
        Task<Model.Application_Message> Password_Reset___Pending();

        Task<Model.Application_Message> New_User___Generic();
        Task<Model.Application_Message> New_User___Invalid_Token();
        Task<Model.Application_Message> New_User___Save();

        Task<Model.Application_Message> Sign_Up_Account_Created();
        Task<Model.Application_Message> Sign_Up_Account_Exists();
    }
}