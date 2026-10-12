using Dapper;
using hotelBooking.Application.Contracts.Persistence.HotelRoom;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomAmenities;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomAmenities.Dto;
using hotelBooking.Application.Features.HotelRoom.Queries.RoomAmenitiesList;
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
    public class HotelRoomAmenitiesRepository : RepositoryBase<HotelRoomAmenities>, IHotelRoomAmenitiesRepository
    {
        public RepositoryContext _repositoryContext;

        public HotelRoomAmenitiesRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
            _repositoryContext = repositoryContext;
        }

        public async Task AddUpdateBasedOnCondition(IEnumerable<HotelRoomAmenities> model)
        {
            foreach (var modelItem in model)
            {
                var data = await _repositoryContext.HotelRoomAmenities.FirstOrDefaultAsync(x => x.HotelRoomTypeId == modelItem.HotelRoomTypeId
                && x.RoomAmenitiesId == modelItem.RoomAmenitiesId);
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

        public async Task<List<HotelRoomAmenitiesDto>> GetList(RoomAmenitiesListQuery query)
        {

            QueryBuilder _query = new QueryBuilder();
            QueryBuilder _query1 = new QueryBuilder();
            var _queryParameters = CreateDynamicParameters();

            _query.Columns = new string[]
            {
              "mra.Name,mra.Id AS RoomAmenitiesId,hra.Id, hra.IsProvided,hra.IsPaid,hra.Price,hra.HotelRoomTypeId"
            };
            _query.Table = $" Master.RoomAmenities mra ";
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $" Hotel.HotelRoomAmenities hra",
                Criteria = "mra.Id = hra.RoomAmenitiesId "
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $" Hotel.HotelRoomType hrt",
                Criteria = "hra.HotelRoomTypeId =hrt.Id"
            });

            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "mra.IsActive = 1 AND mra.IsDeleted = 0"
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "hra.HotelRoomTypeId = @roomTypeId"
            });


            _query1.Columns = new string[]
             {
              " mra.Name,mra.Id AS RoomAmenitiesId,NULL AS Id,NULL AS IsProvided,NULL AS IsPaid,NULL AS Price,NULL AS HotelRoomTypeId"
             };
            _query1.Table = $" Master.RoomAmenities mra ";

            _query1.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "mra.IsActive = 1 AND mra.IsDeleted = 0"
            });
            _query1.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "NOT EXISTS (SELECT 1 FROM Hotel.HotelRoomAmenities hra join Hotel.HotelRoomType hrt on hra.HotelRoomTypeId = hrt.Id WHERE mra.Id = hra.RoomAmenitiesId AND hra.HotelRoomTypeId = @roomTypeId)"
            });

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());
            sql.AppendLine("UNION ");
            sql.AppendLine(_query1.BuildQuery());
            _queryParameters.Add("roomTypeId", query.RoomTypeId, DbType.Guid);
            using (var connection = CreateConnection())
            {
                return (await connection.QueryAsync<HotelRoomAmenitiesDto>(sql.ToString(), _queryParameters)).ToList();
            }
        }

        public async Task<HotelRoomAmenitiesPaginationDto> GetListAsync(GetHotelRoomAmenitiesQuery model)
        {
            var data = new HotelRoomAmenitiesPaginationDto(model.PaginationSetting);
            try
            {
                var ord = model.PaginationSetting.OrderBy;
                if (string.IsNullOrWhiteSpace(model.PaginationSetting.OrderBy))
                    ord = "hra.Id";
                var prms = CreateDynamicParameters();
                QueryBuilder query = new QueryBuilder();
                query.Columns = new string[]
                {
                    "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (model.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                   "hra.Id, hra.IsPaid,hra.IsProvided, hrt.HotelDetailsId,hra.RoomAmenitiesId, mra.Name as AmenitiesName, mrt.Name as RoomTypeName",
                };
                query.Table = "Hotel.HotelRoomAmenities hra";

                query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.InnerJoin,
                    Subject = "Hotel.HotelRoomType hrt",
                    Criteria = "hrt.Id = hra.HotelRoomTypeId"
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
                    Subject = "Master.RoomAmenities mra",
                    Criteria = "mra.Id = hra.RoomAmenitiesId"
                });

                if (!string.IsNullOrWhiteSpace(model.Keyword))
                {
                    query.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.AND,
                        Condition = "(mra.Name Like @Keyword)"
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
                    Condition = "(hrt.IsActive = 1 and hrt.IsDeleted=0)"
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(hra.IsActive = 1 and hra.IsDeleted=0)"
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(mrt.IsActive = 1 and mrt.IsDeleted=0)"
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(mra.IsActive = 1 and mra.IsDeleted=0)"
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
                    data.AmenitiesList = ds.Read<HotelRoomAmenitiesDto>().ToList();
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
