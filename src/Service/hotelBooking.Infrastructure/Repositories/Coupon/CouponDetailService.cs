using Dapper;
using hotelBooking.Application.Contracts.Persistence.Coupon;
using hotelBooking.Application.Features.Coupon.Queries.CouponDetailList;
using hotelBooking.Application.Features.Coupon.Queries.CouponDetailList.Dto;
using hotelBooking.Domain.Entities.Coupon.DatabaseModel;
using hotelBooking.Domain.Entities.Coupon.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.Coupon;
public class CouponDetailService : RepositoryBase<CouponDetail>, ICouponDetailService
{
    public CouponDetailService(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
    {
    }

    public async Task<CouponDetail> GetById(Guid id)
    {
        return await FindByCondition(x => x.Id == id, true).Include(x => x.CouponServiceRestriction.Where(x => !x.IsDeleted)).FirstOrDefaultAsync();
    }

    public async Task<CouponDetailPaginationDto> GetList(CouponDetailListQuery model)
    {
        var data = new CouponDetailPaginationDto(model.PaginationSetting);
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
                   "Id, Code, Description,DiscountAmount,DiscountType,MaximumUsageLimit ,PerUserLimit,MinOrderAmount," +
                   "MaxOrderAmount,StartDate,EndDate,IsForAllPurhase, IsActive",
            };
            query.Table = "Coupon.Detail";

            if (!string.IsNullOrWhiteSpace(model.Keyword))
            {
                query.Conditions.Add(new QueryCondition()
                {
                    Operation = Logic.AND,
                    Condition = "(Name Like @Keyword)"
                });
                prms.Add("Keyword", "%" + model.Keyword + "%");
            }
            query.Conditions.Add(new QueryCondition()
            {
                Operation = Logic.AND,
                Condition = "(IsDeleted=0)"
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
                data.DataList = ds.Read<CouponDetailDto>().ToList();
                data.PaginationSetting.TotalRows = ds.Read<int>().Single();
            }
            return data;
        }
        catch (Exception)
        {
            throw;
        }
    }
}
