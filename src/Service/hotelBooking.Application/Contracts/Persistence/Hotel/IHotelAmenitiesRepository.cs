using hotelBooking.Application.Features.Hotel.Queries.GetAmenitiesDetail;
using hotelBooking.Application.Features.Hotel.Queries.GetAmenitiesPaginatedList;
using hotelBooking.Application.Features.Hotel.Queries.GetAmenitiesPaginatedList.Dto;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelAmenitiesList;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;

namespace hotelBooking.Application.Contracts.Persistence.Hotel
{
    public interface IHotelAmenitiesRepository
    {
        void Create(HotelAmenities model);
        void Update(HotelAmenities model);
        Task AddUpdateBasedOnCondition(IEnumerable<HotelAmenities> model);
        Task<List<HotelAmenitiesDto>> GetAmenities(GetHotelAmenitiesListQuery model);
        Task<HotelAmenitiesPaginationDto> GetListAsync(GetAmenitiesPaginatedListQuery model);
        Task<HotelAmenitiesDto> GetHotelAmenitiesByIdAsync(GetAmenitiesDetailQuery model);
    }
}
