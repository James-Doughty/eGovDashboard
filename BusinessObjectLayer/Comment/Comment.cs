using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging; // Add this namespace for ILogger

namespace BusinessObjectLayer
{
    public class Comment : IComment
    {
        private readonly DataAccessLayer.IIotp_Transaction_Comments iotp_Transaction_Comments;
        private readonly Security.IUserToken userToken;
        private readonly ILogger<Comment> logger; // Add logger

        // Constructor to initialize dependencies with ActivatorUtilitiesConstructor attribute
        [ActivatorUtilitiesConstructor]
        public Comment(
            DataAccessLayer.IIotp_Transaction_Comments iotp_Transaction_Comments,
            Security.IUserToken userToken,
            ILogger<Comment> logger) // Add logger parameter to the constructor
        {
            this.iotp_Transaction_Comments = iotp_Transaction_Comments;
            this.userToken = userToken;
            this.logger = logger;
        }

        public async Task<Model.Action_Result> Save(Model.CommentRequest request)
        {
            //Add a comment
            Model.Action_Result action_Result = new();
            try
            {
                logger.LogInformation("Starting to add a comment for {PropertyName}: {IotpTransactionId}", nameof(request.Iotp_Transaction_Id), request.Iotp_Transaction_Id);

                var userToken = await this.userToken.GetUser();
                if (userToken != null)
                {
                    logger.LogInformation("User token retrieved successfully for User_Id: {UserId}", userToken.Id);
                    if (!string.IsNullOrWhiteSpace(request.Comments)) // Check for non-empty comments
                    {
                        logger.LogInformation("Saving comment for Iotp_Transaction_Id: {IotpTransactionId}", request.Iotp_Transaction_Id);
                        //Save the comment
                        await iotp_Transaction_Comments.Save(__data: new Model.Iotp_Transaction_Comments()
                        {
                            Comments = request.Comments,
                            Id = request.Id,
                            Iotp_Transaction_Id = request.Iotp_Transaction_Id,
                            Time_Stamp = DateTime.Now,
                            User_Id_Stamp = userToken.Id
                        });
                        action_Result.Valid = true;
                        logger.LogInformation("Comment saved successfully for Iotp_Transaction_Id: {IotpTransactionId}", request.Iotp_Transaction_Id);
                    }
                    else
                    {
                        action_Result.Valid = false;
                        action_Result.Exception = "Comments cannot be empty.";
                        logger.LogWarning("Comment addition failed: Comments cannot be empty.");
                    }
                }
                else
                {
                    action_Result.Valid = false;
                    action_Result.Exception = "User token is null.";
                    logger.LogWarning("Comment addition failed: User token is null.");
                }
                if (action_Result.Exception != null)
                {
                    logger.LogError("An error occurred while adding a comment.");
                }
            }
            catch (Exception ex)
            {
                action_Result.Valid = false;
                action_Result.Exception = ex.Message;

                // Log the exception
                logger.LogError(ex, "An error occurred while adding a comment.");
            }
            return action_Result;
        }

        public async Task<Model.Action_Result> Delete(Model.CommentRequest request)
        {
            //Add a comment
            Model.Action_Result action_Result = new();
            try
            {
                var userToken = await this.userToken.GetUser();
                if (userToken != null)
                {
                    logger.LogInformation("User token retrieved successfully for User_Id: {UserId}", userToken.Id);
                    logger.LogInformation("Deleting comment for Iotp_Transaction_Id: {IotpTransactionId}", request.Iotp_Transaction_Id);
                    //Save the comment
                    await iotp_Transaction_Comments.Delete(id: request.Id, user_Id_Stamp: userToken.Id);
                    action_Result.Valid = true;
                    logger.LogInformation("Comment deleted successfully for Iotp_Transaction_Id: {IotpTransactionId}", request.Iotp_Transaction_Id);
                }
                else
                {
                    action_Result.Valid = false;
                    action_Result.Exception = "User token is null.";
                    logger.LogWarning("Comment addition failed: User token is null.");
                }
                if (action_Result.Exception != null)
                {
                    logger.LogError("An error occurred while deleting a comment.");
                }
            }
            catch (Exception ex)
            {
                action_Result.Valid = false;
                action_Result.Exception = ex.Message;

                // Log the exception
                logger.LogError(ex, "An error occurred while deleting a comment.");
            }
            return action_Result;
        }
    }
}
