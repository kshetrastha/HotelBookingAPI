using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Forex.Queries.CurrencyRateList;
using hotelBooking.Application.Features.Forex.Queries.CurrencyRateList.Dto;
using hotelBooking.Domain.Entities.Forex;

namespace hotelBooking.Application.Contracts.Persistence.Forex;

public interface ICurrencyRateRepository : IRepositoryBase<CurrencyRate>
{
    Task<CurrencyRate?> GetById(Guid id, bool trackChanges);
    Task<CurrencyRatePaginationDto> GetList(CurrencyRateListQuery request);
}
