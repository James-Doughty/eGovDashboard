using BusinessObjectLayer.Security;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BusinessObjectLayer
{
    public partial class GridUser : IGridUser
    {
        private readonly IUserToken? userToken;
        private readonly ILogger<GridUser>? logger; // Add logger

        // Constructor to initialize dependencies with ActivatorUtilitiesConstructor attribute
        [ActivatorUtilitiesConstructor]
        public GridUser(DataAccessLayer.IGridUser _gridUser, IUserToken userToken, ILogger<GridUser> logger)
        {
            this._gridUser = _gridUser;
            this.userToken = userToken;
            this.logger = logger; // Initialize logger
        }

        public async Task<IList<Model.GridUser>?> Search(Model.GridUser_Search gridUser_Search)
        {
            try
            {
                if (this.userToken != null)
                {
                    var _user = await this.userToken.GetUser();
                    if (_user != null)
                    {
                        return await this.Search(user_Id: _user.Id,
                            pageNumber: gridUser_Search.PageNumber,
                            pageSize: gridUser_Search.PageSize,
                            sortColumn: gridUser_Search.SortColumn,
                            sortDirection: gridUser_Search.SortDirection,
                            filterFirst: gridUser_Search.FilterFirst,
                            filterLast: gridUser_Search.FilterLast,
                            filterEmail: gridUser_Search.FilterEmail,
                            filterRole: gridUser_Search.FilterRole,
                            filterStatus: gridUser_Search.FilterStatus,
                            filterMerchant: gridUser_Search.FilterMerchant,
                            userId: gridUser_Search.UserId
                            );
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception using the logger.
                logger?.LogError(ex, "An error occurred during the search operation.");
            }
            return null;
        }
    }
}