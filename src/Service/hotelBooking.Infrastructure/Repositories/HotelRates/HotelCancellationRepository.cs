using AutoMapper;
using Dapper;
using hotelBooking.Application.Contracts.Persistence.HotelRates;
using hotelBooking.Application.Features.HotelRates.Command.DeleteCancellation;
using hotelBooking.Application.Features.HotelRates.Command.UpdateCancellationList;
using hotelBooking.Application.Features.HotelRates.Queries.CheckCancellationPolicy;
using hotelBooking.Application.Features.HotelRates.Queries.GetCancellationDetail;
using hotelBooking.Application.Features.HotelRates.Queries.GetCancellationListDetail;
using hotelBooking.Application.Features.HotelRates.Queries.GetHotelCancellation;
using hotelBooking.Application.Features.HotelRates.Queries.GetHotelCancellation.Model;
using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using hotelBooking.Domain.Entities.Master.DatabaseModel;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.HotelRates
{
    public class HotelCancellationRepository : RepositoryBase<HotelCancellation>, IHotelCancellationRepository
    {
        private readonly IMapper _mapper;

        public HotelCancellationRepository(IConfiguration configuration, RepositoryContext repositoryContext, IMapper mapper) : base(configuration, repositoryContext)
        {
            _mapper = mapper;
        }

        public async Task<List<HotelCancellationDetailModel>> GetList(GetHotelCancellationQuery request)
        {
            QueryBuilder _query = new();
            QueryBuilder _query1 = new();
            StringBuilder sql = new StringBuilder();

            var _queryParameters = CreateDynamicParameters();
            sql.AppendLine("WITH HierarchyCTE AS (");
            _query.Columns = new string[]
           {
                "hrc.Id, hrc.ParentCancellationId,hrc.Name,hrc.StartDate,hrc.EndDate,hrc.SelectedDays, hrc.NoticeValue,hrc.NoticeType," +
                "hrc.PenaltyType,hrc.NumberOfNight,hrc.Amount,hrc.IsAmountPercentage, hrc.CancellationPolicyId,hrc.RatePlanId,mcp.Name as CancellationName," +
                "hrc.HotelRoomTypeId,hrt.Name as RoomTypeName,0 AS Level,CAST(hrc.Id AS NVARCHAR(MAX)) AS Path"
           };

            _query.Table = $"HotelRate.Cancellation hrc";
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Master.CancellationPolicy mcp",
                Criteria = "hrc.CancellationPolicyId = mcp.Id"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $" Hotel.HotelRoomType hrt ",
                Criteria = "hrc.HotelRoomTypeId = hrt.Id"
            });

            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "(hrc.IsDeleted = 0 AND hrc.IsActive = 1)"
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "hrc.ParentCancellationId IS NULL"
            }); 
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "hrc.RatePlanId = @RatePlanId"
            });

            _query1.Columns = new string[]
             {
                    "hrc.Id, hrc.ParentCancellationId, hrc.Name, hrc.StartDate, hrc.EndDate, hrc.SelectedDays, hrc.NoticeValue, hrc.NoticeType, hrc.PenaltyType, hrc.NumberOfNight," +
                    " hrc.Amount, hrc.IsAmountPercentage, hrc.CancellationPolicyId, hrc.RatePlanId, mcp.Name as CancellationName, hrc.HotelRoomTypeId, hrt.Name as RoomTypeName, " +
                    "Parent.Level + 1 AS Level, CAST(Parent.Path + ' > ' + CAST(hrc.Id AS NVARCHAR(MAX)) AS NVARCHAR(MAX)) AS Path"
             };
            _query1.Table = $"HotelRate.Cancellation hrc";
            _query1.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $" HierarchyCTE  Parent ",
                Criteria = "hrc.ParentCancellationId = Parent.Id "
            });
            _query1.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Master.CancellationPolicy mcp ",
                Criteria = "hrc.CancellationPolicyId = mcp.Id "
            });
            _query1.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Hotel.HotelRoomType hrt ",
                Criteria = "hrc.HotelRoomTypeId = hrt.Id "
            });
            _query1.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "(hrc.IsDeleted = 0 AND hrc.IsActive = 1)"
            });
            _query1.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "hrc.RatePlanId = @RatePlanId"
            });

            var query = (" Select Id,ParentCancellationId,Name,StartDate,EndDate,SelectedDays,NoticeValue, NoticeType,PenaltyType,NumberOfNight,Amount,IsAmountPercentage," +
                        "CancellationPolicyId, RatePlanId,CancellationName, HotelRoomTypeId,RoomTypeName, Level FROM HierarchyCTE ORDER BY Path;");

            _queryParameters.Add("RatePlanId", request.RatePlanId, DbType.Guid);

            sql.AppendLine(_query.BuildQuery());
            sql.Append("UNION ALL ");
            sql.AppendLine(_query1.BuildQuery());
            sql.AppendLine(")");
            sql.AppendLine(query);

            using (var connection = CreateConnection())
            {
                return (await connection.QueryAsync<HotelCancellationDetailModel>(sql.ToString(), _queryParameters)).ToList();
            }
        }


        public async Task<HotelCancellationDetailModel> GetDetail(GetCancellationDetailQuery request)
        {
            QueryBuilder _query = new();
            var _queryParameters = CreateDynamicParameters();
            _query.Columns = new string[]
            {
                "hrc.Id, hrc.Name ,hrc.StartDate ,hrc.EndDate ,hrc.SelectedDays ,hrc.NoticeValue," +
                "hrc.NoticeType, hrc.PenaltyType, hrc.NumberOfNight, hrc.Amount, hrc.IsAmountPercentage," +
                "hrc.CancellationPolicyId, hrc.RatePlanId, mcp.Name as CancellationName, hrc.HotelRoomTypeId, hrt.Name as RoomTypeName"
            };
            _query.Table = $"HotelRate.Cancellation hrc";
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Master.CancellationPolicy mcp",
                Criteria = "hrc.CancellationPolicyId = mcp.Id"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Hotel.HotelRoomType hrt",
                Criteria = "hrc.HotelRoomTypeId = hrt.Id"
            });

            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "hrc.Id = @Id"
            });
            _queryParameters.Add("Id", request.Id, DbType.Guid);

            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());

            using (var connection = CreateConnection())
            {
                return (await connection.QueryFirstAsync<HotelCancellationDetailModel>(sql.ToString(), _queryParameters));
            }
        }

        public async Task<int> Delete(DeleteCancellationCommand model)
        {
            try
            {
                string _selectQuery = "Update HotelRate.Cancellation set IsDeleted= 1 Where Id = @CancellationId";
                var parameters = new DynamicParameters();
                parameters.Add("CancellationId", model.Id, DbType.Guid);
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

        public async Task UpdateList(UpdateCancellationListCommand request)
        {
            var existingData = RepositoryContext.HotelCancellation.Where(x => x.RatePlanId == request.RatePlanId && x.Name == request.Name && !x.IsDeleted && x.IsActive).ToList();
            var newRoomType = request.HotelRoomTypeIds;
            if (existingData != null && existingData.Any())
            {
                existingData.Where(x => request.Ids.Contains(x.Id)).ToList().ForEach(x =>
                {
                    x.SelectedDays = request.SelectedDays;
                    x.StartDate = request.StartDate;
                    x.EndDate = request.EndDate;
                    x.NoticeValue = request.NoticeValue;
                    x.NoticeType = request.NoticeType;
                    x.PenaltyType = request.PenaltyType;
                    x.NumberOfNight = request.NumberOfNight;
                    x.Amount = request.Amount;
                    x.IsAmountPercentage = request.IsAmountPercentage;
                });
                newRoomType = request.HotelRoomTypeIds.Where(x => !existingData.Select(x => x.HotelRoomTypeId).Contains(x)).ToList();
                RepositoryContext.HotelCancellation.UpdateRange(existingData);
            }

            if (newRoomType != null && newRoomType.Any())
            {
                foreach (var item in newRoomType)
                {
                    var model = _mapper.Map<HotelCancellation>(request);
                    model.HotelRoomTypeId = item;
                    Create(model);
                }
            }

            await RepositoryContext.SaveChangesAsync();
        }

        public async Task<List<HotelCancellationDetailModel>> GetListDetail(GetCancellationListDetailQuery request)
        {
            QueryBuilder _query = new();
            var _queryParameters = CreateDynamicParameters();
            _query.Columns = new string[]
            {
              "hrc.Id, hrc.Name, hrc.StartDate, hrc.EndDate, hrc.SelectedDays, hrc.NoticeValue, " +
              "hrc.NoticeType, hrc.PenaltyType, hrc.NumberOfNight, hrc.Amount, hrc.IsAmountPercentage, " +
              "hrc.CancellationPolicyId, hrc.RatePlanId, mcp.Name as CancellationName, hrc.HotelRoomTypeId, hrt.Name as RoomTypeName"
            };
            _query.Table = $"HotelRate.Cancellation hrc";
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Master.CancellationPolicy mcp",
                Criteria = "hrc.CancellationPolicyId = mcp.Id"
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Hotel.HotelRoomType hrt",
                Criteria = "hrc.HotelRoomTypeId = hrt.Id"
            });

            // Building parameterized IN clause
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"hrc.Id IN @Ids"
            });

            _queryParameters.Add("Ids", request.Id);
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());

            using (var connection = CreateConnection())
            {
                return (await connection.QueryAsync<HotelCancellationDetailModel>(sql.ToString(), _queryParameters)).ToList();
            }
        }

        public async Task<HotelCancellationDetailModel> CheckPolicy(CheckCancellationPolicyQuery model)
        {
            try
            {
                string _selectQuery = "Select * from HotelRate.Cancellation Where CancellationPolicyId = @CancellationId";
                var parameters = new DynamicParameters();
                parameters.Add("CancellationId", model.PolicyId, DbType.Guid);
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryFirstOrDefaultAsync<HotelCancellationDetailModel>(_selectQuery.ToString(), parameters));
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        


    }
}
