using Dapper;
using hotelBooking.Application.Contracts.Persistence.Master;
using hotelBooking.Application.Features.Master.Command.DeleteRoomAttribute;
using hotelBooking.Application.Features.Master.Queries.GetRoomAttributeDetail;
using hotelBooking.Application.Features.Master.Queries.GetRoomAttributeList;
using hotelBooking.Application.Features.Master.Queries.GetRoomAttributeList.Dto;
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
    public class RoomAttributeRepository : RepositoryBase<RoomAttribute>, IRoomAttributeRepository
    {
        public RoomAttributeRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext){}

        public async Task<int> Delete(DeleteRoomAttributeCommand command)
        {
            try
            {
                string _selectQuery = "Update Master.RoomAttribute set IsDeleted= 1 Where Id = @AttributeId";
                var parameters = new DynamicParameters();
                parameters.Add("AttributeId", command.Id, DbType.Guid);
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

        public async Task<RoomAttributeDto> GetDetails(GetRoomAttributeDetailQuery query)
        {
            try
            {
                string _selectQuery = "SELECT * FROM Master.RoomAttribute Where Id = @AttributeId";
                var parameters = new DynamicParameters();
                parameters.Add("AttributeId", query.Id, DbType.Guid);
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryFirstAsync<RoomAttributeDto>(_selectQuery, parameters));
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<RoomAttributePaginationDto> GetListAsync(GetRoomAttributeListQuery request)
        {
            var data = new RoomAttributePaginationDto(request.PaginationSetting);
            try
            {
                var ord = request.PaginationSetting.OrderBy;
                if (string.IsNullOrWhiteSpace(request.PaginationSetting.OrderBy))
                    ord = "Id";
                var prms = CreateDynamicParameters();
                QueryBuilder query = new QueryBuilder();
                query.Columns = new string[]
                {
                    "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (request.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                   "*",
                };
                query.Table = "Master.RoomAttribute";
                if (!string.IsNullOrWhiteSpace(request.Keyword))
                {
                    query.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.AND,
                        Condition = "(Name Like @Keyword)"
                    });
                    prms.Add("Keyword", "%" + request.Keyword + "%");
                }
                if (request.ActiveStatus > 0)
                {
                    var statusCheck = request.ActiveStatus == 1 ? "1" : "0";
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
                prms.Add("start_row", (request.PaginationSetting.PageNum - 1) * request.PaginationSetting.PageSize + 1);
                prms.Add("end_row", request.PaginationSetting.PageNum * request.PaginationSetting.PageSize);

                using (var connection = CreateConnection())
                {
                    var ds = await connection.QueryMultipleAsync(sql.ToString(), prms, commandType: CommandType.Text);
                    data.AttributeList = ds.Read<RoomAttributeDto>().ToList();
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
