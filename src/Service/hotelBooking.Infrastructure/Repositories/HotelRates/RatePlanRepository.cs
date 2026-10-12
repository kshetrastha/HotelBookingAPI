using Dapper;
using hotelBooking.Application.Contracts.Persistence.HotelRates;
using hotelBooking.Application.Exceptions;
using hotelBooking.Application.Features.HotelRates.Command.UpdateRatePlan;
using hotelBooking.Application.Features.HotelRates.Queries.GetAllRatePlan;
using hotelBooking.Application.Features.HotelRates.Queries.GetAllRatePlan.Dto;
using hotelBooking.Application.Features.HotelRates.Queries.GetRatePlanDetail;
using hotelBooking.Application.Features.HotelRates.Queries.GetRatePlanDetail.Model;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;
using hotelBooking.Shared.ResponseMessage;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using System.Text;
using hotelBooking.Application.Features.HotelRates.Command.UpdateMealPlan;
using AutoMapper;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Application.Features.HotelRates.Command.UpdateExtraBed;
using System.Drawing.Drawing2D;

namespace hotelBooking.Infrastructure.Repositories.HotelRates
{
    public class RatePlanRepository : RepositoryBase<RatePlan>, IRatePlanRepository
    {
        private readonly IConfiguration configuration;
        private RepositoryContext _repositoryContext;
        private readonly IMapper _mapper;

        public RatePlanRepository(IConfiguration configuration, RepositoryContext repositoryContext, IMapper mapper) : base(configuration, repositoryContext)
        {
            this.configuration = configuration;
            _repositoryContext = repositoryContext;
            _mapper = mapper;
        }

        public async Task<List<RatePlanListModel>> GetAll(GetAllRatePlanQuery model)
        {
            var _query = "SELECT Id,Name,Code,StartDate,EndDate from HotelRate.RatePlan where HotelDetailsId = @HotelId";
            var parameters = new DynamicParameters();
            parameters.Add("HotelId", model.HotelDetailsId, DbType.Guid);
            using (var connection = CreateConnection())
            {
                return (await connection.QueryAsync<RatePlanListModel>(_query, parameters)).ToList();
            }
        }

        public async Task<RatePlanDetailModel> GetDetail(GetRatePlanDetailQuery model)
        {
            QueryBuilder _query = new QueryBuilder();
            var _queryParameters = CreateDynamicParameters();

            _query.Columns = new string[]
            {
                "Id,Name,Code,StartDate,EndDate"
            };
            _query.Table = "HotelRate.RatePlan";

            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "Id = @RatePlanId"
            });

