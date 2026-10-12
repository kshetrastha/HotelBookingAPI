using AutoMapper;
using Dapper;
using hotelBooking.Application.Contracts.Persistence.HotelRates;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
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
using hotelBooking.Application.Features.HotelRates.Queries.GetSurChargeList.Model;
using hotelBooking.Application.Features.HotelRates.Queries.GetSurChargeList;
using hotelBooking.Application.Features.HotelRates.Queries.GetSurChargeDetail;
using hotelBooking.Application.Features.HotelRates.Command.DeleteSurcharge;
using hotelBooking.Application.Features.HotelRates.Queries.GetSurchargeListDetail;
using hotelBooking.Application.Features.HotelRates.Command.UpdateSurchargeList;

namespace hotelBooking.Infrastructure.Repositories.HotelRates
{
    public class SurChargeRepository : RepositoryBase<SurCharge>,ISurChargeRepository
    {
        private readonly IMapper _mapper;
        public SurChargeRepository(IConfiguration configuration, RepositoryContext repositoryContext, IMapper mapper) : base(configuration, repositoryContext)
        {
            _mapper = mapper;
        }

        public async Task<List<SurChargeDetailModel>> GetList(GetSurChargeListQuery request)
        {
            QueryBuilder _query = new();
            var _queryParameters = CreateDynamicParameters();
            _query.Columns = new string[]
            {
                "sc.Id, sc.Name ,sc.StartDate ,sc.EndDate ,sc.SelectedDays,sc.Amount,sc.IsChild,sc.IsAmountPercentage,sc.SurChargeTypeId,sc.RatePlanId," +
                " sc.HotelRoomTypeId,msc.Name as SurChargeTypeName, hrt.Name as RoomTypeName"
            };
            _query.Table = $"HotelRate.SurCharge sc ";
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $" Master.SurChargeType msc",
                Criteria = "sc.SurChargeTypeId = msc.Id"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Hotel.HotelRoomType hrt",
                Criteria = "sc.HotelRoomTypeId = hrt.Id"
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "(sc.IsDeleted = 0 AND sc.IsActive = 1)"
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "sc.RatePlanId = @RatePlanId"
            });
            _queryParameters.Add("RatePlanId", request.RatePlanId, DbType.Guid);

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());

            using (var connection = CreateConnection())
            {
                return (await connection.QueryAsync<SurChargeDetailModel>(sql.ToString(), _queryParameters)).OrderBy(x => x.Name).ThenBy(x => x.StartDate).ToList();
            }
        }
        public async Task<SurChargeDetailModel> GetDetail(GetSurChargeDetailQuery request)
        {
            QueryBuilder _query = new();
            var _queryParameters = CreateDynamicParameters();
            _query.Columns = new string[]
            {
               "sc.Id, sc.Name ,sc.StartDate ,sc.EndDate ,sc.SelectedDays,sc.Amount,sc.IsChild,sc.IsAmountPercentage,sc.SurChargeTypeId,sc.RatePlanId," +
                " sc.HotelRoomTypeId,msc.Name as SurChargeTypeName, hrt.Name as RoomTypeName"
            };
            _query.Table = $"HotelRate.SurCharge sc ";
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $" Master.SurChargeType msc ",
                Criteria = "sc.SurChargeTypeId = msc.Id"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Hotel.HotelRoomType hrt ",
                Criteria = "sc.HotelRoomTypeId = hrt.Id"
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "(sc.IsDeleted = 0 AND sc.IsActive = 1)"
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "sc.Id = @Id"
            });
            _queryParameters.Add("Id", request.Id, DbType.Guid);

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());

            using (var connection = CreateConnection())
            {
                return (await connection.QueryFirstAsync<SurChargeDetailModel>(sql.ToString(), _queryParameters));
            }
        }

        public async Task<int> Delete(DeleteSurchargeCommand model)
        {
            try
            {
                string _selectQuery = "Update HotelRate.SurCharge set IsDeleted= 1 Where Id = @surchargeId";
                var parameters = new DynamicParameters();
                parameters.Add("surchargeId", model.Id, DbType.Guid);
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

        public async Task<List<SurChargeDetailModel>> GetListDetail(GetSurchargeListDetailQuery request)
        {
            QueryBuilder _query = new();
            var _queryParameters = CreateDynamicParameters();
            _query.Columns = new string[]
           {
               "sc.Id, sc.Name ,sc.StartDate ,sc.EndDate ,sc.SelectedDays,sc.Amount,sc.IsChild, sc.IsAmountPercentage,sc.SurChargeTypeId,sc.RatePlanId," +
                " sc.HotelRoomTypeId,msc.Name as SurChargeTypeName, hrt.Name as RoomTypeName"
           };
            _query.Table = $"HotelRate.SurCharge sc ";
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $" Master.SurChargeType msc ",
                Criteria = "sc.SurChargeTypeId = msc.Id"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Hotel.HotelRoomType hrt ",
                Criteria = "sc.HotelRoomTypeId = hrt.Id"
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "(sc.IsDeleted = 0 AND sc.IsActive = 1)"
            });

            // Building parameterized IN clause
            var inParams = string.Join(",", request.Id.Select((id, index) => $"@Id{index}"));
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"sc.Id IN ({inParams})"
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
                return (await connection.QueryAsync<SurChargeDetailModel>(sql.ToString(), _queryParameters)).ToList();
            }
        }

        public async Task UpdateList(UpdateSurchargeListCommand request)
        {
            var existingData = RepositoryContext.SurCharge.Where(x => x.RatePlanId == request.RatePlanId && x.Name == request.Name &&
                                                                  !x.IsDeleted && x.IsActive).ToList();               
            var newRoomType = request.HotelRoomTypeIds;
            if (existingData != null && existingData.Any())
            {
                existingData.Where(x => request.Ids.Contains(x.Id)).ToList().ForEach(x =>
                {
                    x.SelectedDays = request.SelectedDays;
                    x.StartDate = request.StartDate;
                    x.EndDate = request.EndDate;
                    x.Amount = request.Amount;
                    x.IsAmountPercentage = request.IsAmountPercentage;
                    x.SurChargeTypeId = request.SurChargeTypeId;
                });
                newRoomType = request.HotelRoomTypeIds.Where(x => !existingData.Select(x => x.HotelRoomTypeId).Contains(x)).ToList();
                RepositoryContext.SurCharge.UpdateRange(existingData);
            }

            if (newRoomType != null && newRoomType.Any())
            {
                foreach (var item in newRoomType)
                {
                    var model = _mapper.Map<SurCharge>(request);
                    model.HotelRoomTypeId = item;
                    Create(model);
                }
            }

            await RepositoryContext.SaveChangesAsync();
        }

    }
}
