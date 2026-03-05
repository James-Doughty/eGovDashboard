using BusinessObjectLayer.Security;
using DataAccessLayer;
using Microsoft.Extensions.Logging;
using Model;
using Serilog.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjectLayer
{
    public partial class Role_Rights : IRole_Rights
    {
        private readonly DataAccessLayer.IRole role;
        private readonly DataAccessLayer.IRole_Right role_Right;
        private readonly DataAccessLayer.IRight right;
        private readonly ILogger<Role_Rights> logger; // Add logger
        private readonly IUserToken? userToken; // For user authentication

        public Role_Rights(
            IUserToken userToken,
            DataAccessLayer.IRole role,
            DataAccessLayer.IRight right,
            DataAccessLayer.IRole_Right role_Right,
            ILogger<Role_Rights> logger)
        {
            this.role = role;
            this.role_Right = role_Right;
            this.right = right;
            this.logger = logger;
            this.userToken = userToken;
        }

        public async Task<Model.Role_Rights_Access> By_Role_Id(int? roleId)
        {
            Role_Rights_Access result = new Role_Rights_Access();
            var rights = await this.right.List();
            result.Role_Right_Access = new List<Role_Right_Access>();

            if (roleId != null)
            {
                result.Role = await this.role.By_Id(roleId);

                var roleRights = await this.role_Right.By_Role_Id((int)roleId);
                foreach (var right in rights)
                {
                    var access = roleRights.FirstOrDefault(r => r.Right_Id == right.Id);
                    result.Role_Right_Access.Add(new Role_Right_Access()
                    {
                        Id = right.Id,
                        Description = right.Description,
                        Access = access != null ? true : false
                    });
                }
            }
            else
            {
                foreach (var right in rights)
                {
                    result.Role_Right_Access.Add(new Role_Right_Access()
                    {
                        Id = right.Id,
                        Description = right.Description,
                        Access = false
                    });
                }
            }
            return result;
        }

        /// <summary>
        /// Saves a Role Right
        /// </summary>
        public async Task<Model.Action_Result> Save(Model.Role_Rights_Access __data)
        {
            Model.Action_Result action_Result = new Model.Action_Result();
            try
            {
                if (this.userToken == null)
                {
                    action_Result.Exception = "UserToken service is not available.";
                    action_Result.Message = "UserToken service is not available.";
                    action_Result.Valid = false;
                    return action_Result;
                }

                var _user = await this.userToken.GetUser();

                if (_user != null && __data != null && __data.Role != null)
                {
                    logger.LogInformation("Starting Save_Role_Right for Role ID: {RoleId}", __data.Role.Id);

                    var roleRights = await role_Right.By_Role_Id(role_Id: __data.Role.Id);

                    if (__data.Role_Right_Access != null)
                    {
                        foreach (var item in __data.Role_Right_Access)
                        {
                            // Delete an existing role access if Access is false
                            if (!item.Access)
                            {
                                logger.LogInformation("Deleting role right for Right: {RightId} and Role ID: {RoleId}", item.Id, __data.Role.Id);
                                var roleRightToDelete = roleRights.Where(rolePageControl => item.Id == rolePageControl.Right_Id);

                                foreach (var rolePageControl in roleRightToDelete)
                                {
                                    await role_Right.Delete(right_Id: item.Id, role_Id: __data.Role.Id, user_Id_Stamp: _user.Id);
                                }
                            }

                            // Save new role access if Access is true and it does not already exist
                            if (item.Access && !roleRights.Any(r => r.Right_Id == item.Id))
                            {
                                logger.LogInformation("Saving new role right for Right: {RightId} and Role ID: {RoleId}", item.Id, __data.Role.Id);
                                await role_Right.Save(new Model.Role_Right
                                {
                                    Right_Id = item.Id,
                                    Role_Id = __data.Role.Id,
                                    Time_Stamp = DateTime.Now,
                                    User_Id_Stamp = _user.Id
                                });
                            }
                        }
                        action_Result.Object = await By_Role_Id(__data.Role.Id);
                        action_Result.Valid = true;
                    }
                    else
                    { 
                        action_Result.Exception = "No Role Rights Access data provided.";
                        action_Result.Message = "No Role Rights Access data provided.";
                        action_Result.Valid = false;
                    }
                }
                else
                {
                    action_Result.Exception = "Invalid user or data.";
                    action_Result.Message = "Invalid user or data.";
                    action_Result.Valid = false;
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred during Save_Role_Right.");
                action_Result.Exception = "An error occurred during Save_Role_Right.";
                action_Result.Message = "An error occurred during Save_Role_Right.";
                action_Result.Valid = false;
                return action_Result;
            }
            return action_Result;
        }
    }
}
