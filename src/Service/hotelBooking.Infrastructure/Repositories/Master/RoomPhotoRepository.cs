using Dapper;
using hotelBooking.Application.Contracts.Persistence.Master;
using hotelBooking.Application.Features.Master.Command.DeleteRoomPhoto;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Domain.Entities.Master.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using hotelBooking.Application.Features.Master.Queries.GetRoomPhotoList.Dto;
using hotelBooking.Application.Features.Master.Queries.GetRoomPhotoList;
using hotelBooking.Application.Features.Master.Queries.GetRoomPhotoDetails;
using hotelBooking.Application.Features.Master.Queries.GetAllRoomPhoto.Model;
using hotelBooking.Application.Features.Master.Queries.GetAllRoomPhoto;

namespace hotelBooking.Infrastructure.Repositories.Master
{
    public class RoomPhotoRepository: RepositoryBase<RoomPhoto>, IRoomPhotoRepository
    {
        public RoomPhotoRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {

        }
        public async Task<int> Delete(DeleteRoomPhotoCommand model)
        {
            try
            {
                string _selectQuery = "Update Master.RoomPhoto set IsDeleted=1 Where Id = @RoomPhotoId";
                var parameters = new DynamicParameters();
                parameters.Add("RoomPhotoId", model.Id, DbType.Guid);
                using (var connection = CreateConnection())
                {
                    return (await connection.ExecuteAsync(_selectQuery, parameters));
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<RoomPhotoPaginationDto> GetListAsync(GetRoomPhotoListQuery model)
        {
            var data = new RoomPhotoPaginationDto(model.PaginationSetting);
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
                query.Table = "Master.RoomPhoto";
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
                    data.RoomPhotoList = ds.Read<RoomPhotoDto>().ToList();
                    data.PaginationSetting.TotalRows = ds.Read<int>().Single();
                }
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<RoomPhotoDto> GetDetail(GetRoomPhotoDetailQuery model)
        {
            try
            {
                string _selectQuery = "SELECT * FROM Master.RoomPhoto Where Id = @RoomPhotoId";
                var parameters = new DynamicParameters();
                parameters.Add("RoomPhotoId", model.Id, DbType.Guid);
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryFirstAsync<RoomPhotoDto>(_selectQuery, parameters));
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public async Task<List<BasicRoomPhotoDto>> GetAllAsync(GetAllRoomPhotoQuery model)
        {
            try
            {
                string _selectQuery = "SELECT Id,Name FROM Master.RoomPhoto Where IsDeleted = 0 and IsActive =1";
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryAsync<BasicRoomPhotoDto>(_selectQuery)).ToList();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
