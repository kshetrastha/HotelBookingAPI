using AutoMapper;
using Dapper;
using hotelBooking.Application.Contracts.Persistence.HotelRates;
using hotelBooking.Application.Features.HotelRates.Queries.GetMarketRestriction;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.HotelRates
{
    public class MarketRestrictionRepository : RepositoryBase<MarketRestriction>, IMarketRestrictionRepository
    {
        private readonly RepositoryContext _repositoryContext;

        public MarketRestrictionRepository(IConfiguration configuration, RepositoryContext repositoryContext, IMapper mapper) : base(configuration, repositoryContext)
        {
            _repositoryContext = repositoryContext;
        }

        public async Task AddNewData(Guid ratePlanId)
        {
            List<MarketRestriction> newRestrictions = new();
            QueryBuilder _query = new();
            _query.Columns = new string[]
            {
                $"hgn.Id as GroupNameId, 0 as Surcharge,cast('{ratePlanId}'as uniqueidentifier) as RatePlanId,1 as IsSelected"
            };
            _query.Table = $"Hotel.GroupName hgn";
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"(Select * from HotelRate.RatePlan where Id ='{ratePlanId}') rp",
                Criteria = "hgn.HotelDetailsId = rp.HotelDetailsId"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"(Select * from HotelRate.MarketRestriction where RatePlanId='{ratePlanId}') hmr",
                Criteria = "hgn.Id = hmr.GroupNameId"
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "hmr.Id is null"
            });
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());
            using (var connection = CreateConnection())
            {
                newRestrictions = (await connection.QueryAsync<MarketRestriction>(sql.ToString())).ToList();
            }
            if (newRestrictions != null && newRestrictions.Any())
            {
                await AddRangeAsync(newRestrictions);
                await _repositoryContext.SaveChangesAsync();
            }
        }

        public async Task<List<MarketRestrictionDto>> GetList(GetMarketRestrictionQuery request)
        {
            QueryBuilder _query = new();
            _query.Columns = new string[]
            {
                $"hmr.Id,hmr.GroupNameId, hmr.IsSelected ,hmr.Surcharge, hmr.IsSurchargePercentage, hmr.RatePlanId, hgn.Name "
            };
            _query.Table = $"HotelRate.MarketRestriction hmr";
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Hotel.GroupName hgn",
                Criteria = "hgn.Id = hmr.GroupNameId"
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"hmr.RatePlanId='{request.RatePlanId}'"
            });
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());
            using (var connection = CreateConnection())
            {
                return (await connection.QueryAsync<MarketRestrictionDto>(sql.ToString())).ToList();
            }
        }
    }
}
