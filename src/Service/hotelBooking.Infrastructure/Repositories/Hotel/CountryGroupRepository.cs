using Dapper;
using hotelBooking.Application.Contracts.Persistence.Hotel;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;
using hotelBooking.Application.Features.Hotel.Queries.GetCountryGroupList.Dto;
using hotelBooking.Application.Features.Hotel.Queries.GetCountryGroupList;
using hotelBooking.Application.Features.Hotel.Queries.GetCountryGroupDetail;
using hotelBooking.Application.Common.Model;
using Microsoft.EntityFrameworkCore;
using hotelBooking.Application.Features.Hotel.Command.DeleteCountryGroup;

namespace hotelBooking.Infrastructure.Repositories.Hotel
{
    public class CountryGroupRepository : RepositoryBase<CountryWiseGroup>, ICountryGroupRepository
    {
        private readonly RepositoryContext _repositoryContext;

        public CountryGroupRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
            _repositoryContext = repositoryContext;
        }

        public async Task<CountryGroupPaginationDto> GetListAsync(GetCountryGroupListQuery model)
        {
            var data = new CountryGroupPaginationDto(model.PaginationSetting);
            try
            {
                var ord = model.PaginationSetting.OrderBy;
                if (string.IsNullOrWhiteSpace(model.PaginationSetting.OrderBy))
                    ord = "Id";
                var prms = CreateDynamicParameters();
                QueryBuilder query = new QueryBuilder();
                query.Columns = new string[]
                {
                    "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (model.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                   "Id,Name as GroupName,IsActive",
                };
                query.Table = "Hotel.GroupName ";

                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(IsActive = 1 and IsDeleted=0)"
                });
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "HotelDetailsId = @HotelDetailId"
                });
                StringBuilder sql = new StringBuilder();
                sql.AppendLine(";WITH PAGED AS (");
                sql.AppendLine(query.BuildQuery());
                sql.AppendLine(")");
                sql.AppendLine("SELECT * FROM PAGED WHERE SNO BETWEEN @start_row AND @end_row;");
                sql.AppendLine(query.BuildCountQuery());
                prms.Add("start_row", (model.PaginationSetting.PageNum - 1) * model.PaginationSetting.PageSize + 1);
                prms.Add("end_row", model.PaginationSetting.PageNum * model.PaginationSetting.PageSize);
                prms.Add("HotelDetailId", model.HotelDetailsId, DbType.Guid);
                using (var connection = CreateConnection())
                {
                    var ds = await connection.QueryMultipleAsync(sql.ToString(), prms, commandType: CommandType.Text);
                    data.CountryGroupList = ds.Read<CountryWiseGroupDto>().ToList();
                    data.PaginationSetting.TotalRows = ds.Read<int>().Single();
                }
                return data;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        //public async Task<UpdateCountryGroupDto> GetDetails(GetCountryGroupDetailQuery model)
        //{
        //    var countryGroupData = (from countryGroup in _repositoryContext.CountryWiseGroup.Where(x => !x.IsDeleted && x.IsActive)
        //                            join country in _repositoryContext.Country on countryGroup.CountryId equals country.Id
        //                            select new
        //                            {
        //                                GroupNameId = countryGroup.GroupNameId,
        //                                CountryGroupId = countryGroup.Id,
        //                                CountryId = country.Id,
        //                                CountryName = country.CountryName
        //                            });

        //    var result = (from groupName in _repositoryContext.GroupName
        //                  join groupData in countryGroupData on groupName.Id equals groupData.GroupNameId into groupedCountryGroup
        //                  group groupedCountryGroup by new { groupName.Id, groupName.Name, groupName.Description } into groupedData
        //                  select new UpdateCountryGroupDto
        //                  {
        //                      Id = groupedData.Key.Id,
        //                      Name = groupedData.Key.Name,
        //                      Description = groupedData.Key.Description,
        //                      CountryWiseGroup = groupedData.SelectMany(x => x)
        //                      .Select(y => new UpdateCountryGroupList
        //                      {
        //                          CountryId = y.CountryId,
        //                          CountryName = y.CountryName,
        //                          CountryGroupId = y.CountryGroupId
        //                      }).ToList()
        //                  }).Where(x => x.Id == model.GroupNameId).FirstOrDefault();
        //    return result;
        //}


        public async Task<UpdateCountryGroupDto> GetDetail(GetCountryGroupDetailQuery model)
        {
            QueryBuilder query = new();
            var parameters = CreateDynamicParameters();
            query.Columns = new[]
            {
                "g.Id AS Id,g.Name AS Name,g.Description AS Description,cg.Id AS Id ,cg.CountryId AS CountryId,c.CountryName AS CountryName"
            };
            query.Table = " Hotel.GroupName g ";

            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = "(SELECT cg.GroupNameId AS GroupNameId, cg.Id AS Id, cg.CountryId AS CountryId " +
                "FROM Hotel.CountryWiseGroup cg " +
                "JOIN Region.Country c ON cg.CountryId = c.Id " +
                "WHERE cg.IsDeleted = 0 AND cg.IsActive = 1) cg",
                Criteria = "g.Id = cg.GroupNameId "
            });
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = "Region.Country c",
                Criteria = "cg.CountryId = c.Id"
            });
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "g.Id = @GroupNameId"
            });

            parameters.Add("GroupNameId", model.GroupNameId, DbType.Guid);
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(query.BuildQuery());
            using (var connection = CreateConnection())
            {
                var lookup = new Dictionary<Guid, UpdateCountryGroupDto>();
                var result = await connection.QueryAsync<UpdateCountryGroupDto, UpdateCountryGroupList, UpdateCountryGroupDto>(
                                            sql.ToString(),
                                            (dto, list) =>
                                            {
                                                if (!lookup.TryGetValue(dto.Id, out var countryGroup))
                                                {
                                                    lookup.Add(dto.Id, countryGroup = dto);
                                                    countryGroup.CountryWiseGroup = new List<UpdateCountryGroupList>();
                                                }
                                                countryGroup.CountryWiseGroup.Add(list);
                                                return dto;
                                            },
                                            parameters
                                   //splitOn: "Id, CountryId"
                                   );
                return lookup.Values.FirstOrDefault();
            }
        }
        public async Task<ResponseModel<string>> AddCountryWiseGroup(GroupName model)
        {
            try
            {
                await _repositoryContext.GroupName.AddAsync(model);
                await _repositoryContext.SaveChangesAsync();
                return new ResponseModel<string>()
                {
                    Succeeded = true,
                };
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<ResponseModel<string>> UpdateCountryWiseGroup(GroupName model)
        {
            try
            {
                if (model.Id != new Guid())
                {
                    _repositoryContext.GroupName.Update(model);
                    await _repositoryContext.SaveChangesAsync();
                }
                return new ResponseModel<string>()
                {
                    Succeeded = true,
                };
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<int> Delete(DeleteCountryGroupCommand model)
        {
            try
            {
                var ids = model.CountryWiseGroup.Where(c => !model.CountryId.Contains(c.CountryId)).Select(x => x.Id).ToList();
                if (ids.Any())
                {
                    string _updateQuery = "UPDATE Hotel.CountryWiseGroup SET IsDeleted = 1 WHERE Id IN @Ids AND GroupNameId = @GroupNameId";
                    var parameters = new DynamicParameters();
                    parameters.Add("Ids", ids);
                    parameters.Add("GroupNameId", model.Id);
                    using (var connection = CreateConnection())
                    {
                        return await connection.ExecuteAsync(_updateQuery, parameters);
                    }
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

    }
}
