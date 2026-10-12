using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomAmenities.Dto;
using MediatR;

namespace hotelBooking.Application.Features.HotelRoom.Queries.GetHotelRoomAmenities
{
    public class GetHotelRoomAmenitiesQuery : PaginationModel, IRequest<ResponseModel<HotelRoomAmenitiesPaginationDto>>
    {
        public Guid HotelId { get; set; }
        public string? Keyword { get; set; }
    }
}
