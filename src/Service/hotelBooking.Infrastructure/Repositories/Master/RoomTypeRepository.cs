using Dapper;
using hotelBooking.Application.Contracts.Persistence.Master;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.Master.Command.DeleteMasterRoomType;
using hotelBooking.Application.Features.Master.Queries.GetMasterRoomTypeDetail;
using hotelBooking.Application.Features.Master.Queries.GetMasterRoomTypeList;
using hotelBooking.Application.Features.Master.Queries.GetMasterRoomTypeList.Dto;
using hotelBooking.Application.Features.Master.Queries.GetRoomTypeDropdown;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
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
    internal class RoomTypeRepository : RepositoryBase<RoomType>, IRoomTypeRepository
    {
        public RoomTypeRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
        }

        public async Task<int> DeleteRoomType(DeleteMasterRoomTypeCommand command)
        {
            try
            {
                string _selectQuery = "Update Master.RoomType set IsDeleted= 1 Where Id = @RoomTypeId";
                var parameters = new DynamicParameters();
                parameters.Add("RoomTypeId", command.Id, DbType.Guid);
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

        public async Task<RoomTypeDto> GetDetails(GetMasterRoomTypeDetailQuery query)
        {
            try
            {
                string _selectQuery = "SELECT * FROM Master.RoomType Where Id = @RoomTypeId";
                var parameters = new DynamicParameters();
                parameters.Add("RoomTypeId", query.Id, DbType.Guid);
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryFirstAsync<RoomTypeDto>(_selectQuery, parameters));
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        //public async Task<List<ParentDropdownModel>> GetDropdowns(GetRoomTypeDropdownQuery query)
        //{
        //    try
        //    {
        //        string _selectQuery = @"SELECT mrt.Id,mrt.Name as Name
        //                                FROM Master.RoomType mrt
        //                                LEFT JOIN Hotel.HotelRoomType hrt ON mrt.Id = hrt.RoomTypeId
        //                                LEFT JOIN Hotel.HotelDetails hd ON hrt.HotelDetailsId = hd.Id
        //                                WHERE hd.Id <> @HotelId OR hd.Id IS NULL
        //                                and mrt.IsActive= 1 and mrt.IsDeleted =0;";
        //        var parameters = new DynamicParameters();
        //        parameters.Add("HotelId", query.HotelId, DbType.Guid);
        //        using var connection = CreateConnection();
        //        return (await connection.QueryAsync<ParentDropdownModel>(_selectQuery, parameters)).ToList();
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        //}  
        public async Task<List<ParentDropdownModel>> GetDropdown(GetRoomTypeDropdownQuery request)
        {
            try
            {
                QueryBuilder query = new();
                var parameters = CreateDynamicParameters();
                query.Columns = new[]
                {
                "mrt.Id,mrt.Name as Name"
                };
                query.Table = " Master.RoomType mrt ";

                query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.LeftJoin,
                    Subject = "Hotel.HotelRoomType hrt",
                    Criteria = "mrt.Id = hrt.RoomTypeId "
                });
                query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.LeftJoin,
                    Subject = " Hotel.HotelDetails hd ",
                    Criteria = "hrt.HotelDetailsId = hd.Id"
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(hd.Id <> @HotelId OR hd.Id IS NULL)"
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "mrt.IsActive= 1"
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "mrt.IsDeleted =0;"
                });

                parameters.Add("HotelId", request.HotelId, DbType.Guid);

                StringBuilder sql = new StringBuilder();
                sql.AppendLine(query.BuildQuery());
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryAsync<ParentDropdownModel>(sql.ToString(), parameters)).ToList();

                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<RoomTypePaginationDto> GetListAsync(GetMasterRoomTypeListQuery model)
        {
            var data = new RoomTypePaginationDto(model.PaginationSetting);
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
                query.Table = "Master.RoomType";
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
                    data.RoomTypeList = ds.Read<RoomTypeDto>().ToList();
                    data.PaginationSetting.TotalRows = ds.Read<int>().Single();
                }
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
