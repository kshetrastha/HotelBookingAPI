using Dapper;
using hotelBooking.Application.Contracts.Persistence.Hotel;
using hotelBooking.Application.Features.Hotel.Queries.GetAmenitiesDetail;
using hotelBooking.Application.Features.Hotel.Queries.GetAmenitiesPaginatedList;
using hotelBooking.Application.Features.Hotel.Queries.GetAmenitiesPaginatedList.Dto;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelAmenitiesList;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.Hotel
{
    public class HotelAmenitiesRepository : RepositoryBase<HotelAmenities>, IHotelAmenitiesRepository
    {
        public RepositoryContext _repositoryContext;
        string _selectQuery = "SELECT * FROM Hotel.HotelAmenities Where HotelDetailsId = @HotelId";

        public HotelAmenitiesRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
            _repositoryContext = repositoryContext;
        }

        public async Task<HotelAmenitiesPaginationDto> GetListAsync(GetAmenitiesPaginatedListQuery model)
        {
            var data = new HotelAmenitiesPaginationDto(model.PaginationSetting);
            try
            {
                var ord = model.PaginationSetting.OrderBy;
                if (string.IsNullOrWhiteSpace(model.PaginationSetting.OrderBy))
                    ord = "ha.Id";
                var prms = CreateDynamicParameters();
                QueryBuilder query = new QueryBuilder();
                query.Columns = new string[]
                {
                    "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (model.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                   "ha.Id, ha.IsPaid,ha.IsProvided, ha.HotelDetailsId,ha.AmenitiesId, ma.Name, hd.Name as HotelName",
                };
                query.Table = "Hotel.HotelAmenities ha";

                query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.InnerJoin,
                    Subject = "Master.Amenities ma",
                    Criteria = "ma.Id = ha.AmenitiesId"
                });
                query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.InnerJoin,
                    Subject = "Hotel.HotelDetails hd",
                    Criteria = "hd.Id = ha.HotelDetailsId"
                });

                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(ha.HotelDetailsId = @HotelId)"
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(ha.IsActive = 1 and ha.IsDeleted = 0)"
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(ma.IsActive = 1 and ma.IsDeleted = 0)"
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(hd.IsActive = 1 and hd.IsDeleted = 0)"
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
                    data.AnemitiesList = ds.Read<HotelAmenitiesDto>().ToList();
                    data.PaginationSetting.TotalRows = ds.Read<int>().Single();
                }
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<HotelAmenitiesDto> GetHotelAmenitiesByIdAsync(GetAmenitiesDetailQuery model)
        {
            try
            {
                _selectQuery += " and Id=@Id";
                var parameters = new DynamicParameters();
                parameters.Add("HotelId", model.HotelId, DbType.Guid);
                parameters.Add("Id", model.AnemitiesId, DbType.Guid);
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryAsync<HotelAmenitiesDto>(_selectQuery, parameters)).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task AddUpdateBasedOnCondition(IEnumerable<HotelAmenities> model)
        {
            foreach (var modelItem in model)
            {
                var data = await _repositoryContext.HotelAmenities
                    .FirstOrDefaultAsync(x => x.AmenitiesId == modelItem.AmenitiesId && x.HotelDetailsId == modelItem.HotelDetailsId);
                if (data != null)
                {
                    data.Price = modelItem.Price;
                    data.IsPaid = modelItem.IsPaid;
                    data.IsProvided = modelItem.IsProvided;
                    Update(data);
                }
                else
                    Create(modelItem);
            }
        }

        public async Task<List<HotelAmenitiesDto>> GetAmenities(GetHotelAmenitiesListQuery model)
        {
            QueryBuilder _query = new QueryBuilder();
            QueryBuilder _query1 = new QueryBuilder();
            var _queryParameters = CreateDynamicParameters();
            _query.Columns = new string[]
            {
              "ma.Name, ma.Id AS AmenitiesId,ha.Id,ha.IsProvided,ha.IsPaid,ha.Price,ha.HotelDetailsId,hd.Name AS HotelName"
            };
            _query.Table = $"Master.Amenities ma ";
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"Hotel.HotelAmenities ha ",
                Criteria = "ma.Id = ha.AmenitiesId "
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"Hotel.HotelDetails hd ",
                Criteria = "hd.Id = ha.HotelDetailsId "
            });

            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "ma.IsActive = 1 AND ma.IsDeleted = 0"
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "ha.HotelDetailsId = @hotelId"
            });


            _query1.Columns = new string[]
             {
              "ma.Name,ma.Id AS AmenitiesId,NULL AS Id,NULL AS IsProvided,NULL AS IsPaid, NULL AS Price,NULL AS HotelDetailsId,NULL AS HotelName"
             };
            _query1.Table = $" Master.Amenities ma ";

            _query1.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "ma.IsActive = 1 AND ma.IsDeleted = 0 "
            });
            _query1.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "NOT EXISTS (SELECT 1 FROM Hotel.HotelAmenities ha WHERE ma.Id = ha.AmenitiesId AND ha.HotelDetailsId = @hotelId)"
            });

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());
            sql.AppendLine("UNION ");
            sql.AppendLine(_query1.BuildQuery());
            _queryParameters.Add("hotelId", model.HotelId, DbType.Guid);
            using (var connection = CreateConnection())
            {
                return (await connection.QueryAsync<HotelAmenitiesDto>(sql.ToString(), _queryParameters)).ToList();
            }
        }
    }
}
