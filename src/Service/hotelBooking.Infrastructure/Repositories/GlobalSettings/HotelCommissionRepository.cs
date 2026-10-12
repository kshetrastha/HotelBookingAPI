using Dapper;
using hotelBooking.Application.Contracts.Persistence.GlobalSettings;
using hotelBooking.Application.Features.GlobalConfiguration.Queries.GetAllCommission;
using hotelBooking.Domain.Entities.GlobalSettings.DatabaseModel;
using hotelBooking.Domain.Entities.GlobalSettings.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using hotelBooking.Shared.Enumerations.Extension;
using hotelBooking.Shared.Enumerations.GlobalSettingEnumeration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.GlobalSettings
{
    public class HotelCommissionRepository : RepositoryBase<HotelCommission>, IHotelCommissionRepository
    {
        private readonly RepositoryContext _repositoryContext;

        public HotelCommissionRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
            _repositoryContext = repositoryContext;
        }

        public async Task<List<HotelCommissionDto>> UpdateNewAndGetAll(GetAllCommissionQuery request)
        {
            await NewHoteldata();
            return await GetAll(request);
        }

        public async Task<List<HotelCommissionDto>> GetAll(GetAllCommissionQuery request)
        {
            List<HotelCommissionDto>? dataList = new();
            QueryBuilder _query = new QueryBuilder();
            _query.Columns = new string[]
            {
              "hc.Id,hd.Name as HotelName,hc.CommissionPercentage, hd.Id as HotelDetailsId"
            };
            _query.Table = $"Hotel.HotelDetails hd ";
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = $"Setting.HotelCommission hc ",
                Criteria = "hd.Id = hc.HotelDetailsId "
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = $"hd.Name like '%{request.Keyword}%'"
            });
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());
            using (var connection = CreateConnection())
            {
                return (await connection.QueryAsync<HotelCommissionDto>(sql.ToString())).ToList();
            }
        }

        public async Task NewHoteldata()
        {
            List<HotelCommission>? dataList = new();
            QueryBuilder _query = new QueryBuilder();
            _query.Columns = new string[]
            {
              "isnull(hc.CommissionPercentage, 0) as CommissionPercentage, hd.Id as HotelDetailsId"
            };
            _query.Table = $"Hotel.HotelDetails hd ";
            _query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.LeftJoin,
                Subject = $"Setting.HotelCommission hc ",
                Criteria = "hd.Id = hc.HotelDetailsId "
            });
            _query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "hc.Id is null"
            });
            StringBuilder sql = new StringBuilder();
            sql.AppendLine(_query.BuildQuery());
            using (var connection = CreateConnection())
            {
                dataList = (await connection.QueryAsync<HotelCommission>(sql.ToString())).ToList();
            }

            if (dataList != null && dataList.Any())
            {
                decimal comissionValue = decimal.Parse(GlobalSettingEnum.DefaultCommission.GetDisplayDescription());
                var defaultComission = await _repositoryContext.GlobalSetting.Where(x => x.SettingType == GlobalSettingEnum.DefaultCommission).FirstOrDefaultAsync();
                if (defaultComission != null)
                    comissionValue = decimal.Parse(defaultComission.Value);
                foreach (var item in dataList)
                {
                    item.CommissionPercentage = comissionValue;
                    Create(item);
                }
            }
            await _repositoryContext.SaveChangesAsync();
        }
    }
}
