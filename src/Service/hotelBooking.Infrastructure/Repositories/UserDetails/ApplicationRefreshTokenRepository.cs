using hotelBooking.Application.Contracts.Persistence.UserDetails;
using hotelBooking.Domain.Entities.UserDetails.DatabaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Dapper;

namespace hotelBooking.Infrastructure.Repositories.UserDetails
{
    public class ApplicationRefreshTokenRepository : DbConnector, IApplicationRefreshTokenRepository
    {
        public ApplicationRefreshTokenRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
        }

        public void CreateToken(ApplicationRefreshToken token)
        {
            string _createSql = $@"INSERT INTO [Users].[ApplicationRefreshToken]
           ([Token]
           ,[UserId]
           ,[JWTId]
           ,[RefreshToken]
           ,[CreatedDate]
           ,[ExpireDate]
           ,[Used]
           ,[Invalidated])
                VALUES
           ('{token.Token}'
           ,'{token.UserId}'
           ,NULL
           ,'{token.RefreshToken}'
           ,'{DateTime.UtcNow}'
           ,'{token.ExpireDate}'
           ,0
           ,0)";
            try
            {
                using (var connection = CreateConnection())
                {
                    connection.Execute(_createSql);
                }
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        public async Task<ApplicationRefreshToken> GetRefreshToken(string userId, string token)
        {
            string _selectSQL = $"Select * from Users.ApplicationRefreshToken Where UserId ='{userId}' AND RefreshToken ='{token}' AND Used =0 AND Invalidated = 0";
            try
            {
                using (var connection = CreateConnection())
                {
                    return await connection.QueryFirstAsync<ApplicationRefreshToken>(_selectSQL, null);
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async void InvalidateToken(string userId, string token)
        {
            string _invalidateTokenSQL = $"UPDATE [Users].[ApplicationRefreshToken] SET Invalidated = 1,Used=1 WHERE UserId='{userId}' AND RefreshToken ='{token}'";
            try
            {
                using (var connection = CreateConnection())
                {
                    await connection.ExecuteAsync(_invalidateTokenSQL);
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public void UpdateToken(ApplicationRefreshToken token, string existingRefreshToken)
        {
            string _updateSQL = $"UPDATE [Users].[ApplicationRefreshToken] SET RefreshToken ='{token.RefreshToken}', ExpireDate='{token.ExpireDate}' WHERE UserId='{token.UserId}' AND Token ='{existingRefreshToken}'";
            try
            {
                using (var connection = CreateConnection())
                {
                    connection.Execute(_updateSQL);
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
