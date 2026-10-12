using Dapper;
using hotelBooking.Application.Contracts.Persistence.HotelRoom;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomAttributeList;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomAttributeList.Dto;
using hotelBooking.Application.Features.HotelRoom.Queries.RoomAmenitiesList;
using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hotelBooking.Infrastructure.Repositories.HotelRoom
{
    public class HotelRoomAttributeRepository : RepositoryBase<BeddingRoomTypeAttribute>, IHotelRoomAttributeRepository
    {
        public RepositoryContext _repositoryContext;
        public HotelRoomAttributeRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
            _repositoryContext = repositoryContext;
        }
        public async Task AddUpdateBasedOnCondition(IEnumerable<BeddingRoomTypeAttribute> model)
        {
            foreach (var modelItem in model)
            {
                var data = await _repositoryContext.BeddingRoomTypeAttribute.FirstOrDefaultAsync(x => x.RoomAttributeId == modelItem.RoomAttributeId
                && x.BeddingRoomTypeMatrixId == modelItem.BeddingRoomTypeMatrixId);
                if (data != null)
                {
                    data.IsProvided = modelItem.IsProvided;
                    Update(data);
                }
                else
                {
                    Create(modelItem);
                }
            }
        }
        public async Task<List<HotelRoomAttributeDto>> GetList(HotelRoomAttributeListQuery query)
        {
            QueryBuilder _query = new QueryBuilder();
            QueryBuilder _query1 = new QueryBuilder();
            var _queryParameters = CreateDynamicParameters();

            _query.Columns = new string[]
            {
              "mra.[Name], mra.Id AS RoomAttributeId, hra.Id, hra.IsProvided, hra.RoomAttributeId, hra.BeddingRoomTypeMatrixId"
            };
            _query.Table = $"Master.RoomAttribute mra ";
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"Hotel.BeddingRoomTypeAttribute hra",
                Criteria = "mra.Id = hra.RoomAttributeId "
            });
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"Hotel.BeddingRoomTypeMatrix brm ",
                Criteria = "hra.BeddingRoomTypeMatrixId = brm.Id "
            });

            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "mra.IsActive = 1 AND mra.IsDeleted = 0"
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "hra.BeddingRoomTypeMatrixId = @beddingRoomTypeMatrixId"
            });


            _query1.Columns = new string[]
             {
              "mra.Name, mra.Id AS RoomAmenitiesId, NULL AS Id, NULL AS IsProvided, NULL AS RoomAttributeId, NULL AS BeddingRoomTypeMatrixId"
             };
            _query1.Table = $"Master.RoomAttribute mra ";

            _query1.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "mra.IsActive = 1 AND mra.IsDeleted = 0 "
            });
            _query1.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "NOT EXISTS (SELECT 1 FROM Hotel.BeddingRoomTypeAttribute hra JOIN Hotel.BeddingRoomTypeMatrix brm ON hra.BeddingRoomTypeMatrixId " +
                "= brm.Id WHERE mra.Id = hra.RoomAttributeId AND hra.BeddingRoomTypeMatrixId = @beddingRoomTypeMatrixId)"
            });

            _queryParameters.Add("beddingRoomTypeMatrixId", query.BeddingRoomTypeMatrixId, DbType.Guid);
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());
            sql.AppendLine("UNION ");
            sql.AppendLine(_query1.BuildQuery());
            using (var connection = CreateConnection())
            {
                return (await connection.QueryAsync<HotelRoomAttributeDto>(sql.ToString(), _queryParameters)).ToList();
            }
        }

    }
}
