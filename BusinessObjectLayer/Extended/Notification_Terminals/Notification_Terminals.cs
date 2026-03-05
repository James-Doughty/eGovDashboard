using BusinessObjectLayer.Security;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Model;
using System.Xml.Linq;

namespace BusinessObjectLayer
{
    // Partial class implementing INotification_Terminals interface
    public partial class Notification_Terminals : INotification_Terminals
    {
        // Dependencies injected via constructor
        private readonly ILogger<Terminal>? logger; // Logger for error handling and debugging
        private readonly IUserToken? userToken; // For user authentication
        private readonly DataAccessLayer.INotification? notification; // Handles notification data
        private readonly DataAccessLayer.INotification_Terminal? notification_Terminal; // Handles notification-terminal relations

        /// <summary>
        /// Constructor for dependency injection using ActivatorUtilities
        /// </summary>
        [ActivatorUtilitiesConstructor]
        public Notification_Terminals(
            DataAccessLayer.INotification_Terminals _notification_Terminals,
            DataAccessLayer.INotification notification,
            DataAccessLayer.INotification_Terminal notification_Terminal,
            IUserToken userToken,
            ILogger<Terminal> logger)
        {
            this.userToken = userToken;
            this.logger = logger;
            this.notification = notification;
            this.notification_Terminal = notification_Terminal;
            this._notification_Terminals = _notification_Terminals;
        }

        /// <summary>
        /// Retrieves a list of Notification_Terminals by the current user's ID
        /// </summary>
        public async Task<IList<Model.Notification_Terminals>> By_User_Id()
        {
            var _user = await this.userToken!.GetUser();

            if (_user != null)
            {
                return await this._notification_Terminals.By_User_Id(user_Id: _user.Id);
            }
            else
            {
                return new List<Model.Notification_Terminals>();
            }
        }

        /// <summary>
        /// Saves a Notification_Terminals entry and syncs related terminal data
        /// </summary>
        public async Task<Model.Action_Result> Save(
        Model.Notification_Terminals? __data
        )
        {
            Model.Action_Result action_Result = new();
            try
            {
                var _user = await this.userToken!.GetUser();

                if (_user != null && __data != null)
                {
                    // Create notification model
                    Model.Notification notification_Model = new Model.Notification()
                    {
                        Configuration = __data.Configuration,
                        Id = __data.Notification_Id,
                        Time_Stamp = DateTime.Now,
                        Notification_Type_Id = __data.Notification_Type_Id,
                        User_Id_Stamp = _user.Id
                    };

                    // Save notification and update terminals
                    notification_Model = await this.notification!.Save(__data: notification_Model);

                    if (__data.Terminals == null)
                    {
                        await SyncTerminals(notification_Model.Id, new List<Model.Notification_Terminal_Terminals>(), _user.Id);
                    }
                    else
                    {
                        await SyncTerminals(notification_Model.Id, __data.Terminals, _user.Id);
                    }

                    action_Result.Object = __data;
                    action_Result.Valid = true;

                    return action_Result;
                }
                else
                {
                    action_Result.Valid = false;
                    action_Result.Exception = "Invalid user token";
                }
            }
            catch (Exception ex)
            {
                logger?.LogError(ex, "An error occurred during the Save operation.");
                return new Model.Action_Result { Valid = false, Exception = ex.Message };
            }
            return action_Result;
        }

        /// <summary>
        /// Synchronizes the terminals related to a notification
        /// </summary>
        private async Task SyncTerminals(int? notificationId, IList<Notification_Terminal_Terminals> terminals, int? user_Id_Stamp)
        {
            // Get existing terminals for the notificationId
            var existingTerminals = await notification_Terminal!.By_Notification_Id(notificationId);

            // Delete terminals that are no longer part of the provided list
            foreach (var existingTerminal in existingTerminals)
            {
                if (!terminals.Any(t => t.Id == existingTerminal.Terminal_Id))
                {
                    await notification_Terminal.Delete(existingTerminal.Notification_Id, existingTerminal.Terminal_Id, user_Id_Stamp);
                }
            }

            // Update or insert new terminals
            foreach (var terminal in terminals)
            {
                var existingTerminal = existingTerminals.FirstOrDefault(t => t.Terminal_Id == terminal.Id);
                if (existingTerminal == null)
                {
                    await notification_Terminal.Save(new Notification_Terminal
                    {
                        Notification_Id = notificationId,
                        Terminal_Id = terminal.Id,
                        Time_Stamp = DateTime.Now,
                        User_Id_Stamp = user_Id_Stamp
                    });
                }
            }
        }

        /// <summary>
        /// Deletes a notification entry based on ID and user details
        /// </summary>
        public async Task<Model.Action_Result> Delete(
        int? id
        )
        {
            Model.Action_Result action_Result = new();
            try
            {
                var _user = await this.userToken!.GetUser();

                if (_user != null && id != null)
                {
                    var results = await this.notification!.Delete(id: id, _user.Id);

                    action_Result.Valid = results;
                }
                else
                {
                    action_Result.Valid = false;
                    if (_user == null)
                    {
                        action_Result.Exception = "Invalid user token";
                    }
                    if (id == null)
                    {
                        action_Result.Exception = "Missing Id";
                    }
                }
            }
            catch (Exception ex)
            {
                logger?.LogError(ex, "An error occurred during the Delete operation.");
                return new Model.Action_Result { Valid = false, Exception = ex.Message };
            }
            return action_Result;
        }
    }
}
