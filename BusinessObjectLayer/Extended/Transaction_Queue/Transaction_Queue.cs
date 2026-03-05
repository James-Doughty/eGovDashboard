using BusinessObjectLayer.Security;     // Contains security-related classes like IUserToken
using Microsoft.Extensions.Logging;     // Provides logging functionality
using Model;                           // Contains data models

namespace BusinessObjectLayer
{
    // Partial class implementing ITransaction_Queue interface for transaction queue management
    public partial class Transaction_Queue : ITransaction_Queue
    {
        #region Injection
        private readonly ILogger<Transaction_Queue> logger;          // Logger for transaction queue events
        private readonly DataAccessLayer.ITransaction_Queue __ref;   // Data access layer reference for queue operations
        private readonly DataAccessLayer.IUser_Connection user_Connection; // Handles user connection persistence
        private readonly IUserToken userToken;                      // User authentication token
        #endregion

        // Constructor with dependency injection
        public Transaction_Queue(
            DataAccessLayer.ITransaction_Queue __ref,      // Queue data access dependency
            IUserToken userToken,                         // User authentication dependency
            ILogger<Transaction_Queue> logger,            // Logging dependency
            DataAccessLayer.IUser_Connection user_Connection // User connection management dependency
            )
        {
            this.__ref = __ref;              // Initialize queue data access reference
            this.user_Connection = user_Connection; // Initialize user connection handler
            this.userToken = userToken;      // Initialize user token
            this.logger = logger;           // Initialize logger
        }

        // Starts monitoring transactions for a specific connection
        public async Task<Action_Result> StartMonitoring(string connection_Id)
        {
            Model.Action_Result action_Result = new();  // Result object to track operation success/failure
            try
            {
                var user = await this.userToken.GetUser();  // Retrieve authenticated user
                if (user != null)
                {
                    // Create new user connection record
                    var user_Connection_Model = new Model.User_Connection()
                    {
                        Connection_Id = connection_Id,      // Set connection identifier
                        Time_Stamp = DateTime.Now,         // Record current timestamp
                        User_Id = user.Id,                // Set user ID
                        User_Id_Stamp = user.Id           // Set user ID stamp
                    };

                    // Save connection and get updated model
                    user_Connection_Model = await this.user_Connection.Save(user_Connection_Model);

                    action_Result.Object = user_Connection_Model;  // Store saved connection in result
                    action_Result.Valid = true;                   // Mark operation as successful

                    this.__ref.StartMonitoring();                 // Begin queue monitoring

                    return action_Result;                        // Return success result
                }
                else
                {
                    action_Result.Valid = false;                 // Mark operation as failed
                    action_Result.Exception = "Missing User Token"; // Set error message
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);                // Log exception details
                action_Result.Valid = false;                    // Mark operation as failed
                action_Result.Exception = ex.Message;           // Store exception message
            }
            return action_Result;                              // Return operation result
        }

        // Stops monitoring transactions
        public void StopMonitoring()
        {
            this.__ref.StopMonitoring();                      // Call data layer to stop monitoring
        }
    }
}