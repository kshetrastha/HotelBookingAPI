using Dapper;
using hotelBooking.Application.Contracts.Persistence.ExternalHotelSurchases;
using hotelBooking.Application.Contracts.Persistence.Forex;
using hotelBooking.Application.Features.Blog.Queries.GetPaginatedBlog.Dto;
using hotelBooking.Application.Features.ExternalHotelSurcharges.Query.GetPaginated;
using hotelBooking.Application.Features.ExternalHotelSurcharges.Query.GetPaginated.DTO;
using hotelBooking.Domain.Entities.ExternalHotelSurcharges.DatabaseModel;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.ExternalHotelSurchases
{
    internal class ExternalHotelSurchaseRepository : RepositoryBase<ExternalHotelSurcharge>, IExternalHotelSurchaseRepository
    {
        private readonly RepositoryContext _repo;
        private readonly IRequestCurrencyService _currency;

        public ExternalHotelSurchaseRepository(IConfiguration configuration, RepositoryContext repositoryContext, IRequestCurrencyService currency) : base(configuration, repositoryContext)
        {
            _repo = repositoryContext;
            _currency = currency;
        }


        public async Task<List<ExternalHotelSurcharge>> GetAllActive()
        {
            var data = _repo.ExternalHotelSurcharge.Where(a => a.IsActive && !a.IsDeleted).Include(a => a.SurChargeType).ToList();
            foreach(var item in data)
            {
                if(!item.IsAmountPercentage)
                {
                    item.Amount = (double )(await _currency.ConvertToCurrent("MYR",(decimal)(item.Amount??0)));
                }
            }
            return data;
        }
        public async Task<ExternalSurchargePaginationModel> GetPaginatedAsync(GetPaginatedQuery model)
        {
            var data = new ExternalSurchargePaginationModel(model.PaginationSetting);
            var ord = model.PaginationSetting.OrderBy;
            if (string.IsNullOrWhiteSpace(model.PaginationSetting.OrderBy))
                ord = "sur.CreatedDate";
            var prms = CreateDynamicParameters();
            QueryBuilder query = new QueryBuilder();
            query.Columns = new string[]
            {
                    "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (model.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                   "sur.Id," +
                   " sur.Name, " +
                   "sur.StartDate, " +
                   "sur.EndDate," +
                   " sur.SelectedDays," +
                   " sur.Amount," +
                   " sur.IsAmountPercentage, " +
                   " sur.SurchargeTypeId, " +
                   " st.Name as SurchargeType, " +
                   " sur.RoomCategory, " +
                   " sur.Source, " +
                   " sur.IsActive, " +
                   "sur.CreatedDate"
            };
            query.Table = "Setting.ExternalHotelSurcharge sur ";
            query.JoinCluses.Add(new QueryJoinClause()
            {
                JoinMethod = JoinOptions.InnerJoin,
                Subject = "Master.SurChargeType st ",
                Criteria = "sur.surchargeTypeId = st.Id"
            });
            if (!string.IsNullOrWhiteSpace(model.Keyword))
            {
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(sur.Name Like @Keyword)"
                });
                prms.Add("Keyword", "%" + model.Keyword + "%");
            }
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "(sur.IsDeleted=0)"
            });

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
                data.DataList = ds.Read<ExternalSurchargeDto>().ToList();
                data.PaginationSetting.TotalRows = ds.Read<int>().Single();
            }
            return data;
        }
    }
}
