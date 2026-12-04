using Dapper;
using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Contracts.Persistence.Region;
using hotelBooking.Application.Exceptions;
using hotelBooking.Application.Features.Region.Command.AddUpdateCity;
using hotelBooking.Application.Features.Region.Command.AddUpdateCountry;
using hotelBooking.Application.Features.Region.Command.AddUpdateState;
using hotelBooking.Application.Features.Region.Command.EnableCountryForTp;
using hotelBooking.Application.Features.Region.Queries.CityFromCountry;
using hotelBooking.Application.Features.Region.Queries.CityListFromIds;
using hotelBooking.Application.Features.Region.Queries.GetAllCountry;
using hotelBooking.Application.Features.Region.Queries.GetCityDropdown;
using hotelBooking.Application.Features.Region.Queries.GetCountriesDropdown;
using hotelBooking.Application.Features.Region.Queries.GetCountriesPaged;
using hotelBooking.Application.Features.Region.Queries.GetCountriesPaged.Dto;
using hotelBooking.Application.Features.Region.Queries.GetCountryState;
using hotelBooking.Application.Features.Region.Queries.GetCountryState.Dto;
using hotelBooking.Application.Features.Region.Queries.GetCountyCities;
using hotelBooking.Application.Features.Region.Queries.GetCountyCities.Dto;
using hotelBooking.Application.Features.Region.Queries.GetStateDropdown;
using hotelBooking.Domain.Entities.Region.DatabaseModel;
using hotelBooking.Domain.Entities.Region.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Shared.ResponseMessage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using Quartz;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.Region
{
    public class RegionRepository : DbConnector, IRegionRepository
    {
        private readonly RepositoryContext _repositoryContext;
        private readonly ISchedulerFactory _schedulerFactory;

        public RegionRepository(IConfiguration configuration, RepositoryContext repositoryContext, ISchedulerFactory schedulerFactory) : base(configuration, repositoryContext)
        {
            _repositoryContext = repositoryContext;
            _schedulerFactory = schedulerFactory;
        }

        public async Task<List<RegionDropdownModel>> GetCountriesDropdown(GetCountriesDropdownQuery model)
        {
            try
            {
                string query = $"SELECT TOP 15 Id,CountryName as Text from Region.Country Where CountryName like ('%{model.Keyword}%')";
                if (model.CountryId.HasValue && model.CountryId.Value > 0)
                    query = $"SELECT TOP 15 Id,CountryName as Text from Region.Country Where Id ={model.CountryId}";
                using var connection = CreateConnection();
                var ds = await connection.QueryMultipleAsync(query, commandType: CommandType.Text);
                return ds.Read<RegionDropdownModel>().ToList();
            }
            catch (Exception ex)
            {
                throw new NotFoundException(ex.Message);
            }
        }

        public async Task<List<RegionDropdownModel>> GetCountriesDropdown()
        {
            try
            {
                string query = $"SELECT Id,CountryName as Text,Alpha2Code  from Region.Country";
                using var connection = CreateConnection();
                var ds = await connection.QueryMultipleAsync(query, commandType: CommandType.Text);
                return ds.Read<RegionDropdownModel>().ToList();
            }
            catch (Exception ex)
            {
                throw new NotFoundException(ex.Message);
            }
        }

        public async Task<List<RegionDropdownModel>> GetAllCountriesDropdown(GetAllCountriesDropdownQuery model)
        {
            try
            {
                string query = $"SELECT Id,CountryName as Text from Region.Country";
                using var connection = CreateConnection();
                var ds = await connection.QueryMultipleAsync(query, commandType: CommandType.Text);
                return ds.Read<RegionDropdownModel>().ToList();
            }
            catch (Exception ex)
            {
                throw new NotFoundException(ex.Message);
            }
        }


        public async Task<List<RegionDropdownModel>> GetStateDropdown(GetStateDropdownQuery model)
        {
            try
            {
                string query = $"SELECT TOP 15 Id,Name as Text from Region.State Where CountryId ={model.CountryId} and Name like ('%{model.Keyword}%')";
                if (model.StateId.HasValue && model.StateId.Value > 0)
                    query = $"SELECT TOP 15 Id,Name as Text from Region.State Where Id ={model.StateId}";
                using var connection = CreateConnection();
                var ds = await connection.QueryMultipleAsync(query, commandType: CommandType.Text);
                return ds.Read<RegionDropdownModel>().ToList();
            }
            catch (Exception ex)
            {
                throw new NotFoundException(ex.Message);
            }
        }

        public async Task<List<RegionDropdownModel>> GetCityDropdown(GetCityDropdownQuery model)
        {
            try
            {
                string query = $"SELECT TOP 15 Id,CityName as Text from Region.City Where StateId ={model.StateId} and CityName like ('%{model.Keyword}%')";
                if (!model.StateId.HasValue)
                    query = $"SELECT TOP 15 Id,CityName as Text from Region.City Where CityName like ('%{model.Keyword}%')";
                if (model.CityId.HasValue && model.CityId.Value > 0)
                    query = $"SELECT TOP 15 Id,CityName as Text from Region.City Where Id ={model.CityId}";
                using var connection = CreateConnection();
                var ds = await connection.QueryMultipleAsync(query, commandType: CommandType.Text);
                return ds.Read<RegionDropdownModel>().ToList();
            }
            catch (Exception ex)
            {
                throw new NotFoundException(ex.Message);
            }
        }

        public async Task<List<RegionDropdownModel>> GetCityDropdown(CityFromCountryQuery model)
        {
            try
            {
                string query = $"SELECT TOP 15 ct.Id,ct.CityName as Text from Region.City ct join Region.State st on ct.StateId = st.Id Where st.CountryId ={model.CountryId} and ct.CityName like ('%{model.Keyword}%')";
                if (model.CityId.HasValue && model.CityId.Value > 0)
                    query = $"SELECT TOP 15 Id,CityName as Text from Region.City Where Id ={model.CityId}";
                using var connection = CreateConnection();
                var ds = await connection.QueryMultipleAsync(query, commandType: CommandType.Text);
                return ds.Read<RegionDropdownModel>().ToList();
            }
            catch (Exception ex)
            {
                throw new NotFoundException(ex.Message);
            }
        }

        public async Task<List<RegionDropdownModel>> GetCityDropdown(CityListFromIdQuery model)
        {
            try
            {
                string query = $"SELECT TOP 15 Id,CityName as Text from Region.City Where Id in @Ids";
                using var connection = CreateConnection();
                var ds = await connection.QueryMultipleAsync(query, new { Ids = model.CityId }, commandType: CommandType.Text);
                return ds.Read<RegionDropdownModel>().ToList();
            }
            catch (Exception ex)
            {
                throw new NotFoundException(ex.Message);
            }
        }

        public async Task<CitiesPaginationDto> GetCitiesPaginted(GetCountyCitiesQuery model)
        {
            var data = new CitiesPaginationDto(model.PaginationSetting);
            var ord = model.PaginationSetting.OrderBy;
            if (string.IsNullOrWhiteSpace(model.PaginationSetting.OrderBy))
                ord = "city.Id";
            var prms = CreateDynamicParameters();
            QueryBuilder query = new QueryBuilder();
            query.Columns = new string[]
            {
                    "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (model.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                   "city.Id, city.CityName, state.Id as StateId, state.Name as State, country.Id as CountryId, country.CountryName as Country",
            };
            query.Table = "Region.City city";
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = "Region.State state",
                Criteria = "state.Id= city.StateId"
            });
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = "Region.Country country",
                Criteria = "country.Id = state.CountryId"
            });
            if (model.CountryId > 0)
            {
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = $"country.Id = '{model.CountryId}'"
                });
            }
            if (model.StateId > 0)
            {
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = $"state.Id = '{model.StateId}'"
                });
            }
            if (!string.IsNullOrWhiteSpace(model.Keyword))
            {
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = $"(city.CityName like ('%{model.Keyword}%'))"
                });
            }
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
                data.DataList = ds.Read<CityDetailDto>().ToList();
                data.PaginationSetting.TotalRows = ds.Read<int>().Single();
            }
            return data;
        }

        public async Task<StatePaginationDto> GetStatesPaginted(GetCountryStateQuery model)
        {
            var data = new StatePaginationDto(model.PaginationSetting);
            var ord = model.PaginationSetting.OrderBy;
            if (string.IsNullOrWhiteSpace(model.PaginationSetting.OrderBy))
                ord = "state.Id";
            var prms = CreateDynamicParameters();
            QueryBuilder query = new QueryBuilder();
            query.Columns = new string[]
            {
                "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (model.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                "state.Id, state.Name,state.StateCode, country.Id as CountryId, country.CountryName as Country",
            };
            query.Table = "Region.State state";

            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = "Region.Country country",
                Criteria = "country.Id = state.CountryId"
            });
            if (model.CountryId > 0)
            {
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = $"country.Id = '{model.CountryId}'"
                });
            }
            if (!string.IsNullOrWhiteSpace(model.Keyword))
            {
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = $"(state.Name like ('%{model.Keyword}%') OR state.StateCode like ('%{model.Keyword}%'))"
                });
            }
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
                data.DataList = ds.Read<StateDetailDto>().ToList();
                data.PaginationSetting.TotalRows = ds.Read<int>().Single();
            }
            return data;
        }

        public async Task<CountriesPaginationModel> GetCountryPaginted(GetCountriesPagedQuery model)
        {
            var data = new CountriesPaginationModel(model.PaginationSetting);
            var ord = model.PaginationSetting.OrderBy;
            if (string.IsNullOrWhiteSpace(model.PaginationSetting.OrderBy))
                ord = "ct.Id";
            var prms = CreateDynamicParameters();
            QueryBuilder query = new QueryBuilder();
            query.Columns = new string[]
            {
                "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (model.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                "ct.Id, ct.CountryName as Name,ct.Alpha2Code, ct.Alpha3Code , ct.Currency,ct.DialCode ",
            };
            query.Table = "Region.Country ct";
            if (!string.IsNullOrWhiteSpace(model.Keyword))
            {
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = $"(ct.CountryName like ('%{model.Keyword}%') OR ct.Alpha2Code like ('%{model.Keyword}%') OR ct.Alpha3Code like ('%{model.Keyword}%'))"
                });
            }
            if(model.GetOnlyTravelAffiliate)
            {
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = $"(ct.EnableTravelAffiliate =1 )"
                });
            }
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
                data.DataList = ds.Read<CountryDetailDto>().ToList();
                data.PaginationSetting.TotalRows = ds.Read<int>().Single();
            }
            return data;
        }

        public async Task<ResponseModel<string>> AddUpdateCountry(AddUpdateCountryCommand request)
        {
            if (request.Id > 0)
                return await UpdateCountry(request);
            else
                return await AddCountry(request);
        }

        public async Task<ResponseModel<string>> AddUpdateCity(AddUpdateCityCommand request)
        {
            if (request.Id > 0)
                return await UpdateCity(request);
            else
                return await AddCity(request);
        }

        public async Task<ResponseModel<string>> AddUpdateState(AddUpdateStateCommand request)
        {
            if (request.Id > 0)
                return await UpdateState(request);
            else
                return await AddState(request);

        }

        #region Add/Update functions
        public async Task<ResponseModel<string>> UpdateCountry(AddUpdateCountryCommand request)
        {
            string _updateSQL = $"UPDATE Region.Country SET CountryName ='{request.Name}',Alpha2Code ='{request.Alpha2Code}'" +
                $",Alpha3Code ='{request.Alpha3Code}',DialCode ='{request.DialCode}',Currency ='{request.Currency}' WHERE Id='{request.Id}'";

            using (var connection = CreateConnection())
            {
                await connection.ExecuteAsync(_updateSQL);
            }
            return new ResponseModel<string>()
            {
                Succeeded = true,
                Message = MessageConstants.UpdatedSuccess("Country")
            };
        }
        public async Task<ResponseModel<string>> AddCountry(AddUpdateCountryCommand request)
        {
            string _createSql = $@"INSERT INTO Region.Country ([CountryName],[Alpha2Code],[Alpha3Code],[DialCode],[Currency]) 
                            VALUES 
                                ('{request.Name}','{request.Alpha2Code}','{request.Alpha3Code}','{request.DialCode}','{request.Currency}')";

            using (var connection = CreateConnection())
            {
                await connection.ExecuteAsync(_createSql);
            }
            return new ResponseModel<string>()
            {
                Succeeded = true,
                Message = MessageConstants.CreatedSuccess("Country")
            };
        }
        public async Task<ResponseModel<string>> UpdateCity(AddUpdateCityCommand request)
        {
            string _updateSQL = $"UPDATE Region.City SET CityName ='{request.CityName}' WHERE Id='{request.Id}'";

            using (var connection = CreateConnection())
            {
                await connection.ExecuteAsync(_updateSQL);
            }
            return new ResponseModel<string>()
            {
                Succeeded = true,
                Message = MessageConstants.UpdatedSuccess("City")
            };
        }
        public async Task<ResponseModel<string>> AddCity(AddUpdateCityCommand request)
        {
            string _createSql = $@"INSERT INTO Region.City ([CityName],[StateId]) 
                            VALUES 
                                ('{request.CityName}','{request.StateId}')";

            using (var connection = CreateConnection())
            {
                await connection.ExecuteAsync(_createSql);
            }
            return new ResponseModel<string>()
            {
                Succeeded = true,
                Message = MessageConstants.CreatedSuccess("City")
            };
        }
        public async Task<ResponseModel<string>> UpdateState(AddUpdateStateCommand request)
        {
            string _updateSQL = $"UPDATE Region.State SET Name ='{request.Name}',StateCode ='{request.StateCode}' WHERE Id='{request.Id}'";

            using (var connection = CreateConnection())
            {
                await connection.ExecuteAsync(_updateSQL);
            }
            return new ResponseModel<string>()
            {
                Succeeded = true,
                Message = MessageConstants.UpdatedSuccess("State")
            };
        }
        public async Task<ResponseModel<string>> AddState(AddUpdateStateCommand request)
        {
            string _createSql = $@"INSERT INTO Region.State ([Name],[CountryId],[StateCode]) 
                            VALUES 
                                ('{request.Name}','{request.CountryId}','{request.StateCode}')";

            using (var connection = CreateConnection())
            {
                await connection.ExecuteAsync(_createSql);
            }
            return new ResponseModel<string>()
            {
                Succeeded = true,
                Message = MessageConstants.CreatedSuccess("State")
            };
        }
        #endregion
        public async Task<CountryDetailDto> GetCountryById(int id)
        {
            try
            {
                string query = $"SELECT Id,CountryName as Name,Alpha2Code,Alpha3Code,DialCode,Currency from Region.Country Where Id ={id}";
                using var connection = CreateConnection();
                var ds = await connection.QueryMultipleAsync(query, commandType: CommandType.Text);
                return ds.Read<CountryDetailDto>().FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw new NotFoundException(ex.Message);
            }
        }            

        public async Task<List<City>> GetAllCitybyCountryCode(string CountryCode)
        {
            return await _repositoryContext.City.Where(a => a.State.Country.Alpha2Code == CountryCode).ToListAsync();
        }
        public async Task UpdateCity(City entity)
        {
            _repositoryContext.City.Update(entity);
        }
        public async Task AddCity(City entity)
        {
          await _repositoryContext.City.AddAsync(entity);
        }
        public async Task<City?> getCityByName(string CityName)
        {
            return await _repositoryContext.City.FirstOrDefaultAsync(a => a.CityName.ToLower() == CityName.ToLower());
        }
        public async Task<List<int>> GetTravelAffiliateCityIds(string cityName)
        {
            var name = (cityName ?? string.Empty).Trim();
            if (name.Length == 0) return new List<int>();
            // the search box can send "City, Country"
            var cityOnly = name.Split(',')[0].Trim();
            return await _repositoryContext.City.AsNoTracking()
                .Where(a => (a.CityName == name || a.CityName == cityOnly) && a.TravelAffiliatesId != null && a.TravelAffiliatesId > 0)
                .Select(a => a.TravelAffiliatesId!.Value)
                .Distinct()
                .ToListAsync();
        }
        public async Task<ResponseModel<string>> EnableDisableTravelPrologueCountry(EnableCountryForTpCommand command)
        {
            if(command.IsAllCountry)
            {
                var entities = await _repositoryContext.Country.ToListAsync();

                foreach (var item in entities)
                {
                    item.EnableTravelAffiliate = command.IsEnable;
                }
                _repositoryContext.UpdateRange(entities);
            }
            else
            {
                var entities = await _repositoryContext.Country.Where(a => command.CountryIds.Contains(a.Id)).ToListAsync();

                foreach (var item in entities)
                {
                    item.EnableTravelAffiliate = command.IsEnable;
                }
                _repositoryContext.UpdateRange(entities);
            }

               
            await _repositoryContext.SaveChangesAsync();

            // the sync for newly enabled countries is queued by EnableCountryForTpCommandHandler
            return new ResponseModel<string>()
            {
                Succeeded= true,
                Message = "Countries updated successfully"
            };
        }
    }
}
