using Dapper;
using hotelBooking.Application.Contracts.Persistence.HotelRates;
using hotelBooking.Application.Features.HotelRates.Command.TopUpAllotment;
using hotelBooking.Application.Features.HotelRates.Command.UpdateAllotment;
using hotelBooking.Application.Features.HotelRates.Queries.GetAllAllotment;
using hotelBooking.Application.Features.HotelRates.Queries.GetAllAllotment.Model;
using hotelBooking.Application.Features.HotelRates.Queries.GetRateAllotment;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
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
    public class AllotmentRepository : RepositoryBase<Allotment>, IAllotmentRepository
    {
        private readonly RepositoryContext _repositoryContext;

        public AllotmentRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
            _repositoryContext = repositoryContext;
        }

        public async Task AddUpdateBasedOnCondition(IEnumerable<Allotment> model)
        {
            foreach (var modelItem in model)
            {
                await AddUpdateBasedOnCondition(modelItem);
            }
        }

        public async Task AddUpdateBasedOnCondition(Allotment modelItem)
        {
            var data = await _repositoryContext.Allotment.FirstOrDefaultAsync(x => x.Id == modelItem.Id);
            if (data != null)
            {
                data.Allotments = modelItem.Allotments;
                data.AllotmentType = modelItem.AllotmentType;
                data.IsExtraBedAvailable = modelItem.IsExtraBedAvailable;
                data.OnRequest = modelItem.OnRequest;
                data.CutOffDays = modelItem.CutOffDays;
                Update(data);
            }
            else
                Create(modelItem);
        }

        private async Task<List<Allotment>> GetAllotmentList(Guid Id, Guid BeddingRoomTypeMatrixId, DateOnly StartDate, DateOnly EndDate, string SelectedDays)
        {
            var getDatesQuery = $@"DECLARE @StartDate DATE = '{StartDate}'; 
                                    DECLARE @EndDate DATE = '{EndDate}';
                                
                                WITH DateSequence AS (
                                    SELECT @StartDate AS Date
                                    UNION ALL
                                    SELECT DATEADD(DAY, 1, Date)
                                    FROM DateSequence
                                    WHERE Date < @EndDate
                                )
                                SELECT allotment.Id,allotment.AllotmentType,CAST('{Id}'as uniqueidentifier) as RatePlanId,
                                CAST('{BeddingRoomTypeMatrixId}'as uniqueidentifier) as BeddingRoomTypeMatrixId,allotment.CutOffDays,
                                allotment.OnRequest,allotment.Allotments,allotment.IsExtraBedAvailable,
                                dataSeq.Date,DATEPART(WEEKDAY, dataSeq.Date) AS Day FROM DateSequence dataSeq
                                left join (select * from HotelRate.Allotment where 
                                BeddingRoomTypeMatrixId='{BeddingRoomTypeMatrixId}' and RatePlanId='{Id}') allotment on 
                                dataSeq.Date = CAST(allotment.Date AS DATE)
                                WHERE DATEPART(WEEKDAY, dataSeq.Date) IN ({SelectedDays})
                                and (allotment.RatePlanId is null or allotment.RatePlanId ='{Id}')
                                OPTION (MAXRECURSION 1000);";
            using (var connection = CreateConnection())
            {
                return (await connection.QueryAsync<Allotment>(getDatesQuery)).ToList();
            }
        }

        public async Task UpdateAllotment(UpdateAllotmentCommand model)
        {
            List<Allotment> dataList = new();
            foreach (var ratePlan in model.AllotmentList)
            {
                List<Allotment> localDataList = await GetAllotmentList(model.Id, ratePlan.BeddingRoomTypeMatrixId,
                    model.StartDate, model.EndDate, model.SelectedDays);

                localDataList.ForEach(x =>
                {
                    x.SharedAllotment = model.SharedAllotment;
                    x.Allotments = ratePlan.Allotments;
                    x.AllotmentType = model.AllotmentType;
                    x.CutOffDays = model.CutOffDays;
                    x.OnRequest = model.OnRequest;
                    x.IsExtraBedAvailable = model.IsExtraBedAvailable;
                });
                dataList.AddRange(localDataList);
            }
            _repositoryContext.Allotment.UpdateRange(dataList);
            await _repositoryContext.SaveChangesAsync();
        }

        public async Task<List<AllotmentDetailModel>> GetDetail(GetRatePlanAllotmentQuery model)
        {
            QueryBuilder _query = new();
            var _queryParameters = CreateDynamicParameters();
            _query.Columns = new string[]
            {
                "allotment.Date,allotment.Day,allotment.Allotments,allotment.Id, allotment.BeddingRoomTypeMatrixId,allotment.IsExtraBedAvailable,allotment.BookedRoom," +
                "allotment.OnRequest,allotment.CutOffDays,allotment.AllotmentType,brtm.HotelBeddingTypeId,brtm.HotelRoomTypeId,brtm.Name,mbt.Name as HotelBeddingName," +
                "hrt.Name as HotelRoomName,allotment.SharedAllotment"
            };
            _query.Table = $"HotelRate.Allotment allotment";

            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Hotel.BeddingRoomTypeMatrix brtm",
                Criteria = "allotment.BeddingRoomTypeMatrixId = brtm.Id"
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
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "allotment.RatePlanId = @RatePlanId"
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "brtm.HotelRoomTypeId = @RoomTypeId"
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"allotment.Date BETWEEN '{model.StartDate}' and '{model.EndDate}'"
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "brtm.IsEnabled=1 AND brtm.IsDeleted =0"
            });

            _queryParameters.Add("RatePlanId", model.RatePlanId, DbType.Guid);
            _queryParameters.Add("RoomTypeId", model.RoomTypeId, DbType.Guid);

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());

            using (var connection = CreateConnection())
            {
                return (await connection.QueryAsync<AllotmentDetailModel>(sql.ToString(), _queryParameters)).ToList();
            }
        }

        public async Task TopUpAllotment(TopUpAllotmentCommand model)
        {
            List<Allotment> dataList = new();
            foreach (var ratePlan in model.AllotmentList)
            {
                List<Allotment> localDataList = await GetAllotmentList(model.Id, ratePlan.BeddingRoomTypeMatrixId, model.StartDate, model.EndDate, model.SelectedDays);
                localDataList.ForEach(x =>
                {
                    x.Allotments = x.Allotments += ratePlan.Allotments;
                    x.SharedAllotment = x.SharedAllotment += model.SharedAllotment;
                });
                dataList.AddRange(localDataList);
            }
            _repositoryContext.Allotment.UpdateRange(dataList);
            await _repositoryContext.SaveChangesAsync();
        }

        public async Task<List<FrontDeskAllotmentModel>> GetDetail(RateAllotmentQuery model)
        {
            QueryBuilder _query = new();
            var _queryParameters = CreateDynamicParameters();
            _query.Columns = new string[]
            {
                "allotment.Date,allotment.Allotments,allotment.Id, allotment.BookedRoom,brtm.HotelRoomTypeId as RoomTypeId,allotment.SharedAllotment"
            };
            _query.Table = $"HotelRate.Allotment allotment";

            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Hotel.BeddingRoomTypeMatrix brtm",
                Criteria = "allotment.BeddingRoomTypeMatrixId = brtm.Id"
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
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "hrt.HotelDetailsId = @HotelDetailsId"
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"allotment.Date BETWEEN '{model.StartDate}' and '{model.EndDate}'"
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "brtm.IsEnabled=1 AND brtm.IsDeleted =0"
            });

            _queryParameters.Add("HotelDetailsId", model.HotelDetailsId, DbType.Guid);

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());

            using (var connection = CreateConnection())
            {
                return (await connection.QueryAsync<FrontDeskAllotmentModel>(sql.ToString(), _queryParameters)).ToList();
            }
        }
    }
}
