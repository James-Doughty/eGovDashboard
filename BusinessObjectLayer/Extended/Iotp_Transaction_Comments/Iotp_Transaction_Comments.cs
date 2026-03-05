using Microsoft.Extensions.Options;
using BusinessObjectLayer.Security;
using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace BusinessObjectLayer
{
    public partial class Iotp_Transaction_Comments : IIotp_Transaction_Comments
    {
        private readonly IUserToken? userToken;
        /// Add a reference to the interface
        private readonly DataAccessLayer.IIotp_Transaction_Comments _iotp_Transaction_Comments;
        /// <summary>
        /// Create the constructor with dependency injection
        /// </summary>
        public Iotp_Transaction_Comments(DataAccessLayer.IIotp_Transaction_Comments _iotp_Transaction_Comments,
            IUserToken userToken)
        {
            // Assign the local variable with the reference
            this._iotp_Transaction_Comments = _iotp_Transaction_Comments;
            this.userToken = userToken;
        }

        public async Task<bool> Delete(
        int? id
        )
        {
            if (this.userToken != null)
            {
                var _user = await this.userToken.GetUser();
                if (_user != null)
                {
                    return await _iotp_Transaction_Comments.Delete(
                    id: id,
                    user_Id_Stamp: _user.Id
                    );
                }
            }
            return false;
        }
        public async Task<Model.Action_Result> Save(
        Model.Iotp_Transaction_Comments __data
        )
        {
            Model.Action_Result actionResult = new Model.Action_Result();
            try
            {
                if (this.userToken != null)
                {
                    var _user = await this.userToken.GetUser();
                    if (_user != null)
                    {
                        __data.User_Id_Stamp = _user.Id;
                        var result = await _iotp_Transaction_Comments.Save(
                        __data: __data
                        );
                        actionResult.Valid = true;
                        actionResult.Object = result;
                    }
                    else
                    {
                        actionResult.Message = "Invalid User Token";
                    }
                }
                else {
                    actionResult.Message = "Missing User Token";
                }
            }
            catch (Exception e)
            {
                actionResult.Valid = false;
                actionResult.Exception = e.Message;
            }
            return actionResult;
        }
    }
}
