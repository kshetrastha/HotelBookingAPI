using Dapper;
using hotelBooking.Application.Common.Helper;
using hotelBooking.Application.Contracts.Persistence.UserDetails;
using hotelBooking.Application.Exceptions;
using hotelBooking.Application.Features.Users.Queries.GetPaginatedUser;
using hotelBooking.Application.Features.Users.Queries.GetUserDetailById;
using hotelBooking.Domain.Entities;
using hotelBooking.Domain.Entities.UserDetails.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.UserDetails
{
    public class UserDetailsRepository : RepositoryBase<UserDetail>, IUserDetailsRepository
    {
        private readonly RepositoryContext _repositoryContext;
        public UserDetailsRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
            _repositoryContext = repositoryContext;
        }

        #region Get Queries
        string _selectQuery = "SELECT * FROM Users.UserDetail";
        public async Task<List<UserDetail>> GetAllAsync()
        {
            try
            {
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryAsync<UserDetail>(_selectQuery, null)).ToList();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<UserDetailsPaginationDtos> GetAllUserPaginatedAsync(PaginationSetting setting, GetUserDetailsPaginatedQuery param)
        {
            var model = new UserDetailsPaginationDtos(setting);
            try
            {
                var ord = setting.OrderBy;
                if (string.IsNullOrWhiteSpace(setting.OrderBy))
                    ord = "Id";
                var prms = CreateDynamicParameters();
                QueryBuilder query = new QueryBuilder();
                query.Columns = new string[]
                {
                    "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (setting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                   "*",
                };
                query.Table = "Users.UserDetail";
                if (!string.IsNullOrWhiteSpace(param.Keyword))
                {
                    query.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.OR,
                        Condition = "(UserName Like @Keyword)"
                    });
                    query.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.OR,
                        Condition = "(FirstName Like @Keyword)"
                    });
                    query.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.OR,
                        Condition = "(LastName Like @Keyword)"
                    });
                    query.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.OR,
                        Condition = "(Email Like @Keyword)"
                    });
                    prms.Add("Keyword", "%" + param.Keyword + "%");
                }

                StringBuilder sql = new StringBuilder();
                sql.AppendLine(";WITH PAGED AS (");
                sql.AppendLine(query.BuildQuery());
                sql.AppendLine(")");
                sql.AppendLine("SELECT * FROM PAGED WHERE SNO BETWEEN @start_row AND @end_row;");
                sql.AppendLine(query.BuildCountQuery());
                prms.Add("start_row", (setting.PageNum - 1) * setting.PageSize + 1);
                prms.Add("end_row", setting.PageNum * setting.PageSize);

                using (var connection = CreateConnection())
                {
                    var ds = await connection.QueryMultipleAsync(sql.ToString(), prms, commandType: CommandType.Text);
                    model.DataList = ds.Read<UserDetailsDtos>().ToList();
                    model.PaginationSetting.TotalRows = ds.Read<int>().Single();
                }
                return model;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<UserDetail> GetUserDetailByIdAsync(Guid userid)
        {
            try
            {
                _selectQuery = _selectQuery + " Where AspNetUserId =@UserId";
                var parameters = new DynamicParameters();
                parameters.Add("UserId", userid, DbType.Guid);
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryFirstAsync<UserDetail>(_selectQuery, parameters));
                }
            }
            catch (Exception ex)
            {

                throw new NotFoundException(ex.Message);
            }
        }

        public async Task<UserDetailsModel> GetUserDetail(GetDetailByIdQuery request)
        {
            try
            {
                QueryBuilder _query = new();
                var _queryParameters = CreateDynamicParameters();
                _query.Columns = new string[]
                {
                "ud.Id,ud.AspNetUserId, nu.FirstName, nu.MiddleName,nu.LastName,nu.Organization,nu.PhoneNumber,nu.UserType,ud.Email,ud.UserName, ud.IsActive"
                };
                _query.Table = $"Users.UserDetail ud";
                _query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.InnerJoin,
                    Subject = $"AspNetUsers nu",
                    Criteria = "ud.AspNetUserId = nu.Id"
                });
                _query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "nu.Id = @Id"
                });
                _queryParameters.Add("Id", request.Id, DbType.Guid);

                StringBuilder sql = new StringBuilder();
                sql.AppendLine(_query.BuildQuery());

                using (var connection = CreateConnection())
                {
                    return (await connection.QueryFirstAsync<UserDetailsModel>(sql.ToString(), _queryParameters));
                }
            }
            catch (Exception ex)
            {

                throw new NotFoundException(ex.Message);
            }
        }
        #endregion

    }
}
