using Dapper;
using hotelBooking.Application.Contracts.Persistence.Master;
using hotelBooking.Application.Features.Master.Command.DeleteBoardBasis;
using hotelBooking.Application.Features.Master.Queries.GetBoardBasisDetail;
using hotelBooking.Application.Features.Master.Queries.GetBoardBasisList;
using hotelBooking.Application.Features.Master.Queries.GetBoardBasisList.Dto;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.Master
{
    public class BoardBasisRepository : RepositoryBase<BoardBasis>, IBoardBasisRepository
    {
        public BoardBasisRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
        }

        public async Task<int> Delete(DeleteBoardBasisCommand command)
        {
            try
            {
                string _selectQuery = "Update Master.BoardBasis set IsDeleted= 1 Where Id = @BoardBasisId";
                var parameters = new DynamicParameters();
                parameters.Add("BoardBasisId", command.Id, DbType.Guid);
                using (var connection = CreateConnection())
                {
                    return (await connection.ExecuteAsync(_selectQuery, parameters));
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<BoardBasisDto> GetDetails(GetBoardBasisDetailQuery query)
        {
            try
            {
                string _selectQuery = "SELECT * FROM Master.BoardBasis Where Id = @BoardBasisId";
                var parameters = new DynamicParameters();
                parameters.Add("BoardBasisId", query.Id, DbType.Guid);
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryFirstAsync<BoardBasisDto>(_selectQuery, parameters));
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<BoardBasisPaginationDto> GetListAsync(GetBoardBasisListQuery model)
        {
            var data = new BoardBasisPaginationDto(model.PaginationSetting);
            try
            {
                var ord = model.PaginationSetting.OrderBy;
                if (string.IsNullOrWhiteSpace(model.PaginationSetting.OrderBy))
                    ord = "Id";
                var prms = CreateDynamicParameters();
                QueryBuilder query = new QueryBuilder();
                query.Columns = new string[]
                {
                    "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (model.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                   "*",
                };
                query.Table = "Master.BoardBasis";
                if (!string.IsNullOrWhiteSpace(model.Keyword))
                {
                    query.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.AND,
                        Condition = "(Name Like @Keyword)"
                    });
                    prms.Add("Keyword", "%" + model.Keyword + "%");
                }
                if (model.ActiveStatus > 0)
                {
                    var statusCheck = model.ActiveStatus == 1 ? "1" : "0";
                    query.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.AND,
                        Condition = $"(IsActive={statusCheck})"
                    });
                }
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(IsDeleted=0)"
                });

                StringBuilder sql = new StringBuilder();
                sql.AppendLine(";WITH PAGED AS (");
                sql.AppendLine(query.BuildQuery());
                sql.AppendLine(")");
                sql.AppendLine("SELECT * FROM PAGED WHERE SNO BETWEEN @start_row AND @end_row;");
                sql.AppendLine(query.BuildCountQuery());
                prms.Add("start_row", (model.PaginationSetting.PageNum - 1) * model.PaginationSetting.PageSize + 1);
                prms.Add("end_row", model.PaginationSetting.PageNum * model.PaginationSetting.PageSize);

                using (var connection = CreateConnection())
                {
                    var ds = await connection.QueryMultipleAsync(sql.ToString(), prms, commandType: CommandType.Text);
                    data.BoardBasisList = ds.Read<BoardBasisDto>().ToList();
                    data.PaginationSetting.TotalRows = ds.Read<int>().Single();
                }
                return data;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
