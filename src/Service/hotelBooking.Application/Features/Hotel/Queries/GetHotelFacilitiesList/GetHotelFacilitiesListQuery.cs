using hotelBooking.Application.Common.Model;
using hotelBooking.Application.Features.Hotel.Queries.GetHotelFacilitiesList.Dto;
using MediatR;

namespace hotelBooking.Application.Features.Hotel.Queries.GetHotelFacilitiesList
{
    public class GetHotelFacilitiesListQuery : PaginationModel, IRequest<ResponseModel<HotelFacilitiesPaginationDto>>
    {
        public required Guid HotelId { get; set; }
        public string? Keyword { get; set; }
    }
}
