using hotelBooking.Application.Features.HotelRates.Queries.GetAllRates;
using hotelBooking.Application.Features.HotelRates.Queries.GetAllRates.Model;
using hotelBooking.Application.Features.HotelRates.Queries.RateAllotmentSummary;
using hotelBooking.Application.Features.HotelRates.Queries.RateAllotmentSummary.Model;
using hotelBooking.Domain.Entities.RoomRates.DatabaseModel;

namespace hotelBooking.Application.Contracts.Persistence.HotelRates
{
    public interface IRateRepository
    {
        void Update(Rate model);
        Task AddRangeAsync(IEnumerable<Rate> model);
        Task UpdateRangeAsync(IEnumerable<Rate> model);
        Task AddUpdateBasedOnCondition(IEnumerable<Rate> model);
        Task AddUpdateBasedOnCondition(Rate modelItem);
        Task<List<RatesDetailModel>> GetAllRates(GetAllRatesQuery model);
        Task<List<RateAllotmentSummaryModel>> GetRateAllotmentSummary(RateAllotmentSummaryQuery model);
    }
}
