using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomType.Dto;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomType
{
    public class GetHotelRoomTypeQuery : PaginationModel, IRequest<ResponseModel<HotelRoomTypePaginationDto>>
    {
        public Guid HotelId { get; set; }
        public string? Keyword { get; set; }
    }
}
