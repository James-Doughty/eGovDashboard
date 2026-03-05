using BusinessObjectLayer.Security;
using DataAccessLayer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Model;

namespace BusinessObjectLayer
{
    /// <summary>
    /// Constructor with dependency injection
    /// </summary>
    // Constructor to initialize dependencies with ActivatorUtilitiesConstructor attribute
    [ActivatorUtilitiesConstructor]
    public partial class Control_Page_Access(DataAccessLayer.IControl_Page_Access controlPageAccessRef,
                               DataAccessLayer.IRole_Page_Access rolePageAccess,
                               DataAccessLayer.IRole_Control roleControl,
                               DataAccessLayer.IRole role,
                               DataAccessLayer.IReport_Role reportRole,
                               IUserToken userToken,
                               ILogger<Control_Page_Access> logger) : IControl_Page_Access
    {
        private readonly ILogger<Control_Page_Access> _logger = logger; // Logger for logging messages and errors
        private readonly DataAccessLayer.IRole_Page_Access _rolePageAccess = rolePageAccess; // Interface for role page access
        private readonly DataAccessLayer.IRole_Control _roleControl = roleControl; // Interface for role control
        private readonly DataAccessLayer.IControl_Page_Access _controlPageAccessRef = controlPageAccessRef; // Interface for control page access
        private readonly DataAccessLayer.IReport_Role _reportRole = reportRole; // Interface for report role
        private readonly IUserToken _userToken = userToken; // Interface for user token
        private readonly DataAccessLayer.IRole _role = role; // Interface for role

        /// <summary>
        /// Retrieve page access by role ID
        /// </summary>
        public async Task<Model.Role_Control_Page_Access> By_Role_Id(int? role_Id)
        {
            Model.Role_Control_Page_Access role_Control_Page_Access = new Model.Role_Control_Page_Access();
            role_Control_Page_Access.Control_Page_Access = new List<Model.Control_Page_Access>();
            _logger.LogInformation("Starting By_Role_Id method for Role ID: {RoleId}", role_Id);
            try
            {
                role_Control_Page_Access.Control_Page_Access = await _controlPageAccessRef.By_Role_Id(role_Id: role_Id);
                
                if (role_Id != null)
                {
                    var role = await _role.By_Id(id: role_Id);
                    if (role != null)
                    {
                        role_Control_Page_Access.Role = role;
                    }
                }

                _logger.LogInformation("Successfully retrieved page access for Role ID: {RoleId}", role_Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving page access by role ID.");
            }
            return role_Control_Page_Access;
        }

        /// <summary>
        /// Save page access data
        /// </summary>
        public async Task<Model.Action_Result> Save(Model.Role_Control_Page_Access data)
        {
            Model.Action_Result action_Result = new Model.Action_Result();
            _logger.LogInformation("Starting Save method.");
            try
            {
                if (data.Role != null)
                {
                    var role = await this._role.Save(data.Role);

                    var user = await _userToken.GetUser();

                    if (user != null && data.Control_Page_Access != null)
                    {
                        var roleId = role.Id;
                        await Save_Page_Access(data: data.Control_Page_Access, role_id: roleId, user_Id_Stamp: user.Id);

                        // Save report access for each data item
                        foreach (var item in data.Control_Page_Access)
                        {
                            if (item.Report != null)
                            {
                                await Save_Report_Access(data: item.Report, role_id: roleId, user_Id_Stamp: user.Id);
                            }
                        }

                        action_Result.Object = await By_Role_Id(role_Id: roleId);
                        action_Result.Valid = true;
                    }
                    else
                    {
                        if (data.Control_Page_Access == null)
                        {
                            action_Result.Valid = false;
                            action_Result.Exception = "Missing Controll Page Access";
                        }
                        else if (user == null)
                        {
                            action_Result.Valid = false;
                            action_Result.Exception = "Missing User Token";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception using the logger
                _logger.LogError(ex, "An error occurred during the Save operation.");
                action_Result.Valid = false;
                action_Result.Exception = ex.Message;
            }
            return action_Result;
        }

        /// <summary>
        /// Save report access data
        /// </summary>
        private async Task Save_Report_Access(IList<Model.Report_Page_Access_Control> data, int? role_id, int? user_Id_Stamp)
        {
            _logger.LogInformation("Starting Save_Report_Access for Role ID: {RoleId}", role_id);
            try
            {
                var reportRoles = await _reportRole.By_Role_Id(role_Id: role_id);

                foreach (var item in data)
                {
                    if (item.Access != null)
                    {
                        // Delete an existing role access if Access is false
                        if (!(bool)item.Access)
                        {
                            _logger.LogInformation("Deleting report access for Report ID: {ReportId} and Role ID: {RoleId}", item.Id, role_id);
                            var roleReportAccessToDelete = reportRoles.Where(reportRole => item.Id == reportRole.Report_Id);

                            foreach (var roleReportAccess in roleReportAccessToDelete)
                            {
                                await _reportRole.Delete(report_Id: item.Id, role_Id: role_id, user_Id_Stamp: user_Id_Stamp);
                            }
                        }

                        // Save new role access if Access is true and it does not already exist
                        if ((bool)item.Access && !reportRoles.Any(r => r.Report_Id == item.Id))
                        {
                            _logger.LogInformation("Saving new report access for Report ID: {ReportId} and Role ID: {RoleId}", item.Id, role_id);
                            await _reportRole.Save(new Model.Report_Role
                            {
                                Report_Id = item.Id,
                                Role_Id = role_id,
                                Time_Stamp = DateTime.Now,
                                User_Id_Stamp = user_Id_Stamp
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during Save_Report_Access.");
                throw; // Re-throw the exception to handle it in the upper level
            }
        }

        /// <summary>
        /// Save page access data
        /// </summary>
        private async Task Save_Page_Access(IList<Model.Control_Page_Access> data, int? role_id, int? user_Id_Stamp)
        {
            _logger.LogInformation("Starting Save_Page_Access for Role ID: {RoleId}", role_id);
            try
            {
                var rolePageAccesses = await _rolePageAccess.By_Role_Id(role_Id: role_id);

                foreach (var item in data)
                {
                    if (item.Access != null)
                    {
                        // Delete an existing role access if Access is false
                        if (!(bool)item.Access)
                        {
                            _logger.LogInformation("Deleting page access for Page Access ID: {PageAccessId} and Role ID: {RoleId}", item.Id, role_id);
                            var rolePageAccessToDelete = rolePageAccesses.Where(rolePageAccess => item.Id == rolePageAccess.Page_Access_Id);

                            foreach (var rolePageAccess in rolePageAccessToDelete)
                            {
                                await _rolePageAccess.Delete(page_Access_Id: item.Id, role_Id: role_id, user_Id_Stamp: user_Id_Stamp);
                            }
                        }

                        // Save new role access if Access is true and it does not already exist
                        if ((bool)item.Access && !rolePageAccesses.Any(r => r.Page_Access_Id == item.Id))
                        {
                            _logger.LogInformation("Saving new page access for Page Access ID: {PageAccessId} and Role ID: {RoleId}", item.Id, role_id);
                            await _rolePageAccess.Save(new Model.Role_Page_Access
                            {
                                Page_Access_Id = item.Id,
                                Role_Id = role_id,
                                Time_Stamp = DateTime.Now,
                                User_Id_Stamp = user_Id_Stamp
                            });
                        }
                    }
                    if (item.Control != null)
                    {
                        await Save_Control_Access(data: item.Control, role_id: role_id, user_Id_Stamp: user_Id_Stamp);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during Save_Page_Access.");
                throw; // Re-throw the exception to handle it in the upper level
            }
        }

        /// <summary>
        /// Save control access data
        /// </summary>
        private async Task Save_Control_Access(IList<Model.Control_Page_Access_Control> data, int? role_id, int? user_Id_Stamp)
        {
            _logger.LogInformation("Starting Save_Control_Access for Role ID: {RoleId}", role_id);
            try
            {
                var rolePageControls = await _roleControl.By_Role_Id(role_Id: role_id);

                foreach (var item in data)
                {
                    if (item.Access != null)
                    {
                        // Delete an existing role access if Access is false
                        if (!(bool)item.Access)
                        {
                            _logger.LogInformation("Deleting control access for Control ID: {ControlId} and Role ID: {RoleId}", item.Id, role_id);
                            var rolePageControlToDelete = rolePageControls.Where(rolePageControl => item.Id == rolePageControl.Control_Id);

                            foreach (var rolePageControl in rolePageControlToDelete)
                            {
                                await _roleControl.Delete(control_Id: item.Id, role_Id: role_id, user_Id_Stamp: user_Id_Stamp);
                            }
                        }

                        // Save new role access if Access is true and it does not already exist
                        if ((bool)item.Access && !rolePageControls.Any(r => r.Control_Id == item.Id))
                        {
                            _logger.LogInformation("Saving new control access for Control ID: {ControlId} and Role ID: {RoleId}", item.Id, role_id);
                            await _roleControl.Save(new Model.Role_Control
                            {
                                Control_Id = item.Id,
                                Role_Id = role_id,
                                Time_Stamp = DateTime.Now,
                                User_Id_Stamp = user_Id_Stamp
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during Save_Control_Access.");
                throw; // Re-throw the exception to handle it in the upper level
            }
        }
    }
}
