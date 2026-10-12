using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomFacilities.Dto;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomFacilities
{
    public class GetHotelRoomFacilitiesQuery : PaginationModel,IRequest<ResponseModel<HotelRoomFacilitiesPaginationDto>>
    {
        public Guid HotelId { get; set; }
        public string? Keyword { get; set; }
    }
}
