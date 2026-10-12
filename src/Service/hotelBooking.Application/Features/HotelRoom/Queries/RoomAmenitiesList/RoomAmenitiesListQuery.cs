using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Queries.RoomAmenitiesList
{
    public class RoomAmenitiesListQuery : IRequest<ResponseModel<List<HotelRoomAmenitiesDto>>>
    {
        public Guid RoomTypeId { get; set; }
    }
}
