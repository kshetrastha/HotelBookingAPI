using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Queries.RoomFacilitiesList
{
    public class RoomFacilitiesListQuery : IRequest<ResponseModel<List<HotelRoomFacilitiesDto>>>
    {
        public Guid RoomTypeId { get; set; }
    }
}
