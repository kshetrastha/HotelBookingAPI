using hotelBooking.Application.Features.Hotel.Queries.GetHotelFacilitiesList.Dto;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelFacilitiesList;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelFacilities;

namespace hotelBooking.Application.Contracts.Persistence.Hotel
{
    public interface IHotelFacilitiesRepository
    {
        void Create(HotelFacilities model);
        void Update(HotelFacilities model);
        Task AddUpdateBasedOnCondition(IEnumerable<HotelFacilities> model);
        Task<List<HotelFacilitiesDto>> GetFacilities(GetHotelFacilitiesQuery model);
        Task<HotelFacilitiesPaginationDto> GetListAsync(GetHotelFacilitiesListQuery model);
    }
}
