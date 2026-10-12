using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomTypeDetail
{
    public class GetHotelRoomTypeDetailQuery : IRequest<ResponseModel<HotelRoomTypeDto>>
    {
        public Guid Id { get; set; }
    }
}
