using hotelBooking.Application.Features.Hotel.Command.DeleteHotelContactPerson;
using hotelBooking.Application.Features.Hotel.Queries.GetContactPersonDetail;
using hotelBooking.Application.Features.Hotel.Queries.GetContactPersonList;
using hotelBooking.Application.Features.Hotel.Queries.GetContactPersonList.Dto;
using hotelBooking.Domain.Entities.Hotel.DataTransferObjects;
using hotelBooking.Domain.Entities.Hotel.DatbaseModel;

namespace hotelBooking.Application.Contracts.Persistence.Hotel
{
    public interface IHotelContactPersonRepository
    {
        void Create(HotelContactPerson model);
        void Update(HotelContactPerson model);
        Task<HotelContactPersonPaginationDto> GetListAsync(GetContactPersonListQuery model);
        Task<HotelContactPersonDetail> GetHotelContactPersonByIdAsync(GetContactPersonDetailQuery model);
        Task<int> Delete(DeleteHotelContactPersonCommand model);

    }
}
