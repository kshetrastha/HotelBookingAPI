using Dapper;
using hotelBooking.Application.Contracts.Persistence.Hotel;
using hotelBooking.Application.Features.HotelRoom.Queries.GetRoomBeddingList.Dto;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.Hotel
{
    public class HotelBeddingRepository : RepositoryBase<HotelBeddings>, IHotelBeddingRepository
    {
        public RepositoryContext _repositoryContext;

        public HotelBeddingRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
            _repositoryContext = repositoryContext;
        }

        public async Task AddUpdateBasedOnCondition(IEnumerable<HotelBeddings> model)
        {
            foreach (var modelItem in model)
            {
                await AddUpdateBasedOnCondition(modelItem);
            }
        }

        public async Task AddUpdateBasedOnCondition(HotelBeddings model)
        {
            var data = await _repositoryContext.HotelBeddings.FirstOrDefaultAsync(x =>
            x.HotelDetailsId == model.HotelDetailsId && x.BeddingTypeId == model.BeddingTypeId);
            if (data != null)
            {
                data.IsProvided = model.IsProvided;
                Update(data);
            }
            else
                Create(model);
        }

        public async Task<List<HotelBeddings>> GetNewData(Guid hotelId)
        {
            QueryBuilder query = new();
            var parameters = CreateDynamicParameters();
            query.Columns = new[]
            {
                "mbt.Id AS BeddingTypeId, NULL AS Id," +
                "CAST('FALSE' as bit) as IsProvided,@hotelId AS HotelDetailsId"
            };
            query.Table = "Master.BeddingType mbt";
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "mbt.IsActive = 1"
            });

            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "mbt.IsDeleted = 0"
            });

            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"NOT EXISTS (SELECT 1 FROM Hotel.HotelBeddings hbs " +
                $"WHERE mbt.Id = hbs.BeddingTypeId AND hbs.HotelDetailsId = @hotelId)"
            });

            parameters.Add("hotelId", hotelId, DbType.Guid);
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(query.BuildQuery());
            using (var connection = CreateConnection())
            {
                return (await connection.QueryAsync<HotelBeddings>(sql.ToString(), parameters)).ToList();
            }
        }

        public async Task<List<BasicRoomConfiguration>> GetBasicList(Guid hotelId)
        {
            try
            {
                List<BasicRoomConfiguration> data;
                var parameters = CreateDynamicParameters();
                QueryBuilder query = new QueryBuilder();
                query.Columns = new[]
                {
                    "mbt.Name,hbs.IsProvided,hbs.Id"
                };
                query.Table = "Master.BeddingType mbt";
                query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.LeftJoin,
                    Subject = "Hotel.HotelBeddings hbs",
                    Criteria = "mbt.Id = hbs.BeddingTypeId"
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "mbt.IsActive = 1"
                });

                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "mbt.IsDeleted = 0"
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "hbs.HotelDetailsId=@hotelId"
                });

                parameters.Add("hotelId", hotelId, DbType.Guid);
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(query.BuildQuery());
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryAsync<BasicRoomConfiguration>(sql.ToString(), parameters)).ToList();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<bool> UpdateProvided(List<BasicRoomConfiguration> model)
        {
            foreach (var item in model)
            {
                var data = await _repositoryContext.HotelBeddings.FirstOrDefaultAsync(x => x.Id == item.Id);
                if (data != null)
                {
                    data.IsProvided = item.IsProvided;
                    Update(data);
                }
            }
            return true;
        }

        public Task<List<HotelBeddingType>> GetNewData(Guid? roomTypeId)
        {
            throw new NotImplementedException();
        }
    }
}