            _queryParameters.Add("RatePlanId", model.RatePlanId, DbType.Guid);
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());

            using (var connection = CreateConnection())
            {
                return (await connection.QueryFirstAsync<RatePlanDetailModel>(sql.ToString(), _queryParameters));
            }
        }

        public new async Task UpdateAsync(RatePlan model)
        {
            var ratePlan = await _repositoryContext.RatePlan.FirstAsync(x => x.Id == model.Id)
                ?? throw new NotFoundException(404, MessageConstants.NotFoundExceptionMessage(nameof(RatePlan)));
            ratePlan.Description = model.Description;
            ratePlan.StartDate = model.StartDate;
            ratePlan.EndDate = model.EndDate;
            base.Update(ratePlan);
        }

        public async Task UpdateRatePlan(UpdateRatePlanCommand model)
        {
            List<Rate> dataList = new();
            foreach (var ratePlan in model.RateList)
            {
                List<Rate> localDataList;
                var getDatesQuery = $@"DECLARE @StartDate DATE = '{model.StartDate}'; 
                                    DECLARE @EndDate DATE = '{model.EndDate}';
                                
                                WITH DateSequence AS (
                                    SELECT @StartDate AS Date
                                    UNION ALL
                                    SELECT DATEADD(DAY, 1, Date)
                                    FROM DateSequence
                                    WHERE Date < @EndDate
                                )
                                SELECT rate.Id,rate.Amount,CAST('{ratePlan.BeddingRoomTypeMatrixId}' as uniqueidentifier) as BeddingRoomTypeMatrixId,rate.Markup,rate.IsMarkupPercentage,
                                dataSeq.Date,DATEPART(WEEKDAY, dataSeq.Date) AS Day FROM DateSequence dataSeq
                                left join (select * from HotelRate.Rate where 
                                BeddingRoomTypeMatrixId='{ratePlan.BeddingRoomTypeMatrixId}' and RatePlanId='{model.Id}') rate on dataSeq.Date = CAST(rate.Date AS DATE)
                                WHERE DATEPART(WEEKDAY, dataSeq.Date) IN ({model.SelectedDays})
                                and (rate.RatePlanId is null or rate.RatePlanId ='{model.Id}')
                                OPTION (MAXRECURSION 1000);";
                using (var connection = CreateConnection())
                {
                    localDataList = (await connection.QueryAsync<Rate>(getDatesQuery)).ToList();
                }
                localDataList.ForEach(x =>
                {
                    x.RatePlanId = model.Id;
                    x.Amount = ratePlan.Amount;
                    x.Markup = ratePlan.Markup;
                    x.IsMarkupPercentage = ratePlan.IsMarkupPercentage;
                });
                dataList.AddRange(localDataList);
            }
            _repositoryContext.Rate.UpdateRange(dataList);
            await _repositoryContext.SaveChangesAsync();
        }

        public async Task<List<Guid>> GetRateIdList(Guid Id, Guid MatrixId, DateOnly StartDate, DateOnly EndDate, string SelectedDays)
        {
            List<Guid> rateIds;
            var getDatesQuery = $@"SELECT rate.Id FROM HotelRate.Rate rate
                                WHERE rate.RatePlanId ='{Id}' and rate.BeddingRoomTypeMatrixId ='{MatrixId}'
                                and rate.Date between '{StartDate}' and '{EndDate}'
                                and cast(rate.Day as varchar) in ({SelectedDays})";

            using (var connection = CreateConnection())
            {
                rateIds = (await connection.QueryAsync<Guid>(getDatesQuery)).ToList();
            }
            return rateIds;
        }

        public async Task UpdateMealPlan(UpdateMealPlanCommand model)
        {
            foreach (var item in model.MealPlan)
            {
                foreach (var matrixId in item.BeddingRoomTypeMatrixIds)
                {
                    List<Guid> rateIds = await GetRateIdList(model.Id, matrixId, model.StartDate, model.EndDate, model.SelectedDays);

                    var mealPlans = (from rateId in rateIds
                                     join meal in _repositoryContext.MealPlan
                                     .Include(mp => mp.ChildMealPlan)
                                     .Where(mp => mp.MealTypeId == item.MealTypeId)
                                     on rateId equals meal.RateId into mealJoined
                                     from meal in mealJoined.DefaultIfEmpty()
                                     select meal ?? new MealPlan
                                     {
                                         RateId = rateId,
                                         MealTypeId = item.MealTypeId,
                                         ChildMealPlan = new List<ChildMealPlan>()
                                     }).ToList();

                    if (mealPlans.Count == 0)
                        continue;

                    foreach (var mealPlan in mealPlans)
                    {
                        if (mealPlan == null)
                            continue;

                        var mealPlanData = _mapper.Map<MealPlan>(item);

                        mealPlan.Pax = mealPlanData.Pax;
                        mealPlan.Charge = mealPlanData.Charge;
                        mealPlan.IsIncluded = mealPlanData.IsIncluded;
                        mealPlan.Markup = mealPlanData.Markup;
                        mealPlan.IsMarkupPercentage = mealPlanData.IsMarkupPercentage;

                        foreach (var childMealPlan in mealPlanData.ChildMealPlan)
                        {
                            var existingChildMealPlan = mealPlan.ChildMealPlan.FirstOrDefault(x => x.ChildConfigId == childMealPlan.ChildConfigId);
                            if (existingChildMealPlan != null)
                            {
                                existingChildMealPlan.Charge = childMealPlan.Charge;
                                existingChildMealPlan.Markup = childMealPlan.Markup;
                                existingChildMealPlan.IsMarkupPercentage = childMealPlan.IsMarkupPercentage;
                            }
                            else
                            {
                                mealPlan.ChildMealPlan.Add(childMealPlan);
                            }
                        }
                    }

                    _repositoryContext.MealPlan.UpdateRange(mealPlans);
                    await _repositoryContext.SaveChangesAsync();
                }
            }
        }

        public async Task UpdateExtraBedConfig(UpdateExtraBedCommand model)
        {
            foreach (var item in model.EBConfig)
            {
                foreach (var matrixId in item.BeddingRoomTypeMatrixIds)
                {
                    List<Guid> rateIds = await GetRateIdList(model.Id, matrixId, model.StartDate, model.EndDate, model.SelectedDays);

                    var ebConfigs = (from rateId in rateIds
                                     join meal in _repositoryContext.ExtraBedConfig
                                     .Include(mp => mp.ChildExtraBedConfig)
                                     .Where(mp => mp.MealTypeId == item.MealTypeId)
                                     on rateId equals meal.RateId into mealJoined
                                     from meal in mealJoined.DefaultIfEmpty()
                                     select meal ?? new ExtraBedConfig
                                     {
                                         RateId = rateId,
                                         MealTypeId = item.MealTypeId,
                                         ChildExtraBedConfig = new List<ChildExtraBedConfig>()
                                     }).ToList();

                    if (ebConfigs.Count == 0)
                        continue;

                    foreach (var ebconfig in ebConfigs)
                    {
                        if (ebconfig == null)
                            continue;

                        var extraBedData = _mapper.Map<ExtraBedConfig>(item);

                        ebconfig.Charge = extraBedData.Charge;
                        ebconfig.IsIncluded = extraBedData.IsIncluded;
                        ebconfig.Markup = extraBedData.Markup;
                        ebconfig.IsMarkupPercentage = extraBedData.IsMarkupPercentage;

                        foreach (var childEB in extraBedData.ChildExtraBedConfig)
                        {
                            var existingChildEB = ebconfig.ChildExtraBedConfig.FirstOrDefault(x => x.ChildConfigId == childEB.ChildConfigId);
                            if (existingChildEB != null)
                            {
                                existingChildEB.Charge = childEB.Charge;
                                existingChildEB.Markup = childEB.Markup;
                                existingChildEB.IsMarkupPercentage = childEB.IsMarkupPercentage;
                            }
                            else
                            {
                                ebconfig.ChildExtraBedConfig.Add(childEB);
                            }
                        }
                    }

                    _repositoryContext.ExtraBedConfig.UpdateRange(ebConfigs);
                    await _repositoryContext.SaveChangesAsync();
                }
            }
        }
    }
}
