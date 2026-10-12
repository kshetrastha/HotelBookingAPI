using hotelBooking.Application.Common.Model;
using hotelBooking.Domain.Entities.HotelRoom.DataTransferObjects;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomTypeList
{
    public class GetHotelRoomTypeListQuery : IRequest<ResponseModel<List<HotelRoomTypeDetailDto>>>
    {
        public Guid HotelId { get; set; }
    }
}
