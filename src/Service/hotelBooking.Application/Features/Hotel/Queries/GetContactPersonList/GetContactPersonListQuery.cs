using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Hotel.Queries.GetContactPersonList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetContactPersonList
{
    public class GetContactPersonListQuery : PaginationModel,IRequest<ResponseModel<HotelContactPersonPaginationDto>>
    {
        public required Guid HotelId { get; set; }
        public string? Name { get; set; } = string.Empty;
    }
}
