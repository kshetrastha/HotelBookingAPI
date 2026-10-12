using hotelBooking.Application.Contracts.Persistence.Forex;
using hotelBooking.Application.Features.Forex.Queries.CurrencyRateList;
using hotelBooking.Application.Features.Forex.Queries.CurrencyRateList.Dto;
using hotelBooking.Domain.Entities.Forex;
using hotelBooking.Domain.Entities.Forex.DataTransferObjects;
using hotelBooking.Infrastructure.Persistence.Context;
using hotelBooking.Infrastructure.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace hotelBooking.Infrastructure.Repositories.Forex;

public class CurrencyRateRepository : RepositoryBase<CurrencyRate>, ICurrencyRateRepository
{
    public CurrencyRateRepository(IConfiguration configuration, RepositoryContext repositoryContext)
        : base(configuration, repositoryContext)
    {
    }

    public async Task<CurrencyRate?> GetById(Guid id, bool trackChanges)
    {
        return await FindByCondition(x => x.Id == id && !x.IsDeleted, trackChanges)
            .Include(x => x.Country)
            .FirstOrDefaultAsync();
    }

    public async Task<CurrencyRatePaginationDto> GetList(CurrencyRateListQuery request)
    {
        var data = new CurrencyRatePaginationDto(request.PaginationSetting);

        var query = FindByCondition(x => !x.IsDeleted, false)
            .Include(x => x.Country)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            var keyword = request.Keyword.Trim();
            query = query.Where(x => x.Currency.Contains(keyword)
                || (x.Country != null && x.Country.CountryName.Contains(keyword)));
        }

        query = request.PaginationSetting.OrderBy switch
        {
            nameof(CurrencyRate.Currency) => request.PaginationSetting.OrderByAscending
                ? query.OrderBy(x => x.Currency)
                : query.OrderByDescending(x => x.Currency),
            nameof(CurrencyRate.Rate) => request.PaginationSetting.OrderByAscending
                ? query.OrderBy(x => x.Rate)
                : query.OrderByDescending(x => x.Rate),
            _ => request.PaginationSetting.OrderByAscending
                ? query.OrderBy(x => x.CreatedDate)
                : query.OrderByDescending(x => x.CreatedDate)
        };

        data.PaginationSetting.TotalRows = await query.CountAsync();
        data.DataList = await query
            .Skip((request.PaginationSetting.PageNum - 1) * request.PaginationSetting.PageSize)
            .Take(request.PaginationSetting.PageSize)
            .Select(x => new CurrencyRateDto
            {
                Id = x.Id,
                Currency = x.Currency,
                Rate = x.Rate,
                CountryId = x.CountryId,
                IsActive = x.IsActive,
                CountryName = x.Country != null ? x.Country.CountryName : null
            })
            .ToListAsync();

        return data;
    }
}
