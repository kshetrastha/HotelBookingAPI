using Dapper;
using hotelBooking.Application.Contracts.Persistence.HotelRoom;
using hotelBooking.Application.Exceptions;
using hotelBooking.Application.Features.HotelRoom.Command.DeleteInventory;
using hotelBooking.Application.Features.HotelRoom.Command.DeleteInventoryConfiguration;
using hotelBooking.Application.Features.HotelRoom.Command.DeleteInventoryInclusion;
using hotelBooking.Application.Features.HotelRoom.Queries.GetInventoryDetail;
using hotelBooking.Application.Features.HotelRoom.Queries.GetInventoryList;
using hotelBooking.Application.Features.HotelRoom.Queries.GetInventoryListForRate;
using hotelBooking.Application.Features.HotelRoom.Queries.GetInventoryListForRate.Dto;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Domain.Entities.HotelRoom.DatabaseModel;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using hotelBooking.Shared.ResponseMessage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.HotelRoom
{
    public class InventoryRepository : RepositoryBase<BeddingRoomTypeMatrix>, IInventoryRepository
    {
        public RepositoryContext _repositoryContext;

        public InventoryRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
            _repositoryContext = repositoryContext;

        }

        public async Task UpdateStatus(IEnumerable<BeddingRoomTypeMatrix> model)
        {
            var existingData = from m in model
                               join d in _repositoryContext.BeddingRoomTypeMatrix
                               on new { m.HotelDetailsId, m.HotelBeddingTypeId, m.HotelRoomTypeId }
                               equals new { d.HotelDetailsId, d.HotelBeddingTypeId, d.HotelRoomTypeId }
                               select d;
            foreach (var modelItem in model)
            {
                var data = await _repositoryContext.BeddingRoomTypeMatrix.FirstOrDefaultAsync(x =>
                x.HotelDetailsId == modelItem.HotelDetailsId
                && x.HotelBeddingTypeId == modelItem.HotelBeddingTypeId
                && x.HotelRoomTypeId == modelItem.HotelRoomTypeId);
                if (data != null)
                {
                    data.IsEnabled = modelItem.IsEnabled;
                    data.IsActive = modelItem.IsActive;
                    Update(data);
                }
                else
                    Create(modelItem);
            }
        }

        public async Task AddUpdateBasedOnCondition(IEnumerable<BeddingRoomTypeMatrix> model)
        {
            foreach (var modelItem in model)
            {
                var data = await _repositoryContext.BeddingRoomTypeMatrix.FirstOrDefaultAsync(x =>
                x.HotelDetailsId == modelItem.HotelDetailsId
                && x.HotelBeddingTypeId == modelItem.HotelBeddingTypeId
                && x.HotelRoomTypeId == modelItem.HotelRoomTypeId);
                if (data != null)
                {
                    data.IsShared = modelItem.IsShared;
                    data.IsEnabled = modelItem.IsEnabled;
                    data.IsExtraBed = modelItem.IsExtraBed;
                    data.RoomNumber = modelItem.RoomNumber;
                    data.AvailableRooms = modelItem.AvailableRooms;
                    data.Name = modelItem.Name;
                    data.Description = modelItem.Description;
                    data.MaxAdultOccupancy = modelItem.MaxAdultOccupancy;
                    data.MaxChildOccupancy = modelItem.MaxChildOccupancy;
                    Update(data);
                }
                else
                {
                    Create(modelItem);
                }
            }
        }

        public async Task<List<BeddingRoomTypeMatrix>> GetNewList(GetInventoryListQuery query)
        {
            QueryBuilder _query = new();
            var _queryParameters = CreateDynamicParameters();
            _query.Columns = new string[]
            {
                "NULL as Id, CAST('FALSE' as bit) as IsEnabled, CAST('FALSE' as bit) as IsExtraBed, NULL as Description, " +
                "hbt.Id as HotelBeddingTypeId, hrt.Name + '/' + mbt.Name as Name, mbt.Name as BeddingName,hrt.Id as HotelRoomTypeId, " +
                "hrt.Name as RoomTypeName,hrt.AvailableRooms, hrt.RoomNumber, hrt.HotelDetailsId "
            };

            _query.Table = $"Hotel.HotelRoomType hrt ";

            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"Hotel.HotelBeddingType hbt",
                Criteria = "hrt.Id = hbt.HotelRoomTypeId"
            });

            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"Master.BeddingType mbt",
                Criteria = "hbt.BeddingTypeId = mbt.Id"
            });

            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "hrt.HotelDetailsId = @hotelId"
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "hbt.IsProvided=1"
            });

            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "NOT EXISTS( Select 1 FROM Hotel.BeddingRoomTypeMatrix where " +
                $"HotelBeddingTypeId = hbt.Id and HotelRoomTypeId = hrt.Id)"
            });

            _queryParameters.Add("hotelId", query.HotelId, DbType.Guid);
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());
            using (var connection = CreateConnection())
            {
                return (await connection.QueryAsync<BeddingRoomTypeMatrix>(sql.ToString(), _queryParameters)).ToList();
            }
        }

        public async Task<List<InventoryDto>> GetList(GetInventoryListQuery query)
        {
            QueryBuilder _query = new();
            var _queryParameters = CreateDynamicParameters();
            _query.Columns = new string[]
            {
                "brtm.Id, brtm.IsEnabled,brtm.IsActive, brtm.IsExtraBed, brtm.Description, brtm.HotelBeddingTypeId, brtm.Name, mbt.Name as BeddingName, " +
                "brtm.MaxAdultOccupancy,brtm.MaxChildOccupancy,brtm.IsShared,hrt.Id as HotelRoomTypeId," +
                "hrt.Name as RoomTypeName,brtm.AvailableRooms, brtm.RoomNumber, brtm.HotelDetailsId"
            };

            _query.Table = $"Hotel.BeddingRoomTypeMatrix brtm";

            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Hotel.HotelRoomType hrt",
                Criteria = "brtm.HotelRoomTypeId = hrt.Id"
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
                Subject = $"Master.BeddingType mbt",
                Criteria = "hbt.BeddingTypeId = mbt.Id"
            });

            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "brtm.HotelDetailsId = @hotelId"
            });

            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "brtm.IsDeleted =0"
            });


            _queryParameters.Add("hotelId", query.HotelId, DbType.Guid);
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());
            using (var connection = CreateConnection())
            {
                return (await connection.QueryAsync<InventoryDto>(sql.ToString(), _queryParameters)).ToList();
            }
        }

        public async Task<int> Delete(DeleteInventoryCommand model)
        {
            try
            {
                string _selectQuery = "Update Hotel.BeddingRoomTypeMatrix set IsDeleted= 1 Where Id = @matrixId";
                var parameters = new DynamicParameters();
                parameters.Add("matrixId", model.Id, DbType.Guid);
                using (var connection = CreateConnection())
                {
                    return (await connection.ExecuteAsync(_selectQuery, parameters));
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<int> Delete(DeleteInventoryConfigurationCommand model)
        {
            try
            {
                string _selectQuery = "Update Hotel.InventoryConfiguration set IsDeleted= 1 Where Id = @configurationId";
                var parameters = new DynamicParameters();
                parameters.Add("configurationId", model.Id, DbType.Guid);
                using (var connection = CreateConnection())
                {
                    return (await connection.ExecuteAsync(_selectQuery, parameters));
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<int> Delete(DeleteInventoryInclusionCommand model)
        {
            try
            {
                string _selectQuery = "Update Hotel.Inclusions set IsDeleted= 1 Where Id = @inclusionId";
                var parameters = new DynamicParameters();
                parameters.Add("inclusionId", model.Id, DbType.Guid);
                using (var connection = CreateConnection())
                {
                    return (await connection.ExecuteAsync(_selectQuery, parameters));
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<InventoryWithConfiguration> GetDetail(GetInventoryDetailQuery query)
        {
            QueryBuilder _query = new();
            var _queryParameters = CreateDynamicParameters();
            _query.Columns = new string[]
            {
                "brtm.Id, brtm.IsEnabled,brtm.IsActive, brtm.IsExtraBed, brtm.Description, brtm.HotelBeddingTypeId, brtm.Name, mbt.Name as BeddingName, " +
                "brtm.MaxAdultOccupancy,brtm.MaxChildOccupancy,brtm.IsShared,hrt.Id as HotelRoomTypeId," +
                "hrt.Name as RoomTypeName,brtm.AvailableRooms, brtm.RoomNumber, brtm.HotelDetailsId"
            };

            _query.Table = $"Hotel.BeddingRoomTypeMatrix brtm";

            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Hotel.HotelRoomType hrt",
                Criteria = "brtm.HotelRoomTypeId = hrt.Id"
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
                Subject = $"Master.BeddingType mbt",
                Criteria = "hbt.BeddingTypeId = mbt.Id"
            });

            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "brtm.Id = @inventoryId"
            });

            _queryParameters.Add("inventoryId", query.Id, DbType.Guid);
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());
            using (var connection = CreateConnection())
            {
                return (await connection.QueryFirstAsync<InventoryWithConfiguration>(sql.ToString(), _queryParameters));
            }
        }

        public async Task<List<InventoryDtoForRate>> GetListForRate(GetInventoryListForRateQuery query)
        {
            QueryBuilder _query = new();
            var _queryParameters = CreateDynamicParameters();
            _query.Columns = new string[]
            {
                $"CAST('{query.RatePlanId}'as uniqueidentifier) as Id, brtm.Id as BeddingRoomTypeMatrixId,brtm.Name, hrt.Name as RoomTypeName " +
                $",mbt.Name as BeddingTypeName"
            };

            _query.Table = $"Hotel.BeddingRoomTypeMatrix brtm";

            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Hotel.HotelRoomType hrt",
                Criteria = "brtm.HotelRoomTypeId = hrt.Id"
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
                Subject = $"Master.BeddingType mbt",
                Criteria = "hbt.BeddingTypeId = mbt.Id"
            });

            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "brtm.HotelDetailsId = @hotelId"
            });

            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "brtm.HotelRoomTypeId = @roomTypeId"
            });

            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "brtm.IsActive = 1 and brtm.IsEnabled=1"
            });

            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "brtm.IsDeleted =0"
            });


            _queryParameters.Add("hotelId", query.HotelId, DbType.Guid);
            _queryParameters.Add("roomTypeId", query.RoomTypeId, DbType.Guid);
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());
            using (var connection = CreateConnection())
            {
                return (await connection.QueryAsync<InventoryDtoForRate>(sql.ToString(), _queryParameters)).ToList();
            }
        }

        public async Task<List<InventoryConfigurationDto>> GetConfigurations(Guid InventoryId)
        {
            try
            {
                var _selectQuery = "SELECT * from Hotel.InventoryConfiguration Where BeddingRoomTypeMatrixId = @inventoryId and IsDeleted=0";
                var parameters = new DynamicParameters();
                parameters.Add("inventoryId", InventoryId, DbType.Guid);
                using var connection = CreateConnection();
                return (await connection.QueryAsync<InventoryConfigurationDto>(_selectQuery, parameters)).ToList();
            }
            catch (Exception ex)
            {
                throw new NotFoundException(ex.Message);
            }
        }

        public async Task<List<InclusionsDto>> GetInclusions(Guid InventoryId)
        {
            try
            {
                var _selectQuery = "SELECT * from Hotel.Inclusions Where BeddingRoomTypeMatrixId = @inventoryId and IsDeleted=0";
                var parameters = new DynamicParameters();
                parameters.Add("inventoryId", InventoryId, DbType.Guid);
                using var connection = CreateConnection();
                return (await connection.QueryAsync<InclusionsDto>(_selectQuery, parameters)).ToList();
            }
            catch (Exception ex)
            {
                throw new NotFoundException(ex.Message);
            }
        }
    }
}
