using hotelBooking.Application.Contracts.Persistence.Base;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelAddressDetail;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelAddressList;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;

namespace hotelBooking.Application.Contracts.Persistence.Hotel
{
    public interface IHotelAddressRepository : IRepositoryBase<HotelAddress>
    {
        void Create(HotelAddress model);
        void Update(HotelAddress model);
        Task<List<HotelAddressDto>> GetAll(GetHotelAddressListQuery model);
        Task<HotelAddressDto> GetHotelAddressDetail(GetHotelAddressDetailQuery model);
    }
}
