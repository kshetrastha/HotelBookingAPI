using Dapper;
using hotelBooking.Application.Contracts.Persistence.Destination;
using hotelBooking.Application.Exceptions;
using hotelBooking.Application.Features.Destination.Queries.PopularDestinationPaginated;
using hotelBooking.Application.Features.Destination.Queries.PopularDestinationPaginated.Dto;
using hotelBooking.Domain.Entities.Destination.DatabaseModel;
using hotelBooking.Domain.Entities.Destination.DataTransferObjects;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace hotelBooking.Infrastructure.Repositories.Destination
{
    public class PopularDestinationRepository : RepositoryBase<PopularDestiation>, IPopularDestinationRepository
    {
        private readonly IConfiguration configuration;
        private readonly RepositoryContext repositoryContext;

        public PopularDestinationRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
            this.configuration = configuration;
            this.repositoryContext = repositoryContext;
        }

        public async Task<PopularDestinationDto> GetDetail(Guid Id)
        {
            var data = await FindByCondition(x => x.Id == Id, false)
                .Include(x => x.LocalWeather).Include(x => x.BestVisitTime).Include(x => x.Country)
                .Include(x => x.State).Select(x =>
                new PopularDestinationDto()
                {
                    Id = x.Id,
                    CountryId = x.CountryId,
                    Country = x.Country.CountryName,
                    StateId = x.StateId,
                    State = x.State.Name,
                    Description = x.Description,
                    Visiting = x.Visiting,
                    CulturalExp = x.CulturalExp,
                    Tips = x.Tips,
                    GettingThere = x.GettingThere,
                    TimeZone = x.TimeZone,
                    Currency = x.Currency,
                    Conversion = x.Conversion,
                    LocalWeather = x.LocalWeather.Where(x => !x.IsDeleted).Select(lw => new LocalWeatherDto()
                    {
                        Id = lw.Id,
                        EndMonth = lw.EndMonth,
                        EndTemp = lw.EndTemp,
                        PopularDestiationId = lw.PopularDestiationId,
                        StartMonth = lw.StartMonth,
                        StartTemp = lw.StartTemp,
                    }).ToList(),
                    BestVisitTime = x.BestVisitTime.Where(x => !x.IsDeleted).Select(bvt => new BestVisitTimeDto()
                    {
                        PopularDestiationId = bvt.PopularDestiationId,
                        Description = bvt.Description,
                        Id = bvt.Id,
                        Month = bvt.Month,
                    }).ToList()
                }).FirstOrDefaultAsync();
            return data;
        }

        public async Task<PopularDestinationPaginationDto> GetListAsync(PopularDestinationPaginatedQuery model)
        {
            PopularDestinationPaginationDto data = new(model.PaginationSetting);
            try
            {
                var ord = model.PaginationSetting.OrderBy;
                QueryBuilder _query = new QueryBuilder();
                if (string.IsNullOrWhiteSpace(model.PaginationSetting.OrderBy))
                    ord = "tpd.CreatedDate";
                var _queryParameters = CreateDynamicParameters();
                _query.Columns = new string[]{
                    "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (model.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                    "tpd.Id, co.CountryName as Country, tpd.CountryId, st.Name as State,tpd.IsActive, tpd.StateId,tpd.Description,CONCAT(@OriginURL,files.FileURL) as ImageURL"
                };
                _query.Table = "Tour.PopularDestiation tpd ";
                _query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.InnerJoin,
                    Subject = $"Region.Country co ",
                    Criteria = "tpd.CountryId = co.Id "
                });
                _query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.InnerJoin,
                    Subject = $"Region.[State] st ",
                    Criteria = "tpd.StateId = st.Id "
                });
                _query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.LeftJoin,
                    Subject = @$"(SELECT * FROM (SELECT 
	                                    fm.TargetId,
	                                    fd.FileURL,
	                                    fd.ContentType,
	                                    ROW_NUMBER() OVER (PARTITION BY fm.TargetId ORDER BY fd.CreatedDate) AS rn
                                    FROM 
	                                    Media.FileMapping fm
                                    JOIN Media.FileDetail fd 
	                                    ON fm.FileDetailId = fd.Id
                                    WHERE 
	                                    fm.IsDeleted = 0 
	                                    AND fd.IsDeleted = 0) img where rn=1) files",
                    Criteria = "tpd.Id = files.TargetId"
                });
                if (model.Id != null && model.Id != new Guid())
                    _query.Conditions.Add(new QueryCondition()
                    {
                        Condition = $"tpd.Id != '{model.Id.Value}'",
                        Operation = Logic.AND
                    });

                StringBuilder sql = new StringBuilder();
                _queryParameters.Add("OriginURL", model.Origin + "/", DbType.String);
                sql.AppendLine(";WITH PAGED AS (");
                sql.AppendLine(_query.BuildQuery());
                sql.AppendLine(")");
                sql.AppendLine("SELECT * FROM PAGED WHERE SNO BETWEEN @start_row AND @end_row;");
                sql.AppendLine(_query.BuildCountQuery());
                _queryParameters.Add("start_row", (model.PaginationSetting.PageNum - 1) * model.PaginationSetting.PageSize + 1);
                _queryParameters.Add("end_row", model.PaginationSetting.PageNum * model.PaginationSetting.PageSize);
                using (var connection = CreateConnection())
                {
                    var ds = await connection.QueryMultipleAsync(sql.ToString(), _queryParameters, commandType: CommandType.Text);
                    data.DataList = ds.Read<PopularDestinationListDto>().ToList();
                    data.PaginationSetting.TotalRows = ds.Read<int>().Single();
                }
            }
            catch (Exception ex)
            {
                throw new NotFoundException(ex.Message);
            }
            return data;
        }

        public async Task<Guid> AddUpdate(PopularDestiation model)
        {
            if (model.Id == new Guid())
                await AddAsync(model);
            else
            {
                Update(model);
                var localWeather = repositoryContext.LocalWeather.Where(x => x.PopularDestiationId == model.Id
                    && !model.LocalWeather.Select(y => y.Id).Contains(x.Id)).ToList();
                foreach (var item in localWeather)
                {
                    item.IsDeleted = true;
                }
                repositoryContext.LocalWeather.UpdateRange(localWeather);

                var bestVisitTime = repositoryContext.BestVisitTime.Where(x => x.PopularDestiationId == model.Id
                   && !model.BestVisitTime.Select(y => y.Id).Contains(x.Id)).ToList();
                foreach (var item in bestVisitTime)
                {
                    item.IsDeleted = true;
                }
                repositoryContext.BestVisitTime.UpdateRange(bestVisitTime);
            }
            await repositoryContext.SaveChangesAsync();
            return model.Id;
        }

        public async Task<List<TopDestinationDto>> GetTopDestination(string Origin)
        {
            List<TopDestinationDto> data = new();
            try
            {
                QueryBuilder _query = new QueryBuilder();
                var _queryParameters = CreateDynamicParameters();
                _query.Columns = new string[]{
                    "hd.Id as HotelDetailsId, hd.Name as HotelName, ha.City,CONCAT(@OriginURL,files.FileURL) as FileURL,ROW_NUMBER() OVER (PARTITION BY ha.City ORDER BY NEWID()) AS rn"
                };
                _query.Table = "Hotel.HotelDetails hd ";
                _query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.InnerJoin,
                    Subject = $"Hotel.HotelAddress ha ",
                    Criteria = "hd.Id = ha.HotelDetailsId "
                });
                _query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.InnerJoin,
                    Subject = @$"(SELECT * FROM (SELECT 
	                                    fm.TargetId,
	                                    fd.FileURL,
	                                    fd.ContentType,
	                                    ROW_NUMBER() OVER (PARTITION BY fm.TargetId ORDER BY fd.CreatedDate) AS rn
                                    FROM 
	                                    Media.FileMapping fm
                                    JOIN Media.FileDetail fd 
	                                    ON fm.FileDetailId = fd.Id
                                    WHERE 
	                                    fm.IsDeleted = 0 
	                                    AND fd.IsDeleted = 0) img where rn=1) files",
                    Criteria = "hd.Id = files.TargetId"
                });

                StringBuilder sql = new StringBuilder();
                sql.AppendLine(";WITH HotelData AS (");
                sql.AppendLine(_query.BuildQuery());
                sql.AppendLine(")");
                sql.AppendLine(@"SELECT TOP 6 HotelDetailsId,HotelName, City, FileURL FROM HotelData WHERE rn = 1 ORDER BY NEWID();");
                _queryParameters.Add("OriginURL", Origin + "/", DbType.String);
                using (var connection = CreateConnection())
                {
                    var ds = await connection.QueryMultipleAsync(sql.ToString(), _queryParameters, commandType: CommandType.Text);
                    data = ds.Read<TopDestinationDto>().ToList();
                }
            }
            catch (Exception ex)
            {
                throw new NotFoundException(ex.Message);
            }
            return data;
        }
    }
}
