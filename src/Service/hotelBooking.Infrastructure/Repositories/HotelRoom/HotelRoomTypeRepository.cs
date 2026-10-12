using Dapper;
using hotelBooking.Application.Contracts.Persistence.HotelRoom;
using hotelBooking.Application.Features.Hotel.Queries.GetParentHotelDropDown.Dto;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomType;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomType.Dto;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomTypeDetail;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomTypeList;
using hotelBooking.Application.Features.HotelRoom.Queries.GetRoomBeddingList.Dto;
using hotelBooking.Application.Features.HotelRoom.Queries.GetSelectedRoomType;
using hotelBooking.Application.Features.Master.Queries.GetHotelRoomTypeList;
using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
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
    public class HotelRoomTypeRepository : RepositoryBase<HotelRoomType>, IHotelRoomTypeRepository
    {
        public RepositoryContext _repositoryContext;

        public HotelRoomTypeRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
            _repositoryContext = repositoryContext;
        }

        public async Task AddUpdateBasedOnCondition(IEnumerable<HotelRoomType> model)
        {
            foreach (var modelItem in model)
            {
                await AddUpdateBasedOnCondition(modelItem);
            }
        }

        public async Task AddUpdateBasedOnCondition(HotelRoomType model)
        {
            var data = await _repositoryContext.HotelRoomType.FirstOrDefaultAsync(x =>
            x.HotelDetailsId == model.HotelDetailsId && x.RoomTypeId == model.RoomTypeId);
            if (data != null)
            {
                //data.IsProvided = model.IsProvided;
                data.RoomNumber = model.RoomNumber;
                data.AvailableRooms = model.AvailableRooms;
                data.Description = model.Description;
                Update(data);
            }
            else
                Create(model);
        }

        /// <summary>
        /// Gets new master Hotel room types that is not associated with Hotel yet
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<List<HotelRoomType>> GetNewData(Guid hotelId)
        {
            QueryBuilder query = new();
            var parameters = CreateDynamicParameters();
            query.Columns = new[]
            {
                "mrt.Name, mrt.Id AS RoomTypeId, NULL AS Id, NULL AS RoomNumber, NULL AS AvailableRooms, NULL AS Description," +
                "CAST('FALSE' as bit) as IsProvided,@hotelId AS HotelDetailsId"
            };
            query.Table = "Master.RoomType mrt";
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "mrt.IsActive = 1"
            });

            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "mrt.IsDeleted = 0"
            });

            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"NOT EXISTS (SELECT 1 FROM Hotel.HotelRoomType hrt " +
                $"WHERE mrt.Id = hrt.RoomTypeId AND hrt.HotelDetailsId = @hotelId)"
            });

            parameters.Add("hotelId", hotelId, DbType.Guid);
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(query.BuildQuery());
            using (var connection = CreateConnection())
            {
                return (await connection.QueryAsync<HotelRoomType>(sql.ToString(), parameters)).ToList();
            }
        }

        public async Task<List<HotelRoomTypeDetailDto>> GetList(GetHotelRoomTypeListQuery model)
        {
            QueryBuilder query = new();
            var parameters = CreateDynamicParameters();
            query.Columns = new[]
            {
                "*"
            };

            query.Table = "Hotel.HotelRoomType";

           
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "(IsActive = 1 AND IsDeleted = 0)"
            });

            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "HotelDetailsId = @hotelId"
            });            
            

            parameters.Add("hotelId", model.HotelId, DbType.Guid);
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(query.BuildQuery());
            using (var connection = CreateConnection())
            {
                return (await connection.QueryAsync<HotelRoomTypeDetailDto>(sql.ToString(), parameters)).ToList();
            }
        }

        public async Task<HotelRoomTypeDto> GetDetails(GetHotelRoomTypeDetailQuery model)
        {
            try
            {
                var data = FindById(model.Id);
                return new HotelRoomTypeDto()
                {
                    Id = data.Id,
                    AvailableRooms = data.AvailableRooms,
                    Code = data.Code,
                    Description = data.Description,
                    HotelDetailsId = data.HotelDetailsId,
                    Name = data.Name,
                    RoomNumber = data.RoomNumber
                };
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<HotelRoomTypePaginationDto> GetListAsync(GetHotelRoomTypeQuery model)
        {
            var data = new HotelRoomTypePaginationDto(model.PaginationSetting);
            try
            {
                var ord = model.PaginationSetting.OrderBy;
                if (string.IsNullOrWhiteSpace(model.PaginationSetting.OrderBy))
                    ord = "hrt.Id";
                var prms = CreateDynamicParameters();
                QueryBuilder query = new QueryBuilder();
                query.Columns = new[]
                {
                    "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (model.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                   "hrt.Id, hrt.RoomNumber ,hrt.AvailableRooms , hrt.Description , hrt.HotelDetailsId," +
                   "hrt.RoomTypeId,mrt.Name as RoomTypeName",
                };
                query.Table = "Hotel.HotelRoomType hrt";

                query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.InnerJoin,
                    Subject = "Master.RoomType mrt",
                    Criteria = "mrt.Id = hrt.RoomTypeId"
                });


                if (!string.IsNullOrWhiteSpace(model.Keyword))
                {
                    query.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.AND,
                        Condition = "(mrf.Name Like @Keyword)"
                    });
                    prms.Add("Keyword", "%" + model.Keyword + "%");
                }

                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(hrt.HotelDetailsId = @HotelId)"
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(hrt.IsActive = 1 and hrt.IsDeleted=0)"
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(mrt.IsActive = 1 and mrt.IsDeleted=0)"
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
                    data.RoomList = ds.Read<HotelRoomTypeDto>().ToList();
                    data.PaginationSetting.TotalRows = ds.Read<int>().Single();
                }
                return data;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<List<ParentDropdownModel>> GetSelected(GetSelectedRoomTypeQuery model)
        {
            QueryBuilder query = new();
            var parameters = CreateDynamicParameters();
            query.Columns = new[]
            {
                "Name, Id"
            };

            query.Table = "Hotel.HotelRoomType";

            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "(IsActive = 1 AND IsDeleted = 0)"
            });

            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "HotelDetailsId = @hotelId"
            });

            parameters.Add("hotelId", model.HotelId, DbType.Guid);
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(query.BuildQuery());
            using (var connection = CreateConnection())
            {
                return (await connection.QueryAsync<ParentDropdownModel>(sql.ToString(), parameters)).ToList();
            }
        }

        public async Task<List<BasicRoomConfiguration>> GetBasicList(Guid hotelId)
        {
            try
            {
                var parameters = CreateDynamicParameters();
                QueryBuilder query = new QueryBuilder();
                query.Columns = new[]
                {
                    "mrt.Name,hrt.IsProvided,hrt.Id"
                };
                query.Table = "Master.RoomType mrt";
                query.JoinCluses.Add(new QueryJoinClause()
                {
                    JoinMethod = JoinOptions.LeftJoin,
                    Subject = "Hotel.HotelRoomType hrt",
                    Criteria = "mrt.Id = hrt.RoomTypeId"
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "mrt.IsActive = 1"
                });

                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "mrt.IsDeleted = 0"
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "hrt.HotelDetailsId=@hotelId"
                });

                parameters.Add("hotelId", hotelId, DbType.Guid);
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(query.BuildQuery());
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryAsync<BasicRoomConfiguration>(sql.ToString(), parameters)).ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> UpdateProvided(List<BasicRoomConfiguration> model)
        {
            foreach (var item in model)
            {
                var data = await _repositoryContext.HotelRoomType.FirstOrDefaultAsync(x => x.Id == item.Id);
                if (data != null)
                {
                    Update(data);
                }
            }
            return true;
        }

        public async Task<List<ParentDropdownModel>> GetDropdown(GetHotelRoomTypeDropdownQuery model)
        {
            try
            {
                var parameters = CreateDynamicParameters();
                QueryBuilder query = new QueryBuilder();
                query.Columns = new[]
                {
                    "hrt.Id,hrt.Name"
                };
                query.Table = "Hotel.HotelRoomType hrt";

                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "hrt.IsActive= 1"
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "hrt.IsDeleted =0"
                });
                
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "hrt.HotelDetailsId = @hotelId"
                });
                parameters.Add("hotelId", model.HotelId, DbType.Guid);
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(query.BuildQuery());
                using (var connection = CreateConnection())
                {
                    return (await connection.QueryAsync<ParentDropdownModel>(sql.ToString(), parameters)).ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }

        }

    }
}
