using Dapper;
using hotelBooking.Application.Contracts.Persistence.Enquiries;
using hotelBooking.Application.Features.Enquiries.Queries.PaginatedEnquiry;
using hotelBooking.Application.Features.Enquiries.Queries.PaginatedEnquiry.Dto;
using hotelBooking.Application.Features.GuideAndTips.Queries.GetPaginatedTour.Dto;
using hotelBooking.Domain.Entities.Enquiries.DatabaseModel;
using hotelBooking.Domain.Entities.Enquiries.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Persistence.OueryBuilders;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace hotelBooking.Infrastructure.Repositories.Enquiries
{
    public class TourEnquiriyRepository : RepositoryBase<TourEnquiries>, ITourEnquiriyRepository
    {
        public TourEnquiriyRepository(IConfiguration configuration, RepositoryContext repositoryContext) : base(configuration, repositoryContext)
        {
        }

        public async Task<EnquiryPaginationModel> GetList(PaginatedEnquiryQuery model)
        {
            var data = new EnquiryPaginationModel(model.PaginationSetting);
            try
            {
                var ord = model.PaginationSetting.OrderBy;
                if (string.IsNullOrWhiteSpace(model.PaginationSetting.OrderBy))
                    ord = "CreatedDate";
                var prms = CreateDynamicParameters();
                QueryBuilder query = new QueryBuilder();
                query.Columns = new string[]
                {
                    "ROW_NUMBER() OVER (ORDER BY " + ord + " " + (model.PaginationSetting.OrderByAscending ? string.Empty : "DESC") + ") AS SNO",
                   "Id,Name,Email,Message,Phone,Subject"
                };
                query.Table = "Enquiries.Detail";
                if (!string.IsNullOrWhiteSpace(model.Keyword))
                {
                    query.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.OR,
                        Condition = "(Name Like @Keyword)"
                    });
                    query.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.OR,
                        Condition = "(Subject Like @Keyword)"
                    });                    
                    query.Conditions.Add(new QueryCondition()
                    {
                        Operation = Logic.OR,
                        Condition = "(Email Like @Keyword)"
                    });
                    prms.Add("Keyword", "%" + model.Keyword + "%");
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
                    data.DataList = ds.Read<TourEnquiryDto>().ToList();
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
}
