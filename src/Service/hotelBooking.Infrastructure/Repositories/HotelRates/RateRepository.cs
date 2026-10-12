using Dapper;
using hotelBooking.Application.Contracts.Persistence.HotelRates;
using hotelBooking.Application.Features.HotelRates.Queries.GetAllRates;
using hotelBooking.Application.Features.HotelRates.Queries.GetAllRates.Model;
using hotelBooking.Application.Features.HotelRates.Queries.RateAllotmentSummary;
using hotelBooking.Application.Features.HotelRates.Queries.RateAllotmentSummary.Model;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.HotelRates
{
    public class RateRepository : RepositoryBase<Rate>, IRateRepository
    {
        private readonly RepositoryContext _repositoryContext;
        public RateRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
            _repositoryContext = repositoryContext;
        }
        public async Task AddUpdateBasedOnCondition(IEnumerable<Rate> model)
        {
            foreach (var modelItem in model)
            {
                await AddUpdateBasedOnCondition(modelItem);
            }
        }

        public async Task AddUpdateBasedOnCondition(Rate modelItem)
        {
            var data = await _repositoryContext.Rate.FirstOrDefaultAsync(x => x.Id == modelItem.Id);
            if (data != null)
            {
                data.Date = modelItem.Date;
                data.Amount = modelItem.Amount;
                data.Markup = modelItem.Markup;
                data.IsMarkupPercentage = modelItem.IsMarkupPercentage;
                Update(data);
            }
            else
                Create(modelItem);
        }

        public async Task<List<RatesDetailModel>> GetAllRates(GetAllRatesQuery model)
        {
            List<RatesDetailModel> dataList = new();
            QueryBuilder _query = new();
            _query.Columns = new string[]
            {
                "rate.Date,rate.Day,rate.Amount,rate.Id as Id, rate.BeddingRoomTypeMatrixId,rate.IsMarkupPercentage," +
                "rate.Markup,brtm.HotelBeddingTypeId,brtm.HotelRoomTypeId,brtm.Name,mbt.Name as HotelBeddingName,hrt.Name as HotelRoomName,"+
                "hmp.Id as MealPlanId,hmp.IsIncluded as IsIncluded,hmp.Pax as Pax,hmp.Charge as AdCharge,hmp.Markup as AdMarkup,hmp.IsMarkupPercentage as AdIsMarkupPercentage,mmt.Name as MealType,"+
                "cmp.Id as ChildMpId,cmp.Charge as ChCharge,cmp.Markup as ChMarkup,cmp.IsMarkupPercentage as ChIsMarkupPercentage,hcc.Name as ChildText,hcc.FromAge as FromAge,hcc.ToAge as ToAge,"+
                "heb.Id as ExtraBedId,heb.IsIncluded as IsIncluded,heb.Charge as Charge,heb.Markup as Markup,heb.IsMarkupPercentage as IsMarkupPercentage,ebmmt.Name as MealType,"+
                "cebc.Id as ChildEBId,cebc.Charge as ChCharge,cebc.Markup as ChMarkup,cebc.IsMarkupPercentage as ChIsMarkupPercentage,ebhcc.Name as ChildText,ebhcc.FromAge as FromAge,ebhcc.ToAge as ToAge"
            };
            _query.Table = $"(Select * from HotelRate.Rate where RatePlanId = '{model.RatePlanId}' and Date BETWEEN '{model.StartDate}' and '{model.EndDate}') rate";

            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Hotel.BeddingRoomTypeMatrix brtm",
                Criteria = "rate.BeddingRoomTypeMatrixId = brtm.Id"
            });

            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Hotel.HotelBeddingType hbt",
                Criteria = "brtm.HotelBeddingTypeId = hbt.Id"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Hotel.HotelRoomType hrt",
                Criteria = "brtm.HotelRoomTypeId = hrt.Id"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Master.BeddingType mbt",
                Criteria = "mbt.Id = hbt.BeddingTypeId"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"HotelRate.MealPlan hmp",
                Criteria = "rate.Id = hmp.RateId"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"Master.MealType mmt",
                Criteria = "hmp.MealTypeId = mmt.Id"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"HotelRate.ChildMealPlan cmp",
                Criteria = "cmp.MealPlanId = hmp.Id"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"Hotel.ChildConfig hcc",
                Criteria = "cmp.ChildConfigId = hcc.Id"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"HotelRate.ExtrabedConfig heb",
                Criteria = "rate.Id = heb.RateId"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"Master.MealType ebmmt",
                Criteria = "heb.MealTypeId = ebmmt.Id"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"HotelRate.ChildExtrabedConfig cebc",
                Criteria = "cebc.ExtrabedConfigId = heb.Id"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"Hotel.ChildConfig ebhcc",
                Criteria = "cebc.ChildConfigId = ebhcc.Id"
            });
            //_query.Conditions.Add(new QueryCondition()
            //{
            //    Operation = Logic.AND,
            //    Condition = $"rate.RatePlanId = '{model.RatePlanId}'"
            //});
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"brtm.HotelRoomTypeId = '{model.RoomTypeId}'"
            });
            //_query.Conditions.Add(new QueryCondition()
            //{
            //    Operation = Logic.AND,
            //    Condition = $"rate.Date BETWEEN '{model.StartDate}' and '{model.EndDate}'"
            //});
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"brtm.IsEnabled=1 AND brtm.IsDeleted =0"
            });

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());
            using (var connection = CreateConnection())
            {
                var lookup = new Dictionary<Guid, RatesDetailModel>();
                dataList = (await connection.QueryAsync<RatesDetailModel, MealPlanDetailModel, MealPlanChildDetailModel,
                    ExtraBedDetailModel, ExtraBedChildDetailModel, RatesDetailModel>(
                    sql.ToString(),
                    (rate, mealPlan, child, ebConfig, childEbConfig) =>
                    {
                        if (!lookup.TryGetValue(rate.Id, out var existingRate))
                        {
                            existingRate = rate;
                            existingRate.MealPlan = new List<MealPlanDetailModel>();
                            existingRate.ExtraBed = new List<ExtraBedDetailModel>();
                            lookup.Add(existingRate.Id, existingRate);
                        }

                        // Add the meal plan if it doesn't exist in the existing rate
                        var existingMealPlan = existingRate.MealPlan.FirstOrDefault(mp => mp.MealPlanId == mealPlan.MealPlanId);
                        if (existingMealPlan == null && mealPlan != null)
                        {
                            existingMealPlan = mealPlan;
                            existingMealPlan.ChildMealPlan = new List<MealPlanChildDetailModel>();
                            existingRate.MealPlan.Add(existingMealPlan);
                        }

                        // Only add the child meal plan if it doesn't already exist
                        if (existingMealPlan != null && child != null)
                            if (!existingMealPlan.ChildMealPlan.Select(x => x.ChildMpId).Contains(child.ChildMpId))
                            {
                                existingMealPlan.ChildMealPlan.Add(child);
                            }

                        // Add the extra bed if it doesn't exist in the existing rate
                        var existingEB = existingRate.ExtraBed.FirstOrDefault(eb => eb.ExtraBedId == ebConfig.ExtraBedId);
                        if (existingEB == null && ebConfig != null)
                        {
                            existingEB = ebConfig;
                            existingEB.ChildExtraBed = new List<ExtraBedChildDetailModel>();
                            existingRate.ExtraBed.Add(existingEB);
                        }

                        // Only add the child extra bed if it doesn't already exist
                        if (existingEB != null && childEbConfig != null)
                            if (!existingEB.ChildExtraBed.Select(x => x.ChildEBId).Contains(childEbConfig.ChildEBId))
                            {
                                existingEB.ChildExtraBed.Add(childEbConfig);
                            }

                        return existingRate;
                    }, splitOn: "Id, MealPlanId, ChildMpId, ExtraBedId , ChildEBId ")).Distinct().ToList();
            }
            return dataList;
        }

        public async Task<List<RateAllotmentSummaryModel>> GetRateAllotmentSummary(RateAllotmentSummaryQuery model)
        {
            List<RateAllotmentSummaryModel> dataList = new();


            QueryBuilder _rateAllotQuery = new();
            _rateAllotQuery.Columns = new string[]
            {
                "rt.Date,rt.Day,rt.Amount,rt.Id as RateId, rt.BeddingRoomTypeMatrixId,rt.IsMarkupPercentage,rt.Markup,allot.Allotments,allot.Id as AllotmentId," +
                "allot.IsExtraBedAvailable,allot.OnRequest,allot.CutOffDays,allot.AllotmentType,allot.SharedAllotment, allot.BookedRoom"
            };
            _rateAllotQuery.Table = $"HotelRate.Rate rt ";

            _rateAllotQuery.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"HotelRate.Allotment allot",
                Criteria = "rt.BeddingRoomTypeMatrixId = allot.BeddingRoomTypeMatrixId and rt.Date = allot.Date and rt.Day = allot.Day"
            });
            _rateAllotQuery.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"rt.RatePlanId = '{model.RatePlanId}'"
            });
            _rateAllotQuery.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"rt.Date BETWEEN '{model.StartDate}' and '{model.EndDate}'"
            });


            QueryBuilder _query = new();
            _query.Columns = new string[]
            {
                "rate.Date,rate.Day,rate.Amount,rate.RateId, rate.BeddingRoomTypeMatrixId,rate.IsMarkupPercentage,rate.Markup,rate.Allotments,rate.AllotmentId,rate.IsExtraBedAvailable," +
                "rate.OnRequest,rate.CutOffDays,rate.AllotmentType,rate.SharedAllotment,rate.BookedRoom,rate.BookedRoom,brtm.HotelBeddingTypeId,brtm.HotelRoomTypeId,brtm.Name,mbt.Name as HotelBeddingName,hrt.Name as HotelRoomName,"+
                "hmp.Id as MealPlanId,hmp.IsIncluded as IsIncluded,hmp.Pax as Pax,hmp.Charge as AdCharge,hmp.Markup as AdMarkup,hmp.IsMarkupPercentage as AdIsMarkupPercentage,mmt.Name as MealType,"+
                "cmp.Id as ChildMpId,cmp.Charge as ChCharge,cmp.Markup as ChMarkup,cmp.IsMarkupPercentage as ChIsMarkupPercentage,hcc.Name as ChildText,hcc.FromAge as FromAge,hcc.ToAge as ToAge,"+
                "heb.Id as ExtraBedId,heb.IsIncluded as IsIncluded,heb.Charge as Charge,heb.Markup as Markup,heb.IsMarkupPercentage as IsMarkupPercentage,ebmmt.Name as MealType,"+
                "cebc.Id as ChildEBId,cebc.Charge as ChCharge,cebc.Markup as ChMarkup,cebc.IsMarkupPercentage as ChIsMarkupPercentage,ebhcc.Name as ChildText,ebhcc.FromAge as FromAge,ebhcc.ToAge as ToAge"
            };
            _query.Table = $"({_rateAllotQuery.BuildQuery()}) rate";
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Hotel.BeddingRoomTypeMatrix brtm",
                Criteria = "rate.BeddingRoomTypeMatrixId = brtm.Id"
            });

            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Hotel.HotelBeddingType hbt",
                Criteria = "brtm.HotelBeddingTypeId = hbt.Id"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Hotel.HotelRoomType hrt",
                Criteria = "brtm.HotelRoomTypeId = hrt.Id"
            });

            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Master.BeddingType mbt",
                Criteria = "mbt.Id = hbt.BeddingTypeId"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"HotelRate.MealPlan hmp",
                Criteria = "rate.RateId = hmp.RateId"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"Master.MealType mmt",
                Criteria = "hmp.MealTypeId = mmt.Id"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"HotelRate.ChildMealPlan cmp",
                Criteria = "cmp.MealPlanId = hmp.Id"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"Hotel.ChildConfig hcc",
                Criteria = "cmp.ChildConfigId = hcc.Id"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"HotelRate.ExtrabedConfig heb",
                Criteria = "rate.RateId = heb.RateId"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"Master.MealType ebmmt",
                Criteria = "heb.MealTypeId = ebmmt.Id"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"HotelRate.ChildExtrabedConfig cebc",
                Criteria = "cebc.ExtrabedConfigId = heb.Id"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"Hotel.ChildConfig ebhcc",
                Criteria = "cebc.ChildConfigId = ebhcc.Id"
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"brtm.HotelRoomTypeId = '{model.RoomTypeId}'"
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"brtm.IsEnabled=1 AND brtm.IsDeleted =0"
            });

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());
            using (var connection = CreateConnection())
            {
                var lookup = new Dictionary<Guid, RateAllotmentSummaryModel>();
                dataList = (await connection.QueryAsync<RateAllotmentSummaryModel, MealPlanDetailModel, MealPlanChildDetailModel,
                    ExtraBedDetailModel, ExtraBedChildDetailModel, RateAllotmentSummaryModel>(
                    sql.ToString(),
                    (rate, mealPlan, child, ebConfig, childEbConfig) =>
                    {
                        if (!lookup.TryGetValue(rate.RateId, out var existingRate))
                        {
                            existingRate = rate;
                            existingRate.MealPlan = new List<MealPlanDetailModel>();
                            existingRate.ExtraBed = new List<ExtraBedDetailModel>();
                            lookup.Add(existingRate.RateId, existingRate);
                        }

                        // Add the meal plan if it doesn't exist in the existing rate
                        var existingMealPlan = existingRate.MealPlan.FirstOrDefault(mp => mp.MealPlanId == mealPlan.MealPlanId);
                        if (existingMealPlan == null && mealPlan != null)
                        {
                            existingMealPlan = mealPlan;
                            existingMealPlan.ChildMealPlan = new List<MealPlanChildDetailModel>();
                            existingRate.MealPlan.Add(existingMealPlan);
                        }

                        // Only add the child meal plan if it doesn't already exist
                        if (existingMealPlan != null && child != null)
                            if (!existingMealPlan.ChildMealPlan.Select(x => x.ChildMpId).Contains(child.ChildMpId))
                            {
                                existingMealPlan.ChildMealPlan.Add(child);
                            }

                        // Add the extra bed if it doesn't exist in the existing rate
                        var existingEB = existingRate.ExtraBed.FirstOrDefault(eb => eb.ExtraBedId == ebConfig.ExtraBedId);
                        if (existingEB == null && ebConfig != null)
                        {
                            existingEB = ebConfig;
                            existingEB.ChildExtraBed = new List<ExtraBedChildDetailModel>();
                            existingRate.ExtraBed.Add(existingEB);
                        }

                        // Only add the child extra bed if it doesn't already exist
                        if (existingEB != null && childEbConfig != null)
                            if (!existingEB.ChildExtraBed.Select(x => x.ChildEBId).Contains(childEbConfig.ChildEBId))
                            {
                                existingEB.ChildExtraBed.Add(childEbConfig);
                            }

                        return existingRate;
                    }, splitOn: "RateId, MealPlanId, ChildMpId, ExtraBedId , ChildEBId ")).Distinct().ToList();
            }
            return dataList;
        }
    }
}
