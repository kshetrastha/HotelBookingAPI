using Dapper;
using hotelBooking.Application.Contracts.Persistence.HotelRoom;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomFacilities;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomFacilities.Dto;
using hotelBooking.Application.Features.HotelRoom.Queries.RoomFacilitiesList;
using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.HotelRoom
{
    public class HotelRoomFacilitiesRepository : RepositoryBase<HotelRoomFacilities>, IHotelRoomFacilitiesRepository
    {
        public RepositoryContext _repositoryContext;

        public HotelRoomFacilitiesRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
            _repositoryContext = repositoryContext;
        }

        public async Task AddUpdateBasedOnCondition(IEnumerable<HotelRoomFacilities> model)
        {
            foreach (var modelItem in model)
            {
                var data = await _repositoryContext.HotelRoomFacilities.FirstOrDefaultAsync(x => x.HotelRoomTypeId == modelItem.HotelRoomTypeId
                && x.RoomFacilitiesId == modelItem.RoomFacilitiesId);
                if (data != null)
                {
                    data.Price = modelItem.Price;
                    data.IsPaid = modelItem.IsPaid;
                    data.IsProvided = modelItem.IsProvided;
                    Update(data);
                }
                else
                {
                    Create(modelItem);
                }
            }
        }

        public async Task<List<HotelRoomFacilitiesDto>> GetList(RoomFacilitiesListQuery query)
        {
            QueryBuilder _query = new QueryBuilder();
            QueryBuilder _query1 = new QueryBuilder();
            var _queryParameters = CreateDynamicParameters();

            _query.Columns = new string[]
            {
              "mrf.Name,mrf.Id AS RoomFacilitiesId,hrf.Id,hrf.IsProvided,hrf.IsPaid,hrf.Price,hrf.HotelRoomTypeId"
            };
            _query.Table = $"  Master.RoomFacilities mrf ";
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $" Hotel.HotelRoomFacilities hrf",
                Criteria = "mrf.Id = hrf.RoomFacilitiesId "
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $" Hotel.HotelRoomType hrt ",
                Criteria = "hrf.HotelRoomTypeId = hrt.Id"
            });

            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "mrf.IsActive = 1 AND mrf.IsDeleted = 0"
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "hrf.HotelRoomTypeId = @roomTypeId"
            });


            _query1.Columns = new string[]
             {
              " mrf.Name,mrf.Id AS RoomFacilitiesId,NULL AS Id,NULL AS IsProvided,NULL AS IsPaid,NULL AS Price,NULL AS HotelRoomTypeId"
             };
            _query1.Table = $" Master.RoomFacilities mrf ";

            _query1.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "mrf.IsActive = 1 AND mrf.IsDeleted = 0"
            });
            _query1.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "NOT EXISTS (SELECT 1 FROM Hotel.HotelRoomFacilities hrf join Hotel.HotelRoomType hrt on hrf.HotelRoomTypeId = hrt.Id WHERE mrf.Id = hrf.RoomFacilitiesId AND hrf.HotelRoomTypeId = @roomTypeId)"
            });

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());
            sql.AppendLine("UNION ");
            sql.AppendLine(_query1.BuildQuery());
            _queryParameters.Add("roomTypeId", query.RoomTypeId, DbType.Guid);
            using (var connection = CreateConnection())
            {
                return (await connection.QueryAsync<HotelRoomFacilitiesDto>(sql.ToString(), _queryParameters)).ToList();
            }
        }
        public async Task<HotelRoomFacilitiesPaginationDto> GetListAsync(GetHotelRoomFacilitiesQuery model)
        {
            var data = new HotelRoomFacilitiesPaginationDto(model.PaginationSetting);
            try
            {
                var ord = model.PaginationSetting.OrderBy;
                if (string.IsNullOrWhiteSpace(model.PaginationSetting.OrderBy))
                    ord = "hrf.Id";
                var prms = CreateDynamicParameters();
                QueryBuilder query = new QueryBuilder();
                query.Columns = new[]
                {
                    "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (model.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                   "hrf.Id, hrf.IsPaid,hrf.IsProvided,hrf.Price,hrf.RoomFacilitiesId,hrt.HotelDetailsId, mrf.Name, mrt.Name as RoomTypeName",
                };
                query.Table = "Hotel.HotelRoomFacilities hrf";

                query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.InnerJoin,
                    Subject = "Hotel.HotelRoomType hrt",
                    Criteria = "hrt.Id = hrf.HotelRoomTypeId"
                });                
                query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.InnerJoin,
                    Subject = "Master.RoomType mrt",
                    Criteria = "mrt.Id = hrt.RoomTypeId"
                });                
                query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.InnerJoin,
                    Subject = "Master.RoomFacilities mrf",
                    Criteria = "mrf.Id = hrf.RoomFacilitiesId"
                });

                if (!string.IsNullOrWhiteSpace(model.Keyword))
                {
                    query.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.AND,
                        Condition = "(mrf.Name Like @Keyword)"
                    });
                    prms.Add("Keyword", "%" + model.Keyword + "%");
                }

                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(hrt.HotelDetailsId = @HotelId)"
                });

                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(hrf.IsActive = 1 and hrf.IsDeleted=0)"
                });                
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(hrt.IsActive = 1 and hrt.IsDeleted=0)"
                });                
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(mrt.IsActive = 1 and mrt.IsDeleted=0)"
                });                
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(mrf.IsActive = 1 and mrf.IsDeleted=0)"
                });
                prms.Add("HotelId", model.HotelId, DbType.Guid);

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
                    data.Facilities = ds.Read<HotelRoomFacilitiesDto>().ToList();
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
