using AutoMapper;
using Dapper;
using hotelBooking.Application.Contracts.Persistence.HotelRates;
using hotelBooking.Application.Features.HotelRates.Command.DeleteHotelRestriction;
using hotelBooking.Application.Features.HotelRates.Command.UpdateRestrictionList;
using hotelBooking.Application.Features.HotelRates.Queries.GetHotelCancellation.Model;
using hotelBooking.Application.Features.HotelRates.Queries.GetHotelRestriction;
using hotelBooking.Application.Features.HotelRates.Queries.GetRestrictionDetail;
using hotelBooking.Application.Features.HotelRates.Queries.GetRestrictionListDetail;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using hotelBooking.Domain.Entities.RoomRates.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.HotelRates
{
    public class HotelRestrictionRepository : RepositoryBase<HotelRestriction>, IHotelRestrictionRepository
    {
        private readonly IMapper _mapper;

        public HotelRestrictionRepository(IConfiguration configuration, RepositoryContext repositoryContext, IMapper mapper) : base(configuration, repositoryContext)
        {
            _mapper = mapper;
        }

        public async Task<HotelRestrictionDetailModel> GetDetail(GetRestrictionDetailQuery request)
        {
            QueryBuilder _query = new();
            var _queryParameters = CreateDynamicParameters();
            _query.Columns = new string[]
            {
                "hrr.Id, hrr.Name ,hrr.StartDate ,hrr.EndDate ,hrr.SelectedDays ,hrr.DaysBeforeArrival," +
                "hrr.DaysWithinArrival, hrr.MinNight, hrr.MinRoom, hrr.MaxRoom, hrr.MinAdult,hrr.MinChild," +
                "hrr.RatePlanId, hrr.HotelRoomTypeId, hrt.Name as RoomTypeName"
            };
            _query.Table = $"HotelRate.Restriction hrr";
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Hotel.HotelRoomType hrt",
                Criteria = "hrr.HotelRoomTypeId = hrt.Id"
            });

            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "hrr.Id = @Id"
            });
            _queryParameters.Add("Id", request.Id, DbType.Guid);

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());

            using (var connection = CreateConnection())
            {
                return (await connection.QueryFirstAsync<HotelRestrictionDetailModel>(sql.ToString(), _queryParameters));
            }
        }

        public async Task<List<HotelRestrictionDetailModel>> GetList(GetHotelRestrictionQuery request)
        {
            QueryBuilder _query = new();
            var _queryParameters = CreateDynamicParameters();
            _query.Columns = new string[]
            {
                "hrr.Id, hrr.Name ,hrr.StartDate ,hrr.EndDate ,hrr.SelectedDays ,hrr.DaysBeforeArrival," +
                "hrr.DaysWithinArrival, hrr.MinNight, hrr.MinRoom, hrr.MaxRoom, hrr.MinAdult,hrr.MinChild," +
                "hrr.RatePlanId, hrr.HotelRoomTypeId, hrt.Name as RoomTypeName"
            };
            _query.Table = $"HotelRate.Restriction hrr";
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Hotel.HotelRoomType hrt",
                Criteria = "hrr.HotelRoomTypeId = hrt.Id"
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "hrr.RatePlanId = @RatePlanId"
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "hrr.IsDeleted = 0"
            });
            _queryParameters.Add("RatePlanId", request.RatePlanId, DbType.Guid);

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());

            using (var connection = CreateConnection())
            {
                return (await connection.QueryAsync<HotelRestrictionDetailModel>(sql.ToString(), _queryParameters)).OrderBy(x => x.Name).ThenBy(x => x.StartDate).ToList();
            }
        }

        public async Task<List<HotelRestrictionDetailModel>> GetListDetail(GetRestrictionListDetailQuery request)
        {
            QueryBuilder _query = new();
            var _queryParameters = CreateDynamicParameters();
            _query.Columns = new string[]
            {
                "hrr.Id, hrr.Name ,hrr.StartDate ,hrr.EndDate ,hrr.SelectedDays ,hrr.DaysBeforeArrival," +
                "hrr.DaysWithinArrival, hrr.MinNight, hrr.MinRoom, hrr.MaxRoom, hrr.MinAdult,hrr.MinChild," +
                "hrr.RatePlanId, hrr.HotelRoomTypeId, hrt.Name as RoomTypeName"
            };
            _query.Table = $"HotelRate.Restriction hrr";
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Hotel.HotelRoomType hrt",
                Criteria = "hrr.HotelRoomTypeId = hrt.Id"
            });

            // Building parameterized IN clause
            var inParams = string.Join(",", request.Id.Select((id, index) => $"@Id{index}"));
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"hrr.Id IN ({inParams})"
            });

            // Adding each ID as a parameter
            for (int i = 0; i < request.Id.Count; i++)
            {
                _queryParameters.Add($"Id{i}", request.Id[i], DbType.Guid);
            }

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());

            using (var connection = CreateConnection())
            {
                return (await connection.QueryAsync<HotelRestrictionDetailModel>(sql.ToString(), _queryParameters)).ToList();
            }
        }

        public async Task UpdateList(UpdateRestrictionListCommand request)
        {
            var existingData = RepositoryContext.HotelRestriction.Where(x => x.RatePlanId == request.RatePlanId && x.Name == request.Name && !x.IsDeleted && x.IsActive).ToList();
            var newRoomType = request.HotelRoomTypeIds;
            if (existingData != null && existingData.Any())
            {
                existingData.Where(x => request.Ids.Contains(x.Id)).ToList().ForEach(x =>
                {
                    x.SelectedDays = request.SelectedDays;
                    x.StartDate = request.StartDate;
                    x.EndDate = request.EndDate;
                    x.DaysBeforeArrival = request.DaysBeforeArrival;
                    x.DaysWithinArrival = request.DaysWithinArrival;
                    x.MinNight = request.MinNight;
                    x.MinRoom = request.MinRoom;
                    x.MaxRoom = request.MaxRoom;
                    x.MinAdult = request.MinAdult;
                    x.MinChild = request.MinChild;
                });
                newRoomType = request.HotelRoomTypeIds.Where(x => !existingData.Select(x => x.HotelRoomTypeId).Contains(x)).ToList();
                RepositoryContext.HotelRestriction.UpdateRange(existingData);
            }

            if (newRoomType != null && newRoomType.Any())
            {
                foreach (var item in newRoomType)
                {
                    var model = _mapper.Map<HotelRestriction>(request);
                    model.HotelRoomTypeId = item;
                    Create(model);
                }
            }

            await RepositoryContext.SaveChangesAsync();
        }

        public async Task<int> Delete(DeleteHotelRestrictionCommand model)
        {
            try
            {
                string _selectQuery = "Update HotelRate.Restriction set IsDeleted= 1 Where Id = @RestrictionId";
                var parameters = new DynamicParameters();
                parameters.Add("RestrictionId", model.Id, DbType.Guid);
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
    }
}
