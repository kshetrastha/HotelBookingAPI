using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Hotel.Queries.GetAmenitiesPaginatedList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetAmenitiesPaginatedList
{
    public class GetAmenitiesPaginatedListQuery : PaginationModel,IRequest<ResponseModel<HotelAmenitiesPaginationDto>>
    {
        public required Guid HotelId { get; set; }
        public string? Keyword { get; set; }
    }

}
