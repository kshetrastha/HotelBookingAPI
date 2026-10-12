using Dapper;
using hotelBooking.Application.Contracts.Persistence.HotelRoom;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelBeddingList;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelBeddingTypeList;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelBeddingTypeList.Dto;
using hotelBooking.Application.Features.Master.Queries.GetAllBedding;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.HotelRoom
{
    public class HotelBeddingTypeRepository : RepositoryBase<HotelBeddingType>, IHotelBeddingTypeRepository
    {
        public RepositoryContext _repositoryContext;

        public HotelBeddingTypeRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
            _repositoryContext = repositoryContext;
        }

        public async Task AddUpdateBasedOnCondition(IEnumerable<HotelBeddingType> model)
        {
            foreach (var modelItem in model)
            {
                var data = await _repositoryContext.HotelBeddingType.FirstOrDefaultAsync(x =>
                x.HotelRoomTypeId == modelItem.HotelRoomTypeId && x.BeddingTypeId == modelItem.BeddingTypeId);
                if (data != null)
                {
                    data.IsProvided = modelItem.IsProvided;
                    Update(data);
                }
                else
                    Create(modelItem);
            }
        }


        /// <summary>
        /// Selects the Bedding type from master bedding type which is not associated with the bedding type of a specific hotel
        /// </summary>
        /// <param name="HotelBeddingType"></param>
        /// <returns></returns>
        public async Task<List<HotelBeddingType>> GetNewData(GetHotelBeddingListQuery model)
        {
            QueryBuilder query = new();
            var parameters = CreateDynamicParameters();
            query.Columns = new string[]
            {
                "mb.Name,mb.Id as BeddingTypeId,NULL as Id,CAST('FALSE' as bit) AS IsProvided,@HotelRoomTypeId AS HotelRoomTypeId"
            };
            query.Table = "Master.BeddingType mb";
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "mb.IsActive=1"
            });
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "mb.IsDeleted = 0"
            });
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"NOT EXISTS(SELECT * FROM Hotel.HotelBeddingType " +
                $"hbt WHERE mb.Id = hbt.BeddingTypeId AND hbt.HotelRoomTypeId = @HotelRoomTypeId)"
            });

            parameters.Add("HotelRoomTypeId", model.HotelRoomTypeId, DbType.Guid);
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(query.BuildQuery());
            using (var connection = CreateConnection())
            {
                return (await connection.QueryAsync<HotelBeddingType>(sql.ToString(), parameters)).ToList();
            }
        }
        /// <summary>
        /// Selects the bedding type associated to a specific hotel
        /// </summary>
        /// <param name="HotelBeddingTypeDto"></param>
        /// <returns></returns>
        public async Task<List<HotelBeddingTypeDto>> GetBeddings(GetHotelBeddingListQuery model)
        {
            QueryBuilder query = new();
            var parameters = CreateDynamicParameters();
            query.Columns = new string[]
            {
                "mb.Name, mb.Id AS BeddingTypeId,hbt.Id,hbt.IsProvided,hbt.HotelRoomTypeId"
            };
            query.Table = "Master.BeddingType mb";

            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = "Hotel.HotelBeddingType hbt",
                Criteria = "hbt.BeddingTypeId = mb.Id"
            });
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "mb.IsActive = 1"
            });
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "mb.IsDeleted = 0"
            });
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "hbt.HotelRoomTypeId = @HotelRoomTypeId"
            });

            parameters.Add("HotelRoomTypeId", model.HotelRoomTypeId, DbType.Guid);
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(query.BuildQuery());
            using (var connection = CreateConnection())
            {
                return (await connection.QueryAsync<HotelBeddingTypeDto>(sql.ToString(), parameters)).ToList();
            }
        }

        public async Task<HotelBeddingTypePaginationDto> GetListAsync(GetHotelBeddingTypeListQuery model)
        {
            var data = new HotelBeddingTypePaginationDto(model.PaginationSetting);
            try
            {
                var ord = model.PaginationSetting.OrderBy;
                if (string.IsNullOrWhiteSpace(model.PaginationSetting.OrderBy))
                    ord = "hbt.Id";
                var prms = CreateDynamicParameters();
                QueryBuilder query = new QueryBuilder();
                query.Columns = new string[]
                {
                    "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (model.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                   "hbt.Id, hbt.Occupancy, hbt.IsShared ,hbt.HotelDetailsId,hbt.BeddingTypeId,mbt.Name",
                };
                query.Table = "Hotel.HotelBeddingType hbt";

                query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.InnerJoin,
                    Subject = "Master.BeddingType mbt",
                    Criteria = "mbt.Id = hbt.BeddingTypeId"
                });

                if (!string.IsNullOrWhiteSpace(model.Keyword))
                {
                    query.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.AND,
                        Condition = "(mbt.Name Like @Keyword)"
                    });
                    prms.Add("Keyword", "%" + model.Keyword + "%");
                }

                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(hbt.HotelDetailsId = @HotelId)"
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(hbt.IsActive = 1 and hbt.IsDeleted = 0)"
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(mbt.IsActive = 1 and mbt.IsDeleted = 0)"
                });
                prms.Add("HotelId", model.HotelId, DbType.Guid);

                StringBuilder sql = new StringBuilder();
                sql.AppendLine(";WITH PAGED AS (");
                sql.AppendLine(query.BuildQuery());
                sql.AppendLine(")");
                sql.AppendLine("SELECT * FROM PAGED WHERE SNO BETWEEN @start_row AND @end_row;");
                sql.AppendLine(query.BuildCountQuery());
                prms.Add("start_row", (model.PaginationSetting.PageNum - 1) * model.PaginationSetting.PageSize + 1);
                prms.Add("end_row", model.PaginationSetting.PageNum * model.PaginationSetting.PageSize);

                using (var connection = CreateConnection())
                {
                    var ds = await connection.QueryMultipleAsync(sql.ToString(), prms, commandType: CommandType.Text);
                    data.BeddingTypeList = ds.Read<HotelBeddingTypeDto>().ToList();
                    data.PaginationSetting.TotalRows = ds.Read<int>().Single();
                }
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<HotelBeddingTypeDto>> GetNewData(GetAllBeddingQuery query)
        {
            var data = await _repositoryContext.BeddingType.Where(x => !x.IsDeleted && x.IsActive).Select(x => new HotelBeddingTypeDto()
            {
                Name = x.Name,
                BeddingTypeId = x.Id
            }).ToListAsync();
            return data;
        }
    }
}
