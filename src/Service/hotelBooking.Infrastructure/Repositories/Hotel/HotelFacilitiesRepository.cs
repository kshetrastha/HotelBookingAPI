using Dapper;
using hotelBooking.Application.Contracts.Persistence.Hotel;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelFacilitiesList;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelFacilitiesList.Dto;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelFacilities;
using Microsoft.EntityFrameworkCore;

namespace hotelBooking.Infrastructure.Repositories.Hotel
{
    public class HotelFacilitiesRepository : RepositoryBase<HotelFacilities>, IHotelFacilitiesRepository
    {
        public RepositoryContext _repositoryContext;

        public HotelFacilitiesRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
            _repositoryContext = repositoryContext;
        }

        public async Task AddUpdateBasedOnCondition(IEnumerable<HotelFacilities> model)
        {
            foreach (var modelItem in model)
            {
                var data = await _repositoryContext.HotelFacilities
                    .FirstOrDefaultAsync(x => x.FacilitiesId == modelItem.FacilitiesId && x.HotelDetailsId == modelItem.HotelDetailsId);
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

        public async Task<List<HotelFacilitiesDto>> GetFacilities(GetHotelFacilitiesQuery model)
        {
            QueryBuilder _query = new QueryBuilder();
            QueryBuilder _query1 = new QueryBuilder();
            var _queryParameters = CreateDynamicParameters();
            _query.Columns = new string[]
            {
              "mf.Name,mf.Id AS FacilitiesId,hf.Id,hf.IsProvided,hf.IsPaid,hf.Price,hf.HotelDetailsId,hd.Name AS HotelName"
            };
            _query.Table = $"Master.Facilities mf ";
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"Hotel.HotelFacilities hf ",
                Criteria = "mf.Id = hf.FacilitiesId "
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"Hotel.HotelDetails hd ",
                Criteria = "hd.Id = hf.HotelDetailsId "
            });

            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "mf.IsActive = 1 AND mf.IsDeleted = 0"
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "hf.HotelDetailsId = @hotelId"
            });


            _query1.Columns = new string[]
             {
              " mf.Name,mf.Id AS FacilitiesId,NULL AS Id,NULL AS IsProvided,NULL AS IsPaid,NULL AS Price,NULL AS HotelDetailsId,NULL AS HotelName"
             };
            _query1.Table = $" Master.Facilities mf ";

            _query1.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "mf.IsActive = 1 AND mf.IsDeleted = 0 "
            });
            _query1.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "NOT EXISTS (SELECT 1 FROM Hotel.HotelFacilities hf WHERE mf.Id = hf.FacilitiesId AND hf.HotelDetailsId = @hotelId)"
            });

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());
            sql.AppendLine("UNION ");
            sql.AppendLine(_query1.BuildQuery());

            _queryParameters.Add("hotelId", model.HotelId, DbType.Guid);
            using (var connection = CreateConnection())
            {
                return (await connection.QueryAsync<HotelFacilitiesDto>(sql.ToString(), _queryParameters)).ToList();
            }
        }

        public async Task<HotelFacilitiesPaginationDto> GetListAsync(GetHotelFacilitiesListQuery model)
        {
            var data = new HotelFacilitiesPaginationDto(model.PaginationSetting);
            try
            {
                var ord = model.PaginationSetting.OrderBy;
                if (string.IsNullOrWhiteSpace(model.PaginationSetting.OrderBy))
                    ord = "hf.Id";
                var prms = CreateDynamicParameters();
                QueryBuilder query = new QueryBuilder();
                query.Columns = new string[]
                {
                    "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (model.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                   "mf.Name, hf.FacilitiesId, hf.Id, hf.IsProvided, hf.IsPaid, hf.Price, hf.HotelDetailsId, hd.Name as HotelName",
                };
                query.Table = "Hotel.HotelFacilities hf";

                query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.InnerJoin,
                    Subject = "Master.Facilities mf",
                    Criteria = "mf.Id = hf.FacilitiesId"
                });
                query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.InnerJoin,
                    Subject = "Hotel.HotelDetails hd",
                    Criteria = "hd.Id = hf.HotelDetailsId"
                });

                if (!string.IsNullOrWhiteSpace(model.Keyword))
                {
                    query.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.AND,
                        Condition = "(mf.Name Like @Keyword)"
                    });
                    prms.Add("Keyword", "%" + model.Keyword + "%");
                }

                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(hf.HotelDetailsId = @HotelId)"
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(hf.IsActive = 1 and hf.IsDeleted = 0)"
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(mf.IsActive = 1 and mf.IsDeleted = 0)"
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
                    data.HotelFacilitiesList = ds.Read<HotelFacilitiesDto>().ToList();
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
